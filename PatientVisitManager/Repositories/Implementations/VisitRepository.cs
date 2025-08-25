using PatientVisitManager.Data;
using PatientVisitManager.Models.Domain;
using PatientVisitManager.Models.DTO;
using PatientVisitManager.Repositories.Interfaces;
using System.Data;
using System.Data.SqlClient;

namespace PatientVisitManager.Repositories.Implementations
{
    public class VisitRepository : IVisitRepository
    {
        private readonly DbConnection _connection;

        public VisitRepository(DbConnection connection)
        {
            _connection = connection;
        }

        public async Task<IEnumerable<Visit>> GetAllVisitsAsync()
        {
            var visits = new List<Visit>();

            using var conn = _connection.CreateConnection();
            using var cmd = new SqlCommand("spGetAllVisits", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                visits.Add(new Visit
                {
                    VisitId = reader.GetInt32(0),
                    PatientId = reader.GetInt32(1),
                    DoctorId = reader.GetInt32(2),
                    VisitDate = reader.GetDateTime(3),
                    Notes = reader.IsDBNull(4) ? null : reader.GetString(4),
                    Status = reader.IsDBNull(5) ? null : reader.GetString(5)
                });
            }

            return visits;
        }

        public async Task<Visit?> GetVisitByIdAsync(int id)
        {
            using var conn = _connection.CreateConnection();
            using var cmd = new SqlCommand("spGetVisitById", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@VisitId", id);

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new Visit
                {
                    VisitId = reader.GetInt32(0),
                    PatientId = reader.GetInt32(1),
                    DoctorId = reader.GetInt32(2),
                    VisitDate = reader.GetDateTime(3),
                    Notes = reader.IsDBNull(4) ? null : reader.GetString(4),
                    Status = reader.IsDBNull(5) ? null : reader.GetString(5)
                };
            }
            return null;
        }

        public async Task<int> AddVisitAsync(CreateVisitDto dto)
        {
            using var conn = _connection.CreateConnection();
            using var cmd = new SqlCommand("spAddVisit", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@PatientId", dto.PatientId);
            cmd.Parameters.AddWithValue("@DoctorId", dto.DoctorId);
            cmd.Parameters.AddWithValue("@VisitDate", dto.VisitDate);
            cmd.Parameters.AddWithValue("@Notes", (object?)dto.Notes ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Status", (object?)dto.Status ?? DBNull.Value);

            await conn.OpenAsync();
            var newId = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(newId);
        }

        public async Task<bool> UpdateVisitAsync(UpdateVisitDto dto)
        {
            using var conn = _connection.CreateConnection();
            using var cmd = new SqlCommand("spUpdateVisit", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@VisitId", dto.VisitId);
            cmd.Parameters.AddWithValue("@PatientId", dto.PatientId);
            cmd.Parameters.AddWithValue("@DoctorId", dto.DoctorId);
            cmd.Parameters.AddWithValue("@VisitDate", dto.VisitDate);
            cmd.Parameters.AddWithValue("@Notes", (object?)dto.Notes ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Status", (object?)dto.Status ?? DBNull.Value);

            await conn.OpenAsync();
            var rows = await cmd.ExecuteNonQueryAsync();

            return rows > 0;
        }

        public async Task<bool> DeleteVisitAsync(int id)
        {
            using var conn = _connection.CreateConnection();
            using var cmd = new SqlCommand("spDeleteVisit", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@VisitId", id);

            await conn.OpenAsync();
            var rows = await cmd.ExecuteNonQueryAsync();

            return rows > 0;
        }
    }
}
