using Microsoft.EntityFrameworkCore;
using BlogApp.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace BlogApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<AppUser> AppUsers { get; set; }
        public DbSet<BlogPost> BlogPosts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AppUser>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Username).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Password).IsRequired().HasMaxLength(100);
                entity.Property(e => e.DisplayName).IsRequired().HasMaxLength(50);

                // Добавляем тестового пользователя
                entity.HasData(
                    new AppUser
                    {
                        Id = 1,
                        Username = "admin",
                        Password = "admin123", // В реальном приложении - хеш!
                        DisplayName = "Администратор",
                        CreatedAt = DateTime.UtcNow
                    }
                );
            });

            modelBuilder.Entity<BlogPost>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(200);
                entity.Property(e => e.Content)
                    .IsRequired();
                entity.Property(e => e.Author)
                    .IsRequired()
                    .HasMaxLength(100);
                entity.Property(e => e.CreatedAt)
                    .IsRequired();
                entity.Property(e => e.Category)
                    .HasMaxLength(50);
                entity.Property(e => e.Tags)
                    .HasMaxLength(200);
                entity.HasOne<AppUser>()
                    .WithMany()
                    .HasForeignKey(p => p.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
                // Добавляем начальные данные
                entity.HasData(
                    new BlogPost
                    {
                        Id = 1,
                        Title = "Добро пожаловать в мой блог!",
                        Content = "Это мой первый пост в этом блоге...",
                        Author = "Администратор",
                        UserId = 1, // Связываем с пользователем
                        CreatedAt = DateTime.UtcNow.AddDays(-5),
                        IsPublished = true
                    }
                );
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
