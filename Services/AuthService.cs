using BlogApp.Data;
using BlogApp.Models;
using Microsoft.EntityFrameworkCore;

namespace BlogApp.Services
{
    public interface IAuthService
    {
        Task<AppUser?> Authenticate(string username, string password);
        Task<bool> Register(string username, string password, string displayName);
    }

    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;

        public AuthService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<AppUser?> Authenticate(string username, string password)
        {
            // Ищем пользователя по имени и паролю
            var user = await _context.AppUsers
                .FirstOrDefaultAsync(u => u.Username == username && u.Password == password);

            return user;
        }

        public async Task<bool> Register(string username, string password, string displayName)
        {
            try
            {
                // Проверяем, нет ли уже пользователя с таким именем
                var existingUser = await _context.AppUsers
                    .FirstOrDefaultAsync(u => u.Username == username);

                if (existingUser != null)
                {
                    return false; // Пользователь уже существует
                }

                // Создаем нового пользователя
                var user = new AppUser
                {
                    Username = username,
                    Password = password, // В реальном приложении нужно хешировать!
                    DisplayName = displayName,
                    CreatedAt = DateTime.UtcNow
                };

                _context.AppUsers.Add(user);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
