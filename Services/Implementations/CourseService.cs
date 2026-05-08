using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Multipage_elerning_platform_backend.DTOs;
using Multipage_elerning_platform_backend.Models;
using Multipage_elerning_platform_backend.Repositories.Interfaces;
using Multipage_elerning_platform_backend.Services.Interfaces;

namespace Multipage_elerning_platform_backend.Services.Implementations
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _courseRepository;
        private readonly IMapper _mapper;

        public CourseService(ICourseRepository courseRepository, IMapper mapper)
        {
            _courseRepository = courseRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CourseDto>> GetAllAsync()
        {
            var courses = await _courseRepository.GetAllCoursesAsync();
            return _mapper.Map<IEnumerable<CourseDto>>(courses);
        }

        public async Task<CourseDto> GetByIdAsync(int id)
        {
            var course = await _courseRepository.GetCourseByIdAsync(id);
            if (course == null)
                throw new KeyNotFoundException($"Course with id {id} not found");
            return _mapper.Map<CourseDto>(course);
        }

        public async Task<CourseDto> CreateAsync(CreateCourseDto dto)
        {
            var course = _mapper.Map<Course>(dto);
            course.CreatedAt = DateTime.UtcNow;
            course.UpdatedAt = DateTime.UtcNow;
            
            var createdCourse = await _courseRepository.AddCourseAsync(course);
            return _mapper.Map<CourseDto>(createdCourse);
        }

        public async Task UpdateAsync(int id, UpdateCourseDto dto)
        {
            var course = await _courseRepository.GetCourseByIdAsync(id);
            if (course == null)
                throw new KeyNotFoundException($"Course with id {id} not found");
            
            course.Title = dto.Title;
            course.Description = dto.Description;
            course.UpdatedAt = DateTime.UtcNow;
            
            await _courseRepository.UpdateCourseAsync(course);
        }

        public async Task DeleteAsync(int id)
        {
            await _courseRepository.DeleteCourseAsync(id);
        }
    }
}