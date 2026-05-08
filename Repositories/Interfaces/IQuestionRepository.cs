using Multipage_elerning_platform_backend.Models;

namespace Multipage_elerning_platform_backend.Repositories.Interfaces
{
    public interface IQuestionRepository
    {
        Task<IEnumerable<Question>> GetByQuizIdAsync(int quizId);
        Task<Question> GetByIdAsync(int id);
        Task AddAsync(Question question);
        Task UpdateAsync(Question question);
        Task DeleteAsync(int id);
    }
}
