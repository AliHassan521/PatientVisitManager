using PatientVisitManager.Models.Domain;

namespace PatientVisitManager.Repositories.Interfaces
{
    public interface IActivityLogRepository
    {
        Task LogActivityAsync(int? userId, string action);
        Task<IEnumerable<ActivityLog>> GetAllLogsAsync();
    }
}
