using System;

namespace Multipage_elerning_platform_backend.DTOs
{
    public class CourseDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Instructor { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class CreateCourseDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Instructor { get; set; }
    }

    public class UpdateCourseDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
    }
}