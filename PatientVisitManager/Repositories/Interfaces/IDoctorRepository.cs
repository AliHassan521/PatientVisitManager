using PatientVisitManager.Models.Domain;
using PatientVisitManager.Models.DTO;

namespace PatientVisitManager.Repositories.Interfaces
{
    public interface IDoctorRepository
    {
        Task<IEnumerable<Doctor>> GetAllDoctorsAsync();
        Task<Doctor?> GetDoctorByIdAsync(int id);
        Task<int> AddDoctorAsync(CreateDoctorDto dto);
        Task<bool> UpdateDoctorAsync(UpdateDoctorDto dto);
        Task<bool> DeleteDoctorAsync(int id);
    }
}
