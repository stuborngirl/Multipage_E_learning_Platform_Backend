using System;

namespace Multipage_elerning_platform_backend.Models
{
    public class Result
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int QuizId { get; set; }
        public int Score { get; set; }
        public DateTime DateTaken { get; set; }

        // Navigation properties
        public virtual User User { get; set; }
        public virtual Quiz Quiz { get; set; }
    }
}