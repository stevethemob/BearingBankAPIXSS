using DataTransferObjects;
using Interfaces;
using MySql.Data.MySqlClient;

namespace BearingBankRepository
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly string _connString;

        public RefreshTokenRepository(string connString)
        {
            _connString = connString;
        }

        public async Task SaveAsync(RefreshTokenDto token)
        {
            using var conn = new MySqlConnection(_connString);
            await conn.OpenAsync();

            const string sql = @"INSERT INTO RefreshTokens
                (TokenHash, UserId, ExpiresAt, IsRevoked, CreatedByIp)
                VALUES (@tokenHash, @userId, @expiresAt, 0, @createdByIp)";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@tokenHash", token.TokenHash);
            cmd.Parameters.AddWithValue("@userId", token.UserId);
            cmd.Parameters.AddWithValue("@expiresAt", token.ExpiresAt);
            cmd.Parameters.AddWithValue("@createdByIp", token.CreatedByIp);

            await cmd.ExecuteNonQueryAsync();
        }

        public async Task<RefreshTokenDto?> GetByHashAsync(string hash)
        {
            using var conn = new MySqlConnection(_connString);
            await conn.OpenAsync();

            const string sql = @"SELECT Id, TokenHash, UserId, ExpiresAt, IsRevoked, CreatedByIp
                FROM RefreshTokens
                WHERE TokenHash = @hash";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@hash", hash);

            using var reader = (MySqlDataReader)await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new RefreshTokenDto
                {
                    Id = reader.GetInt32("Id"),
                    TokenHash = reader.GetString("TokenHash"),
                    UserId = reader.GetInt32("UserId"),
                    ExpiresAt = reader.GetDateTime("ExpiresAt"),
                    IsRevoked = reader.GetBoolean("IsRevoked"),
                    CreatedByIp = reader.IsDBNull(reader.GetOrdinal("CreatedByIp"))
                        ? "unknown"
                        : reader.GetString("CreatedByIp")
                };
            }

            return null;
        }

        public async Task RevokeAsync(string hash)
        {
            using var conn = new MySqlConnection(_connString);
            await conn.OpenAsync();

            const string sql = "UPDATE RefreshTokens SET IsRevoked = 1 WHERE TokenHash = @hash";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@hash", hash);

            await cmd.ExecuteNonQueryAsync();
        }

        public async Task RevokeAllForUserAsync(int userId)
        {
            using var conn = new MySqlConnection(_connString);
            await conn.OpenAsync();

            const string sql = "UPDATE RefreshTokens SET IsRevoked = 1 WHERE UserId = @userId";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@userId", userId);

            await cmd.ExecuteNonQueryAsync();
        }

        /// <summary>
        /// Atomically revokes the old token and inserts the new one, so a rotation
        /// can't leave the user locked out if the insert fails after the revoke.
        /// </summary>
        public async Task RotateAsync(string oldHash, RefreshTokenDto newToken)
        {
            using var conn = new MySqlConnection(_connString);
            await conn.OpenAsync();
            using var tx = await conn.BeginTransactionAsync();

            try
            {
                const string revokeSql = "UPDATE RefreshTokens SET IsRevoked = 1 WHERE TokenHash = @hash";
                using (var revokeCmd = new MySqlCommand(revokeSql, conn, (MySqlTransaction)tx))
                {
                    revokeCmd.Parameters.AddWithValue("@hash", oldHash);
                    await revokeCmd.ExecuteNonQueryAsync();
                }

                const string insertSql = @"INSERT INTO RefreshTokens
                    (TokenHash, UserId, ExpiresAt, IsRevoked, CreatedByIp)
                    VALUES (@tokenHash, @userId, @expiresAt, 0, @createdByIp)";
                using (var insertCmd = new MySqlCommand(insertSql, conn, (MySqlTransaction)tx))
                {
                    insertCmd.Parameters.AddWithValue("@tokenHash", newToken.TokenHash);
                    insertCmd.Parameters.AddWithValue("@userId", newToken.UserId);
                    insertCmd.Parameters.AddWithValue("@expiresAt", newToken.ExpiresAt);
                    insertCmd.Parameters.AddWithValue("@createdByIp", newToken.CreatedByIp);
                    await insertCmd.ExecuteNonQueryAsync();
                }

                await tx.CommitAsync();
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }
    }
}