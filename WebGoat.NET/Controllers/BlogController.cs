using WebGoatCore.Models;
using WebGoatCore.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;

namespace WebGoatCore.Controllers
{
    [Route("[controller]/[action]")]
    public class BlogController : Controller
    {
        private readonly BlogEntryRepository _blogEntryRepository;
        private readonly BlogResponseRepository _blogResponseRepository;

        public BlogController(BlogEntryRepository blogEntryRepository, BlogResponseRepository blogResponseRepository, NorthwindContext context)
        {
            _blogEntryRepository = blogEntryRepository;
            _blogResponseRepository = blogResponseRepository;
        }

        public IActionResult Index()
        {
            return View(_blogEntryRepository.GetTopBlogEntries());
        }

        [HttpGet("{entryId}")]
        public IActionResult Reply(int entryId)
        {
            return View(_blogEntryRepository.GetBlogEntry(entryId));
        }

        [HttpPost("{entryId}")]
        [ValidateAntiForgeryToken]
        public IActionResult Reply(int entryId, string contents)
        {
             try
            {
                var validatedContent = new BlogContent(contents);
                var userName = User?.Identity?.Name ?? "Anonymous";

                var response = new BlogResponse(
                    blogEntryId: entryId,
                    author: userName,
                    content: validatedContent,
                    responseDate: DateTime.Now
                );

                _blogResponseRepository.CreateBlogResponse(response);
                return RedirectToAction("Index");
            }
            catch (ArgumentException ex)
            {
                // Fail Securely: Vis en kontrolleret fejlbesked uden stack trace
                ModelState.AddModelError(string.Empty, ex.Message);
                var blogEntry = _blogEntryRepository.GetBlogEntry(entryId);
                return View(blogEntry);
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Create() => View();

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Create(string title, string contents)
        {
            var blogEntry = _blogEntryRepository.CreateBlogEntry(title, contents, User!.Identity!.Name!);
            return View(blogEntry);
        }

    }
}