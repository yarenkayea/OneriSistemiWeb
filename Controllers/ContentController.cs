using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OneriSistemi.Data;
using OneriSistemi.Models;
using System.Linq;

namespace OneriSistemi.Controllers
{
    public class ContentController : Controller
    {
        private readonly AppDbContext _context;

        public ContentController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var contents = _context.Contents
                .Include(x => x.Category)
                .Include(x => x.User)
                .Where(x => x.IsApproved == true)
                .ToList();

            return View(contents);
        }

        public IActionResult Movies()
        {
            var movies = _context.Contents
                .Include(x => x.Category)
                .Where(x => x.ContentType == "Film" && x.IsApproved == true)
                .ToList();

            return View(movies);
        }

        public IActionResult Series()
        {
            var series = _context.Contents
                .Include(x => x.Category)
                .Where(x => x.ContentType == "Dizi" && x.IsApproved == true)
                .ToList();

            return View(series);
        }

        public IActionResult Books()
        {
            var books = _context.Contents
                .Include(x => x.Category)
                .Where(x => x.ContentType == "Kitap" && x.IsApproved == true)
                .ToList();

            return View(books);
        }

        public IActionResult Details(int id)
        {
            var content = _context.Contents
                .Include(x => x.Category)
                .FirstOrDefault(x => x.ContentId == id && x.IsApproved == true);

            if (content == null)
            {
                return NotFound();
            }

            var comments = _context.Comments
                .Include(x => x.User)
                .Where(x => x.ContentId == id)
                .ToList();

            ViewBag.Comments = comments;

            return View(content);
        }

        public IActionResult Search(string searchText, string contentType)
        {
            var contents = _context.Contents
                .Include(x => x.Category)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                string search = searchText.Trim().ToLower();

                contents = contents.Where(x =>
                    x.Title.ToLower().Contains(search) ||
                    x.Description.ToLower().Contains(search)
                );
            }

            if (!string.IsNullOrWhiteSpace(contentType))
            {
                string type = contentType.Trim().ToLower();

                contents = contents.Where(x =>
                    x.ContentType.ToLower() == type
                );
            }

            ViewBag.SearchText = searchText;
            ViewBag.ContentType = contentType;

            return View(contents.ToList());
        }

        [HttpPost]
        public IActionResult AddComment(int contentId, string commentText)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (!string.IsNullOrEmpty(commentText))
            {
                var comment = new Comment
                {
                    UserId = userId.Value,
                    ContentId = contentId,
                    CommentText = commentText
                };

                _context.Comments.Add(comment);
                _context.SaveChanges();
            }

            return RedirectToAction("Details", new { id = contentId });
        }

        [HttpPost]
        public IActionResult RateContent(int contentId, int score)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (score < 1 || score > 10)
            {
                return RedirectToAction("Details", new { id = contentId });
            }

            var userList = _context.UserLists
                .FirstOrDefault(x => x.UserId == userId.Value && x.ContentId == contentId);

            if (userList == null)
            {
                userList = new UserList
                {
                    UserId = userId.Value,
                    ContentId = contentId,
                    Score = score,
                    IsFavorite = false,
                    Status = "Puanlandı"
                };

                _context.UserLists.Add(userList);
            }
            else
            {
                userList.Score = score;
                userList.Status = "Puanlandı";
            }

            _context.SaveChanges();

            var scores = _context.UserLists
                .Where(x => x.ContentId == contentId && x.Score > 0)
                .Select(x => x.Score)
                .ToList();

            var content = _context.Contents.FirstOrDefault(x => x.ContentId == contentId);

            if (content != null && scores.Count > 0)
            {
                content.AverageScore = (decimal)scores.Average();
                _context.SaveChanges();
            }

            return RedirectToAction("Details", new { id = contentId });
        }
    }
}