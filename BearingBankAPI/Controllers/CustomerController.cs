using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services;
using DomainModels;

namespace BearingBankAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class CustomerController : ControllerBase
    {
        private readonly CustomerService _customerService;
        private readonly ILogger<CustomerController> _logger;

        public CustomerController(CustomerService customerService, ILogger<CustomerController> logger)
        {
            _customerService = customerService;
            _logger = logger;
        }

        [HttpGet("GetAllCustomers")]
        public IActionResult GetAllCustomers()
        {
            List<Customer> customers = _customerService.GetAllCustomers();
            return Ok(customers);
        }

        [HttpGet("GetAllBankaccountsByCustomerId")]
        public IActionResult GetAllBankaccountsByCustomerId([FromQuery] int customerId)
        {
            if (customerId <= 0)
                return BadRequest(new { error = "Invalid customer id." });

            List<Bankaccount> bankaccounts = _customerService.GetAllBankaccountsByCustomerId(customerId);
            if (bankaccounts is null || bankaccounts.Count == 0)
                return NotFound();

            return Ok(bankaccounts);
        }
    }
}