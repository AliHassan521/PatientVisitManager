using PatientVisitManager.Models.Domain;
using PatientVisitManager.Models.DTO;

namespace PatientVisitManager.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<int> RegisterUserAsync(RegisterUserDto dto);
        Task<User?> GetUserByUsernameAsync(string username);
        Task<bool> ChangePasswordAsync(int userId, string newPasswordHash);
    }
}
