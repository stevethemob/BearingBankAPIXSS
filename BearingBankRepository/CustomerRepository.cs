using DataTransferObjects;
using Interfaces;
using MySql.Data.MySqlClient;

namespace BearingBankRepository
{
    public class CustomerRepository : ICustomerRepository
    {
        readonly string connString;
        public CustomerRepository(string connString)
        {
            this.connString = connString;
        }

        public List<CustomerDTO> GetAllCustomers()
        {
            List<CustomerDTO> customers = new List<CustomerDTO>();

            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();
                string sqlCommand = "SELECT * FROM customers";
                MySqlCommand cmd = new MySqlCommand(sqlCommand, conn);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        CustomerDTO customer = new CustomerDTO();
                        customer.Id = reader.GetInt32("id");
                        customer.FirstName = reader.GetString("firstname");
                        customer.LastName = reader.GetString("lastname");
                        customers.Add(customer);
                    }
                }
            }

            return customers;
        }

        public List<BankaccountDTO> GetAllBankaccountsByCustomerId(int customerId)
        {
            List<BankaccountDTO> bankaccounts = new List<BankaccountDTO>();

            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();
                string sqlCommand = "SELECT * FROM bankaccount WHERE ownerId = @customerId";
                MySqlCommand cmd = new MySqlCommand(sqlCommand, conn);
                cmd.Parameters.AddWithValue("@customerId", customerId);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        BankaccountDTO bankaccount = new BankaccountDTO();
                        bankaccount.Id = reader.GetInt32("id");
                        bankaccount.ownerId = customerId;
                        bankaccount.balance = reader.GetFloat("balance");
                        bankaccount.type = reader.GetString("type");
                        bankaccounts.Add(bankaccount);
                    }
                }
            }

            return bankaccounts;
        }
    }
}
