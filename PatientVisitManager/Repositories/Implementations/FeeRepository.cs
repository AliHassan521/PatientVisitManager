using PatientVisitManager.Data;
using PatientVisitManager.Models.Domain;
using PatientVisitManager.Models.DTO;
using PatientVisitManager.Repositories.Interfaces;
using System.Data;
using System.Data.SqlClient;

namespace PatientVisitManager.Repositories.Implementations
{
    public class FeeRepository : IFeeRepository
    {
        private readonly DbConnection _connection;

        public FeeRepository(DbConnection connection)
        {
            _connection = connection;
        }

        public async Task<IEnumerable<Fee>> GetAllFeesAsync()
        {
            var fees = new List<Fee>();

            using var conn = _connection.CreateConnection();
            using var cmd = new SqlCommand("spGetAllFeeSchedules", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                fees.Add(new Fee
                {
                    FeeId = reader.GetInt32(0),
                    ServiceName = reader.GetString(1),
                    Amount = reader.GetDecimal(2)
                });
            }

            return fees;
        }

        public async Task<Fee?> GetFeeByIdAsync(int id)
        {
            var allFees = await GetAllFeesAsync();
            return allFees.FirstOrDefault(f => f.FeeId == id);
        }

        public async Task<int> AddFeeAsync(CreateFeeDto dto)
        {
            using var conn = _connection.CreateConnection();
            using var cmd = new SqlCommand("spAddFeeSchedule", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@ServiceName", dto.ServiceName);
            cmd.Parameters.AddWithValue("@Amount", dto.Amount);

            await conn.OpenAsync();
            var result = await cmd.ExecuteScalarAsync(); // returns SCOPE_IDENTITY

            return Convert.ToInt32(result);
        }

        public async Task<bool> UpdateFeeAsync(UpdateFeeDto dto)
        {
            using var conn = _connection.CreateConnection();
            using var cmd = new SqlCommand("spUpdateFeeSchedule", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@FeeScheduleId", dto.FeeId);
            cmd.Parameters.AddWithValue("@ServiceName", dto.ServiceName);
            cmd.Parameters.AddWithValue("@Amount", dto.Amount);

            await conn.OpenAsync();
            var rows = await cmd.ExecuteNonQueryAsync();

            return rows > 0;
        }

        public async Task<bool> DeleteFeeAsync(int id)
        {
            using var conn = _connection.CreateConnection();
            using var cmd = new SqlCommand("spDeleteFeeSchedule", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@FeeScheduleId", id);

            await conn.OpenAsync();
            var rows = await cmd.ExecuteNonQueryAsync();

            return rows > 0;
        }
    }
}
