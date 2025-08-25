using PatientVisitManager.Data;
using PatientVisitManager.Models.Domain;
using PatientVisitManager.Repositories.Interfaces;
using System.Data;
using System.Data.SqlClient;

namespace PatientVisitManager.Repositories.Implementations
{
    public class ActivityLogRepository : IActivityLogRepository
    {
        private readonly DbConnection _connection;

        public ActivityLogRepository(DbConnection connection)
        {
            _connection = connection;
        }

        public async Task LogActivityAsync(int? userId, string action)
        {
            using var conn = _connection.CreateConnection();
            using var cmd = new SqlCommand("spLogActivity", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@UserId", (object?)userId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Action", action);

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task<IEnumerable<ActivityLog>> GetAllLogsAsync()
        {
            var logs = new List<ActivityLog>();
            using var conn = _connection.CreateConnection();
            using var cmd = new SqlCommand("spGetAllActivityLogs", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                logs.Add(new ActivityLog
                {
                    LogId = reader.GetInt32(0),
                    UserId = reader.IsDBNull(1) ? null : reader.GetInt32(1),
                    Action = reader.GetString(2),
                    CreatedAtUtc = reader.GetDateTime(3)
                });
            }
            return logs;
        }
    }
}
