using System;
using System.ComponentModel.DataAnnotations;

namespace Multipage_elerning_platform_backend.DTOs
{
    public class LessonDto
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public int OrderIndex { get; set; }
    }

    public class CreateLessonDto
    {
        [Required]
        public int CourseId { get; set; }

        [Required]
        public string Title { get; set; }

        public string Content { get; set; }

        public int OrderIndex { get; set; }
    }

    public class UpdateLessonDto
    {
        [Required]
        public string Title { get; set; }

        public string Content { get; set; }

        public int OrderIndex { get; set; }
    }
}