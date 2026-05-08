using System.Collections.Generic;
using System.Threading.Tasks;
using Multipage_elerning_platform_backend.DTOs;
using Multipage_elerning_platform_backend.Models;

namespace Multipage_elerning_platform_backend.Services.Interfaces
{
    public interface IQuizService
    {
        Task<IEnumerable<QuizDto>> GetByCourseIdAsync(int courseId);
        Task<QuizDto> CreateAsync(CreateQuizDto dto);
        Task DeleteAsync(int id);
        Task<ResultDto> SubmitQuizAsync(int quizId, SubmitQuizDto dto);
        Task<IEnumerable<Question>> GetQuestionsByQuizIdAsync(int quizId);
    }
}