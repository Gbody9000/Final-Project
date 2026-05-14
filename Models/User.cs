using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FitTrackPro.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        public int Age { get; set; }

        public ICollection<Workout> Workouts { get; set; }
    }
}
