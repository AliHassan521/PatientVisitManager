using PatientVisitManager.Data;
using PatientVisitManager.Models.Domain;
using PatientVisitManager.Models.DTO;
using PatientVisitManager.Repositories.Interfaces;
using System.Data;
using System.Data.SqlClient;

namespace PatientVisitManager.Repositories.Implementations
{
    public class PatientRepository : IPatientRepository
    {
        private readonly DbConnection _connection;

        public PatientRepository(DbConnection connection)
        {
            _connection = connection;
        }

        public async Task<IEnumerable<Patient>> GetAllPatientsAsync()
        {
            var patients = new List<Patient>();

            using var conn = _connection.CreateConnection();
            using var cmd = new SqlCommand("spGetAllPatients", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                patients.Add(new Patient
                {
                    PatientId = reader.GetInt32(0),
                    FirstName = reader.GetString(1),
                    LastName = reader.GetString(2),
                    DateOfBirth = reader.GetDateTime(3),
                    Gender = reader.GetString(4),
                    Phone = reader.GetString(5),
                    Email = reader.GetString(6),
                    Address = reader.GetString(7)
                });
            }

            return patients;
        }

        public async Task<Patient?> GetPatientByIdAsync(int id)
        {
            using var conn = _connection.CreateConnection();
            using var cmd = new SqlCommand("spGetPatientById", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@PatientId", id);

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new Patient
                {
                    PatientId = reader.GetInt32(0),
                    FirstName = reader.GetString(1),
                    LastName = reader.GetString(2),
                    DateOfBirth = reader.GetDateTime(3),
                    Gender = reader.GetString(4),
                    Phone = reader.GetString(5),
                    Email = reader.GetString(6),
                    Address = reader.GetString(7)
                };
            }
            return null;
        }

        public async Task<int> AddPatientAsync(CreatePatientDto dto)
        {
            using var conn = _connection.CreateConnection();
            using var cmd = new SqlCommand("spAddPatient", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@FirstName", dto.FirstName);
            cmd.Parameters.AddWithValue("@LastName", dto.LastName);
            cmd.Parameters.AddWithValue("@DateOfBirth", dto.DateOfBirth);
            cmd.Parameters.AddWithValue("@Gender", dto.Gender);
            cmd.Parameters.AddWithValue("@Phone", dto.Phone);
            cmd.Parameters.AddWithValue("@Email", dto.Email);
            cmd.Parameters.AddWithValue("@Address", dto.Address);

            await conn.OpenAsync();
            var result = await cmd.ExecuteScalarAsync();

            return Convert.ToInt32(result);
        }

        public async Task<bool> UpdatePatientAsync(UpdatePatientDto dto)
        {
            using var conn = _connection.CreateConnection();
            using var cmd = new SqlCommand("spUpdatePatient", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@PatientId", dto.PatientId);
            cmd.Parameters.AddWithValue("@FirstName", dto.FirstName);
            cmd.Parameters.AddWithValue("@LastName", dto.LastName);
            cmd.Parameters.AddWithValue("@DateOfBirth", dto.DateOfBirth);
            cmd.Parameters.AddWithValue("@Gender", dto.Gender);
            cmd.Parameters.AddWithValue("@Phone", dto.Phone);
            cmd.Parameters.AddWithValue("@Email", dto.Email);
            cmd.Parameters.AddWithValue("@Address", dto.Address);

            await conn.OpenAsync();
            var rows = await cmd.ExecuteNonQueryAsync();

            return rows > 0;
        }

        public async Task<bool> DeletePatientAsync(int id)
        {
            using var conn = _connection.CreateConnection();
            using var cmd = new SqlCommand("spDeletePatient", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@PatientId", id);

            await conn.OpenAsync();
            var rows = await cmd.ExecuteNonQueryAsync();

            return rows > 0;
        }
    }
}
