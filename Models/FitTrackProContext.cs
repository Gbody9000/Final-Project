using Microsoft.EntityFrameworkCore;

namespace FitTrackPro.Models
{
    public class FitTrackProContext : DbContext
    {
        public FitTrackProContext(DbContextOptions<FitTrackProContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Workout> Workouts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasMany(u => u.Workouts)
                .WithOne(w => w.User)
                .HasForeignKey(w => w.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
