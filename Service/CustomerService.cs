using DataTransferObjects;
using DomainModels;
using Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class CustomerService
    {
        private readonly ICustomerRepository customerRepository;
        public CustomerService(ICustomerRepository customerRepository)
        {
            this.customerRepository = customerRepository;
        }

        public List<Customer> GetAllCustomers()
        {
            List<CustomerDTO> customerDTOs = customerRepository.GetAllCustomers();
            List<Customer> customers = new List<Customer>();
            foreach (CustomerDTO customerDTO in customerDTOs)
            {
                Customer customer = new Customer();
                customer.Id = customerDTO.Id;
                customer.FirstName = customerDTO.FirstName;
                customer.LastName = customerDTO.LastName;
                customers.Add(customer);
            }

            return customers;
        }

        public List<Bankaccount> GetAllBankaccountsByCustomerId(int customerId)
        {
            List<Bankaccount> bankaccounts = new List<Bankaccount>();
            List<BankaccountDTO> bankaccountDTOs = customerRepository.GetAllBankaccountsByCustomerId(customerId);
            foreach(BankaccountDTO bankaccountDTO in bankaccountDTOs)
            {
                Bankaccount bankaccount = new Bankaccount();
                bankaccount.Id = bankaccountDTO.Id;
                bankaccount.balance = bankaccountDTO.balance;
                bankaccount.type = bankaccountDTO.type;
                bankaccount.ownerId = bankaccountDTO.ownerId;
                bankaccounts.Add(bankaccount);
            }

            return bankaccounts;
        }
    }
}
