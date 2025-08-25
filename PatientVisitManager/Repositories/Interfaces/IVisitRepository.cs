using PatientVisitManager.Models.Domain;
using PatientVisitManager.Models.DTO;

namespace PatientVisitManager.Repositories.Interfaces
{
    public interface IVisitRepository
    {
        Task<IEnumerable<Visit>> GetAllVisitsAsync();
        Task<Visit?> GetVisitByIdAsync(int id);
        Task<int> AddVisitAsync(CreateVisitDto dto);
        Task<bool> UpdateVisitAsync(UpdateVisitDto dto);
        Task<bool> DeleteVisitAsync(int id);
    }
}
