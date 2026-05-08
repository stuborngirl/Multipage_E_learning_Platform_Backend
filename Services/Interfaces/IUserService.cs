using System.Collections.Generic;
using System.Threading.Tasks;
using Multipage_elerning_platform_backend.DTOs;

namespace Multipage_elerning_platform_backend.Services.Interfaces
{
    public interface IUserService
    {
        Task<UserDto> GetByIdAsync(int id);
        Task<UserDto> RegisterAsync(RegisterUserDto dto);
        Task UpdateAsync(int id, UpdateUserDto dto);
        Task DeleteAsync(int id);
    }
}