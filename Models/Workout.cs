using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitTrackPro.Models
{
    public class Workout
    {
        [Key]
        public int WorkoutId { get; set; }
        [Required]
        public string ExerciseName { get; set; }
        [Required]
        public int Duration { get; set; } // in minutes
        [Required]
        public int CaloriesBurned { get; set; }
        [Required]
        public DateTime Date { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }
        public User User { get; set; }
    }
}
