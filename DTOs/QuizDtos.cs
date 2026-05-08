using System;
using System.ComponentModel.DataAnnotations;

namespace Multipage_elerning_platform_backend.DTOs
{
    public class QuizDto
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public string Title { get; set; }
    }

    public class CreateQuizDto
    {
        [Required]
        public int CourseId { get; set; }

        [Required]
        public string Title { get; set; }
    }

    public class SubmitQuizDto
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        public Dictionary<int, string> Answers { get; set; } // QuestionId -> SelectedOption
    }
}