using DataTransferObjects;
using DomainModels;
using Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class BankaccountService
    {
        private readonly IBankaccountRepository bankaccountRepository;
        public BankaccountService(IBankaccountRepository bankaccountRepository)
        {
            this.bankaccountRepository = bankaccountRepository;
        }

        public Bankaccount GetBankAccountById(int bankaccountId)
        {
            Bankaccount bankaccount = new Bankaccount();
            BankaccountDTO bankaccountDTO = bankaccountRepository.GetBankaccountById(bankaccountId);
            bankaccount.Id = bankaccountId;
            bankaccount.ownerId = bankaccountDTO.ownerId;
            bankaccount.balance = bankaccountDTO.balance;
            bankaccount.type = bankaccountDTO.type;
            return bankaccount;
        }
    }
}
