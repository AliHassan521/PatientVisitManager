using PatientVisitManager.Models.Domain;
using PatientVisitManager.Models.DTO;

namespace PatientVisitManager.Repositories.Interfaces
{
    public interface IPatientRepository
    {
        Task<IEnumerable<Patient>> GetAllPatientsAsync();
        Task<Patient?> GetPatientByIdAsync(int id);
        Task<int> AddPatientAsync(CreatePatientDto dto);
        Task<bool> UpdatePatientAsync(UpdatePatientDto dto);
        Task<bool> DeletePatientAsync(int id);
    }
}
