using Multipage_elerning_platform_backend.DTOs;

namespace Multipage_elerning_platform_backend.Services.Interfaces
{
    public interface IQuestionService
    {
        Task<IEnumerable<QuestionDto>> GetByQuizIdAsync(int quizId);
        Task<QuestionDto> GetByIdAsync(int id);
        Task<QuestionDto> CreateAsync(CreateQuestionDto dto);
        Task UpdateAsync(int id, UpdateQuestionDto dto);
        Task DeleteAsync(int id);
    }
}
