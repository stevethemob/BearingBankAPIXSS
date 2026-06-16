using DataTransferObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    public interface IBankaccountRepository
    {
        public BankaccountDTO GetBankaccountById(int accountId);
    }
}
