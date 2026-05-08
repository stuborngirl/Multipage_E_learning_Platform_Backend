using System.Collections.Generic;
using System.Threading.Tasks;
using Multipage_elerning_platform_backend.Models;

namespace Multipage_elerning_platform_backend.Repositories.Interfaces
{
    public interface IResultRepository
    {
        Task<Result> GetResultByIdAsync(int id);
        Task<IEnumerable<Result>> GetAllResultsAsync();
        Task<Result> AddResultAsync(Result result);
        Task UpdateResultAsync(Result result);
        Task DeleteResultAsync(int id);
    }
}