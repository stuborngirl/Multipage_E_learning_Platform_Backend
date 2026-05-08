using System.Collections.Generic;
using System.Threading.Tasks;
using Multipage_elerning_platform_backend.DTOs;

namespace Multipage_elerning_platform_backend.Services.Interfaces
{
    public interface ICourseService
    {
        Task<IEnumerable<CourseDto>> GetAllAsync();
        Task<CourseDto> GetByIdAsync(int id);
        Task<CourseDto> CreateAsync(CreateCourseDto dto);
        Task UpdateAsync(int id, UpdateCourseDto dto);
        Task DeleteAsync(int id);
    }
}