using System.Collections.Generic;
using System.Threading.Tasks;
using Multipage_elerning_platform_backend.Models;

namespace Multipage_elerning_platform_backend.Repositories.Interfaces
{
    public interface ILessonRepository
    {
        Task<IEnumerable<Lesson>> GetAllLessonsAsync();
        Task<Lesson> GetLessonByIdAsync(int id);
        Task<Lesson> AddLessonAsync(Lesson lesson);
        Task<Lesson> UpdateLessonAsync(Lesson lesson);
        Task<bool> DeleteLessonAsync(int id);
    }
}