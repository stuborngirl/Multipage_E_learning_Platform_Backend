using System.Collections.Generic;
using System.Threading.Tasks;
using Multipage_elerning_platform_backend.Models;

namespace Multipage_elerning_platform_backend.Repositories.Interfaces
{
    public interface ICourseRepository
    {
        Task<IEnumerable<Course>> GetAllCoursesAsync();
        Task<Course> GetCourseByIdAsync(int courseId);
        Task<Course> AddCourseAsync(Course course);
        Task<Course> UpdateCourseAsync(Course course);
        Task<bool> DeleteCourseAsync(int courseId);
    }
}