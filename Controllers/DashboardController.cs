using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using BlogApp.Models;
using BlogApp.Services;
using System.Security.Claims;

namespace BlogApp.Controllers
{
    [Authorize] // Только для авторизованных пользователей
    public class DashboardController : Controller
    {
        private readonly IBlogService _blogService;

        public DashboardController(IBlogService blogService)
        {
            _blogService = blogService;
        }

        // GET: /Dashboard - личный кабинет со списком постов пользователя
        public async Task<IActionResult> Index()
        {
            // Получаем ID текущего пользователя
            var userId = GetCurrentUserId();
            if (userId == null) return RedirectToAction("Login", "Account");

            // Получаем посты только этого пользователя
            var userPosts = await _blogService.GetUserPostsAsync(userId.Value);
            return View(userPosts);
        }

        // GET: /Dashboard/Edit/5 - редактирование своего поста
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == null) return RedirectToAction("Login", "Account");

            var post = await _blogService.GetPostByIdAsync(id);

            // Проверяем, что пост существует и принадлежит пользователю
            if (post == null || post.UserId != userId)
            {
                return NotFound();
            }

            return View(post);
        }

        // POST: /Dashboard/Edit - сохранение изменений
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(BlogPost post)
        {
            if (!ModelState.IsValid)
            {
                return View(post);
            }

            var userId = GetCurrentUserId();
            if (userId == null) return RedirectToAction("Login", "Account");

            var result = await _blogService.UpdatePostAsync(post, userId.Value);

            if (!result)
            {
                ModelState.AddModelError("", "Ошибка при обновлении поста или нет прав");
                return View(post);
            }

            return RedirectToAction("Index");
        }

        // POST: /Dashboard/Delete/5 - удаление своего поста
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == null) return RedirectToAction("Login", "Account");

            var result = await _blogService.DeletePostAsync(id, userId.Value);

            if (!result)
            {
                return BadRequest("Ошибка при удалении поста или нет прав");
            }

            return RedirectToAction("Index");
        }

        // Вспомогательный метод для получения ID текущего пользователя
        private int? GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdClaim, out int userId))
            {
                return userId;
            }
            return null;
        }
    }
}
