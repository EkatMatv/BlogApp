using BlogApp.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BlogApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;

        public AccountController(IAuthService authService)
        {
            _authService = authService;
        }

        // GET: /Account/Login - страница входа
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Account/Login - обработка формы входа
        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            // Проверяем логин и пароль
            var user = await _authService.Authenticate(username, password);

            if (user != null)
            {
                // Создаем "удостоверение личности" для пользователя
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim("DisplayName", user.DisplayName)
                };

                // Создаем "паспорт" с удостоверением
                var claimsIdentity = new ClaimsIdentity(claims, "CookieAuth");

                // Создаем "пользователя" с этим паспортом
                var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

                // Входим в систему (создаем куки)
                await HttpContext.SignInAsync("CookieAuth", claimsPrincipal);

                return RedirectToAction("Index", "Home");
            }

            // Если неверный логин/пароль - показываем ошибку
            ViewBag.Error = "Неверное имя пользователя или пароль";
            return View();
        }

        // GET: /Account/Register - страница регистрации
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // POST: /Account/Register - обработка формы регистрации
        [HttpPost]
        public async Task<IActionResult> Register(string username, string password, string displayName)
        {
            // Регистрируем нового пользователя
            var result = await _authService.Register(username, password, displayName);

            if (result)
            {
                // Если успешно - автоматически входим
                return await Login(username, password);
            }

            ViewBag.Error = "Пользователь с таким именем уже существует";
            return View();
        }

        // POST: /Account/Logout - выход из системы
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            // Удаляем куки аутентификации
            await HttpContext.SignOutAsync("CookieAuth");
            return RedirectToAction("Index", "Home");
        }

        // GET: /Account/AccessDenied - доступ запрещен
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
