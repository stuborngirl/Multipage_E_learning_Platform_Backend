using System.Collections.Generic;
using System.Threading.Tasks;
using Multipage_elerning_platform_backend.DTOs;
using Multipage_elerning_platform_backend.Models;

namespace Multipage_elerning_platform_backend.Services.Interfaces
{
    public interface ILessonService
    {
        Task<IEnumerable<LessonDto>> GetByCourseIdAsync(int courseId);
        Task<LessonDto> GetByIdAsync(int id);
        Task<LessonDto> CreateAsync(CreateLessonDto dto);
        Task UpdateAsync(int id, UpdateLessonDto dto);
        Task DeleteAsync(int id);
    }
}