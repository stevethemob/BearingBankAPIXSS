using DataTransferObjects;
using Interfaces;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BearingBankRepository
{
    public class BankaccountRepository : IBankaccountRepository
    {
        readonly string connString;
        public BankaccountRepository(string connString)
        {
            this.connString = connString;
        }

        public BankaccountDTO GetBankaccountById(int bankaccountId)
        {
            BankaccountDTO bankaccount = new BankaccountDTO();
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();
                string sqlCommand = "SELECT * FROM bankaccount WHERE id = @bankaccountId;";
                MySqlCommand cmd = new MySqlCommand(sqlCommand, conn);
                cmd.Parameters.AddWithValue("@bankaccountId", bankaccountId);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        bankaccount.ownerId = bankaccountId;
                        bankaccount.balance = reader.GetFloat("balance");
                        bankaccount.type = reader.GetString("type");
                        bankaccount.ownerId = reader.GetInt32("ownerid");
                    }
                }
            }

            return bankaccount;
        }
    }
}
