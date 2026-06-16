using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services;
using DomainModels;

namespace BearingBankAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class BankaccountController : ControllerBase
    {
        private readonly BankaccountService _bankaccountService;

        public BankaccountController(BankaccountService bankaccountService)
        {
            _bankaccountService = bankaccountService;
        }

        [HttpGet("GetBankaccountById")]
        public IActionResult GetBankaccountById([FromQuery] int bankaccountId)
        {
            if (bankaccountId <= 0)
                return BadRequest(new { error = "Invalid bank account id." });

            Bankaccount? bankaccount = _bankaccountService.GetBankAccountById(bankaccountId);
            if (bankaccount is null)
                return NotFound();

            return Ok(bankaccount);
        }
    }
}