using Interfaces;
using MySql.Data.MySqlClient;

namespace BearingBankRepository
{
    public class UserRepository : IUserRepository
    {
        readonly string connString;
        public UserRepository(string connString) 
        { 
            this.connString = connString;
        }

        public bool login(int id, string password)
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();
                string sqlCommand = "SELECT * FROM user WHERE id = @id AND password = @password";
                MySqlCommand cmd = new MySqlCommand(sqlCommand, conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@password", password);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return true;
                    }
                }
            }
            return false;
        }
    }
}
