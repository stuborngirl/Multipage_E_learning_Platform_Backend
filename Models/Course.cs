using System.Collections.Generic;

namespace Multipage_elerning_platform_backend.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string? Instructor { get; set; }
        public string? ThumbnailUrl { get; set; }
        public int CreatedBy { get; set; }
        public System.DateTime CreatedAt { get; set; } = System.DateTime.UtcNow;
        public System.DateTime UpdatedAt { get; set; } = System.DateTime.UtcNow;
        public List<Lesson> Lessons { get; set; } = new();
        public List<Quiz> Quizzes { get; set; } = new();
    }
}