using Microsoft.EntityFrameworkCore;

namespace ApplyingTriggers.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet <CourseDetails> CourseDetails { get; set; }
        public DbSet<Students> Students { get; set; }
        public DbSet<FeeTransaction> FeeTransactions { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Students>()
                .HasMany(s => s.FeeTransaction)
                .WithOne(f => f.Student)
                .HasForeignKey(f => f.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<FeeTransaction>()
                .HasOne(f => f.Student)
                .WithMany(s => s.FeeTransaction)
                .HasForeignKey(f => f.StudentId);

            modelBuilder.Entity<FeeTransaction>()
                .Property(f => f.TransactionDate)
                .HasColumnType("date");

            modelBuilder.Entity<CourseDetails>()
                .HasMany(cd => cd.Students)
                .WithOne()
                .HasForeignKey(s => s.CourseCode)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}






