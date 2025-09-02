using PatientVisitManager.Data;
using PatientVisitManager.Models.Domain;
using PatientVisitManager.Models.DTO;
using PatientVisitManager.Repositories.Interfaces;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace PatientVisitManager.Repositories.Implementations
{
    public class UserRepository : IUserRepository
    {
        private readonly DbConnection _connection;

        public UserRepository(DbConnection connection)
        {
            _connection = connection;
        }

        public async Task<int> RegisterUserAsync(RegisterUserDto dto)
        {
            using var conn = _connection.CreateConnection();
            using var cmd = new SqlCommand("spRegisterUser", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            var hashedPassword = HashPassword(dto.Password);

            cmd.Parameters.AddWithValue("@Username", dto.Username);
            cmd.Parameters.AddWithValue("@Email", dto.Email);
            cmd.Parameters.AddWithValue("@PasswordHash", hashedPassword);
            cmd.Parameters.AddWithValue("@Role", dto.Role);

            await conn.OpenAsync();
            var result = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            try
            {
                using var conn = _connection.CreateConnection();
                using var cmd = new SqlCommand("spGetUserByUsername", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@Username", username);

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return new User
                    {
                        UserId = reader.GetInt32(0),
                        Username = reader.GetString(1),
                        Email = reader.GetString(2),
                        PasswordHash = reader.GetString(3),
                        Role = reader.GetString(4)
                    };
                }
                return null;
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"Database error in GetUserByUsernameAsync: {ex.Message}");
                throw new Exception("Database connection error. Please ensure the database is set up correctly.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetUserByUsernameAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> ChangePasswordAsync(int userId, string newPassword)
        {
            using var conn = _connection.CreateConnection();
            using var cmd = new SqlCommand("spChangePassword", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            var hashedPassword = HashPassword(newPassword);
            cmd.Parameters.AddWithValue("@UserId", userId);
            cmd.Parameters.AddWithValue("@NewPasswordHash", hashedPassword);

            await conn.OpenAsync();
            var rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;
        }

        private string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }
    }
}