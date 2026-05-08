using AutoMapper;
using Multipage_elerning_platform_backend.Models;
using Multipage_elerning_platform_backend.DTOs;

namespace Multipage_elerning_platform_backend.Profiles
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            // User Mappings
            CreateMap<User, UserDto>();
            CreateMap<RegisterUserDto, User>();
            CreateMap<UpdateUserDto, User>();

            // Course Mappings
            CreateMap<Course, CourseDto>();
            CreateMap<CreateCourseDto, Course>();
            CreateMap<UpdateCourseDto, Course>();

            // Lesson Mappings
            CreateMap<Lesson, LessonDto>();
            CreateMap<CreateLessonDto, Lesson>();
            CreateMap<UpdateLessonDto, Lesson>();

            // Quiz Mappings
            CreateMap<Quiz, QuizDto>();
            CreateMap<CreateQuizDto, Quiz>();

            // Question Mappings
            CreateMap<Question, QuestionDto>();
            CreateMap<CreateQuestionDto, Question>();
            CreateMap<UpdateQuestionDto, Question>();

            // Result Mappings
            CreateMap<Result, ResultDto>();
        }
    }
}