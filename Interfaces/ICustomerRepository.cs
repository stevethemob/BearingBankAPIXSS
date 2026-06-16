

using DataTransferObjects;

namespace Interfaces
{
    public interface ICustomerRepository
    {
        public List<CustomerDTO> GetAllCustomers();

        public List<BankaccountDTO> GetAllBankaccountsByCustomerId(int customerId);
    }
}
