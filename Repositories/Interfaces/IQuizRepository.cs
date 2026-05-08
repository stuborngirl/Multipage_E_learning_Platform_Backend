using System.Collections.Generic;
using System.Threading.Tasks;
using Multipage_elerning_platform_backend.Models;

namespace Multipage_elerning_platform_backend.Repositories.Interfaces
{
    public interface IQuizRepository
    {
        Task<IEnumerable<Quiz>> GetAllQuizzesAsync();
        Task<Quiz> GetQuizByIdAsync(int id);
        Task<Quiz> CreateQuizAsync(Quiz quiz);
        Task<Quiz> UpdateQuizAsync(Quiz quiz);
        Task DeleteQuizAsync(int id);
    }
}