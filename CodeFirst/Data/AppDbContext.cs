using Microsoft.EntityFrameworkCore;
using CodeFirst.Models;

namespace CodeFirst.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Student> Students { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Users table
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.UserId);

                entity.Property(u => u.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(u => u.DateOfBirth)
                    .HasColumnType("date");

                entity.Property(u => u.Email)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.HasIndex(u => u.Email)
                    .IsUnique();

                entity.Property(u => u.Designation)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.Property(u => u.PasswordHash)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.ToTable("Users", table =>
                {
                    table.HasCheckConstraint(
                        "CK_Users_Designation",
                        "[Designation] IN ('Student', 'Teacher')");
                });
            });

            // Students table
            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasKey(s => s.StudentId);

                entity.Property(s => s.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(s => s.DateOfBirth)
                    .HasColumnType("date");

                entity.Property(s => s.Email)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.HasIndex(s => s.Email)
                    .IsUnique();

                entity.Property(s => s.Department)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.ToTable("Students", table =>
                {
                    table.HasCheckConstraint(
                        "CK_Students_YearOfStudy",
                        "[YearOfStudy] BETWEEN 1 AND 4");
                });

                entity.HasOne<User>()
                    .WithMany()
                    .HasForeignKey(s => s.CreatedBy)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}