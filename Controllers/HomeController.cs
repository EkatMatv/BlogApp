using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using BlogApp.Models;
using BlogApp.Services;
using System.Security.Claims;

namespace BlogApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly IBlogService _blogService;

        public HomeController(IBlogService blogService)
        {
            _blogService = blogService;
        }

        // GET: /Home/Index - главная страница
        public async Task<IActionResult> Index()
        {
            var posts = await _blogService.GetLatestPostsAsync(10);
            return View(posts ?? new List<BlogPost>());
        }

        // GET: /Home/Post/5 - страница поста
        public async Task<IActionResult> Post(int id)
        {
            var post = await _blogService.GetPostByIdAsync(id);
            if (post == null)
            {
                return NotFound();
            }
            return View(post);
        }

        // GET: /Home/Create - форма создания поста (ТОЛЬКО ДЛЯ АВТОРИЗОВАННЫХ)
        [Authorize] // Этот атрибут требует авторизации
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Home/Create - создание поста (ТОЛЬКО ДЛЯ АВТОРИЗОВАННЫХ)
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create(BlogPost post)
        {
            if (!ModelState.IsValid)
            {
                return View(post);
            }

            // Получаем ID текущего пользователя
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdClaim, out int userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var displayName = User.FindFirst("DisplayName")?.Value ?? User.Identity?.Name ?? "Аноним";

            // Передаем три параметра: пост, ID пользователя и имя автора
            var result = await _blogService.CreatePostAsync(post, userId, displayName);

            if (!result)
            {
                ModelState.AddModelError("", "Ошибка при создании поста");
                return View(post);
            }

            return RedirectToAction("Index");
        }
    }
}