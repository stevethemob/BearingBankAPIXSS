using BearingBankAPI.Service;
using BearingBankRepository;
using Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Services;
using System.Text;



var builder = WebApplication.CreateBuilder(args);
string dbConnString = builder.Configuration.GetConnectionString("conn")
    ?? throw new InvalidOperationException("Connection string 'conn' is missing.");
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var jwtKey = builder.Configuration["Jwt:SecretKey"]
    ?? throw new InvalidOperationException("Jwt:SecretKey is missing.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });

builder.Services.AddMemoryCache();
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.WebHost.UseUrls("https://localhost:7215");
builder.Services.AddHsts(options =>
{
    options.MaxAge = TimeSpan.FromDays(365);
    options.IncludeSubDomains = true;
    options.Preload = true;
});
builder.Services.AddTransient<IUserRepository>(_ => new UserRepository(dbConnString));
builder.Services.AddTransient<UserService>(p =>
{
    var userRepository = p.GetRequiredService<IUserRepository>();
    return new UserService(userRepository);
});
builder.Services.AddTransient<ICustomerRepository>(_ => new CustomerRepository(dbConnString));
builder.Services.AddTransient<CustomerService>(p =>
{
    var customerRepository = p.GetRequiredService<ICustomerRepository>();
    return new CustomerService(customerRepository);
});
builder.Services.AddTransient<IBankaccountRepository>(_ => new BankaccountRepository(dbConnString));
builder.Services.AddTransient<BankaccountService>(p =>
{
    var bankaccountRepository = p.GetRequiredService<IBankaccountRepository>();
    return new BankaccountService(bankaccountRepository);
});
builder.Services.AddTransient<IRefreshTokenRepository>(_ => new RefreshTokenRepository(dbConnString));
builder.Services.AddTransient<RefreshTokenRepository>(_ => new RefreshTokenRepository(dbConnString));
builder.Services.AddTransient<RefreshTokenService>(p =>
{
    var refreshTokenRepository = p.GetRequiredService<IRefreshTokenRepository>();
    return new RefreshTokenService(refreshTokenRepository);
});
builder.Services.AddTransient<TokenService>();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseHsts();
}
app.UseHttpsRedirection();
app.Use(async (context, next) =>
{
    var headers = context.Response.Headers;
    headers["Cache-Control"] = "no-store, no-cache, must-revalidate";
    headers["Pragma"] = "no-cache";
    headers["X-Frame-Options"] = "DENY";
    headers["X-Content-Type-Options"] = "nosniff";
    headers["X-XSS-Protection"] = "1; mode=block";
    headers["Content-Security-Policy"] =
        "default-src 'self'; script-src 'self' 'unsafe-inline'; style-src 'self' 'unsafe-inline'; img-src 'self' data:; frame-ancestors 'none';";
    headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    headers.Remove("Server");
    headers.Remove("X-Powered-By");
    await next();
});
app.UseCors("AllowFrontend");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();