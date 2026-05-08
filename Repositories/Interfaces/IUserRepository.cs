using System.Collections.Generic;
using System.Threading.Tasks;
using Multipage_elerning_platform_backend.Models;

namespace Multipage_elerning_platform_backend.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<User> GetUserByIdAsync(int id);
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<User> CreateUserAsync(User user);
        Task<User> UpdateUserAsync(User user);
        Task DeleteUserAsync(int id);
    }
}