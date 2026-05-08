using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Multipage_elerning_platform_backend.DTOs;
using Multipage_elerning_platform_backend.Models;
using Multipage_elerning_platform_backend.Repositories.Interfaces;
using Multipage_elerning_platform_backend.Services.Interfaces;

namespace Multipage_elerning_platform_backend.Services.Implementations
{
    public class LessonService : ILessonService
    {
        private readonly ILessonRepository _lessonRepository;
        private readonly IMapper _mapper;

        public LessonService(ILessonRepository lessonRepository, IMapper mapper)
        {
            _lessonRepository = lessonRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<LessonDto>> GetByCourseIdAsync(int courseId)
        {
            var lessons = await _lessonRepository.GetAllLessonsAsync();
            var courseLessons = lessons.Where(l => l.CourseId == courseId);
            return _mapper.Map<IEnumerable<LessonDto>>(courseLessons);
        }

        public async Task<LessonDto> GetByIdAsync(int id)
        {
            var lesson = await _lessonRepository.GetLessonByIdAsync(id);
            if (lesson == null)
                throw new KeyNotFoundException($"Lesson with id {id} not found");
            return _mapper.Map<LessonDto>(lesson);
        }

        public async Task<LessonDto> CreateAsync(CreateLessonDto dto)
        {
            var lesson = _mapper.Map<Lesson>(dto);
            lesson.CreatedAt = DateTime.UtcNow;
            lesson.UpdatedAt = DateTime.UtcNow;
            
            var createdLesson = await _lessonRepository.AddLessonAsync(lesson);
            return _mapper.Map<LessonDto>(createdLesson);
        }

        public async Task UpdateAsync(int id, UpdateLessonDto dto)
        {
            var lesson = await _lessonRepository.GetLessonByIdAsync(id);
            if (lesson == null)
                throw new KeyNotFoundException($"Lesson with id {id} not found");
            
            lesson.Title = dto.Title;
            lesson.Content = dto.Content;
            lesson.OrderIndex = dto.OrderIndex;
            lesson.UpdatedAt = DateTime.UtcNow;
            
            await _lessonRepository.UpdateLessonAsync(lesson);
        }

        public async Task DeleteAsync(int id)
        {
            await _lessonRepository.DeleteLessonAsync(id);
        }
    }
}