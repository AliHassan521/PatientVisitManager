using PatientVisitManager.Models.Domain;
using PatientVisitManager.Models.DTO;

namespace PatientVisitManager.Repositories.Interfaces
{
    public interface IFeeRepository
    {
        Task<IEnumerable<Fee>> GetAllFeesAsync();
        Task<Fee?> GetFeeByIdAsync(int id);
        Task<int> AddFeeAsync(CreateFeeDto dto);
        Task<bool> UpdateFeeAsync(UpdateFeeDto dto);
        Task<bool> DeleteFeeAsync(int id);
    }
}
