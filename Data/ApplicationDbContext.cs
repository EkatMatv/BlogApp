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
        public DbSet<BlogPost> BlogPosts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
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

                // Добавляем начальные данные
                entity.HasData(
                    new BlogPost
                    {
                        Id = 1,
                        Title = "Добро пожаловать в мой блог!",
                        Content = "Это мой первый пост в этом блоге. Здесь я буду делиться своими мыслями, идеями и опытом...",
                        Author = "Администратор",
                        Category = "Новости",
                        Tags = "блог,приветствие",
                        CreatedAt = DateTime.UtcNow.AddDays(-5),
                        IsPublished = true
                    },
                    new BlogPost
                    {
                        Id = 2,
                        Title = "Основы ASP.NET Core",
                        Content = "ASP.NET Core - это кроссплатформенный фреймворк для построения современных веб-приложений...",
                        Author = "Администратор",
                        Category = "Программирование",
                        Tags = "aspnet,programming,csharp",
                        CreatedAt = DateTime.UtcNow.AddDays(-3),
                        IsPublished = true
                    },
                    new BlogPost
                    {
                        Id = 3,
                        Title = "Entity Framework Core для начинающих",
                        Content = "Entity Framework Core - это ORM от Microsoft, который упрощает работу с базами данных...",
                        Author = "Администратор",
                        Category = "Базы данных",
                        Tags = "entity-framework,database,orm",
                        CreatedAt = DateTime.UtcNow.AddDays(-1),
                        IsPublished = true
                    }
                );
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
