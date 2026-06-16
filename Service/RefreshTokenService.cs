using DataTransferObjects;
using Interfaces;

public class RefreshTokenService
{
    private readonly IRefreshTokenRepository refreshTokenRepository;

    public RefreshTokenService(IRefreshTokenRepository refreshTokenRepository)
    {
        this.refreshTokenRepository = refreshTokenRepository;
    }

    public async Task SaveAsync(RefreshTokenDto token)
    {
        await refreshTokenRepository.SaveAsync(token);
    }

    public async Task<RefreshTokenDto?> GetByHashAsync(string hash)
    {
        return await refreshTokenRepository.GetByHashAsync(hash);
    }

    public async Task RevokeAsync(string hash)
    {
        await refreshTokenRepository.RevokeAsync(hash);
    }

    public async Task RevokeAllForUserAsync(int userId)
    {
        await refreshTokenRepository.RevokeAllForUserAsync(userId);
    }

    public Task RotateAsync(string oldHash, RefreshTokenDto newToken)
    {
        return refreshTokenRepository.RotateAsync(oldHash, newToken);
    }
}