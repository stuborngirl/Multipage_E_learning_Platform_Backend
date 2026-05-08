using System;

namespace Multipage_elerning_platform_backend.DTOs
{
    public class ResultDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int QuizId { get; set; }
        public int Score { get; set; }
        public DateTime DateTaken { get; set; }
    }
}