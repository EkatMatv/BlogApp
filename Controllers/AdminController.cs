using Microsoft.AspNetCore.Mvc;
using BlogApp.Models;
using BlogApp.Services;

namespace BlogApp.Controllers
{
    public class AdminController : Controller
    {
        private readonly IBlogService _blogService;
        private readonly ILogger<AdminController> _logger;

        public AdminController(IBlogService blogService, ILogger<AdminController> logger)
        {
            _blogService = blogService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BlogPost post)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Не все необходимые данные заполнены корректно");
            }

            var result = await _blogService.CreatePostAsync(post);

            if (!result)
            {
                return BadRequest("Ошибка при создании поста");
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var post = await _blogService.GetPostByIdAsync(id);
            if (post == null)
            {
                return NotFound();
            }

            return View(post);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(BlogPost post)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Не все необходимые данные заполнены корректно");
            }

            var result = await _blogService.UpdatePostAsync(post);

            if (!result)
            {
                return BadRequest("Ошибка при обновлении поста");
            }

            return RedirectToAction("Post", "Home", new { id = post.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _blogService.DeletePostAsync(id);

            if (!result)
            {
                return BadRequest("Ошибка при удалении поста");
            }

            return RedirectToAction("Index", "Home");
        }
    }
}
