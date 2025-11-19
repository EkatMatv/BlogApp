using Microsoft.AspNetCore.Mvc;
using BlogApp.Models;
using BlogApp.Services;

namespace BlogApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly IBlogService _blogService;

        public HomeController(IBlogService blogService)
        {
            _blogService = blogService;
        }

        public async Task<IActionResult> Index()
        {
            var posts = await _blogService.GetLatestPostsAsync(10);
            return View(posts ?? new List<BlogPost>());
        }

        public async Task<IActionResult> Post(int id)
        {
            var post = await _blogService.GetPostByIdAsync(id);
            if (post == null)
            {
                return NotFound();
            }
            return View(post);
        }
    }
}