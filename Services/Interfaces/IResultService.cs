using System.Collections.Generic;
using System.Threading.Tasks;
using Multipage_elerning_platform_backend.DTOs;

namespace Multipage_elerning_platform_backend.Services.Interfaces
{
    public interface IResultService
    {
        Task<IEnumerable<ResultDto>> GetByUserIdAsync(int userId);
    }
}