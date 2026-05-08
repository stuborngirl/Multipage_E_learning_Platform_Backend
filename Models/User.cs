using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Multipage_elerning_platform_backend.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public virtual ICollection<Course> Courses { get; set; }
        public virtual ICollection<Result> Results { get; set; }

        public User()
        {
            Courses = new HashSet<Course>();
            Results = new HashSet<Result>();
        }
    }
}