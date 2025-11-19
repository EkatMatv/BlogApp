using BlogApp.Data;
using BlogApp.Models;
using Microsoft.EntityFrameworkCore;

namespace BlogApp.Services
{
    public interface IBlogService
    {
        Task<List<BlogPost>> GetLatestPostsAsync(int count = 10);
        Task<BlogPost?> GetPostByIdAsync(int id);
        Task<List<BlogPost>> GetPostsByCategoryAsync(string category);
        Task<bool> CreatePostAsync(BlogPost post);
        Task<bool> UpdatePostAsync(BlogPost post);
        Task<bool> DeletePostAsync(int id);
        Task<List<string>> GetCategoriesAsync();
    }

    public class BlogService : IBlogService
    {
        private readonly ApplicationDbContext _context;

        public BlogService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<BlogPost>> GetLatestPostsAsync(int count = 10)
        {
            return await _context.BlogPosts
                .Where(p => p.IsPublished)
                .OrderByDescending(p => p.CreatedAt)
                .Take(count)
                .ToListAsync();
        }

        public async Task<BlogPost?> GetPostByIdAsync(int id)
        {
            return await _context.BlogPosts
                .FirstOrDefaultAsync(p => p.Id == id && p.IsPublished);
        }

        public async Task<List<BlogPost>> GetPostsByCategoryAsync(string category)
        {
            return await _context.BlogPosts
                .Where(p => p.IsPublished && p.Category == category)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<bool> CreatePostAsync(BlogPost post)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(post.Title) ||
                    string.IsNullOrWhiteSpace(post.Content) ||
                    string.IsNullOrWhiteSpace(post.Author))
                {
                    return false;
                }

                post.CreatedAt = DateTime.UtcNow;
                post.IsPublished = true;

                _context.BlogPosts.Add(post);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при создании поста: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> UpdatePostAsync(BlogPost post)
        {
            try
            {
                var existingPost = await _context.BlogPosts.FindAsync(post.Id);
                if (existingPost == null) return false;

                existingPost.Title = post.Title;
                existingPost.Content = post.Content;
                existingPost.Author = post.Author;
                existingPost.Category = post.Category;
                existingPost.Tags = post.Tags;
                existingPost.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при обновлении поста: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeletePostAsync(int id)
        {
            try
            {
                var post = await _context.BlogPosts.FindAsync(id);
                if (post == null) return false;

                _context.BlogPosts.Remove(post);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при удалении поста: {ex.Message}");
                return false;
            }
        }

        public async Task<List<string>> GetCategoriesAsync()
        {
            return await _context.BlogPosts
                .Where(p => p.IsPublished && p.Category != null)
                .Select(p => p.Category!)
                .Distinct()
                .ToListAsync();
        }
    }
}