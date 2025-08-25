using Microsoft.AspNetCore.Connections;
using PatientVisitManager.Data;
using PatientVisitManager.Models.Domain;
using PatientVisitManager.Models.DTO;
using PatientVisitManager.Repositories.Interfaces;
using System.Data;
using System.Data.SqlClient;

namespace PatientVisitManager.Repositories.Implementations
{
    public class DoctorRepository : IDoctorRepository
    {
        private readonly DbConnection _connection;

        public DoctorRepository(DbConnection connection)
        {
            _connection = connection;
        }

        public async Task<IEnumerable<Doctor>> GetAllDoctorsAsync()
        {
            var doctors = new List<Doctor>();

            using var conn = _connection.CreateConnection();
            using var cmd = new SqlCommand("spGetAllDoctors", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                doctors.Add(new Doctor
                {
                    DoctorId = reader.GetInt32(0),
                    FirstName = reader.GetString(1),
                    LastName = reader.GetString(2),
                    Specialty = reader.GetString(3),
                    Phone = reader.GetString(4),
                    Email = reader.GetString(5)
                });
            }

            return doctors;
        }

        public async Task<Doctor?> GetDoctorByIdAsync(int id)
        {
            using var conn = _connection.CreateConnection();
            using var cmd = new SqlCommand("spGetDoctorById", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@DoctorId", id);

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new Doctor
                {
                    DoctorId = reader.GetInt32(0),
                    FirstName = reader.GetString(1),
                    LastName = reader.GetString(2),
                    Specialty = reader.GetString(3),
                    Phone = reader.GetString(4),
                    Email = reader.GetString(5)
                };
            }
            return null;
        }

        public async Task<int> AddDoctorAsync(CreateDoctorDto dto)
        {
            using var conn = _connection.CreateConnection();
            using var cmd = new SqlCommand("spAddDoctor", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@FirstName", dto.FirstName);
            cmd.Parameters.AddWithValue("@LastName", dto.LastName);
            cmd.Parameters.AddWithValue("@Specialty", dto.Specialty);
            cmd.Parameters.AddWithValue("@Phone", dto.Phone);
            cmd.Parameters.AddWithValue("@Email", dto.Email);

        

            await conn.OpenAsync();
            var result = await cmd.ExecuteNonQueryAsync();

            return Convert.ToInt32(result);
        }

        public async Task<bool> UpdateDoctorAsync(UpdateDoctorDto dto)
        {
            using var conn = _connection.CreateConnection();
            using var cmd = new SqlCommand("spUpdateDoctor", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@DoctorId", dto.DoctorId);
            cmd.Parameters.AddWithValue("@FirstName", dto.FirstName);
            cmd.Parameters.AddWithValue("@LastName", dto.LastName);
            cmd.Parameters.AddWithValue("@Specialty", dto.Specialty);
            cmd.Parameters.AddWithValue("@Phone", dto.Phone);
            cmd.Parameters.AddWithValue("@Email", dto.Email);

            await conn.OpenAsync();
            var rows = await cmd.ExecuteNonQueryAsync();

            return rows > 0;
        }

        public async Task<bool> DeleteDoctorAsync(int id)
        {
            using var conn = _connection.CreateConnection();
            using var cmd = new SqlCommand("spDeleteDoctor", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@DoctorId", id);

            await conn.OpenAsync();
            var rows = await cmd.ExecuteNonQueryAsync();

            return rows > 0;
        }
    }
}
