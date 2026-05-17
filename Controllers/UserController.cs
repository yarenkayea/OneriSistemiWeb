using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OneriSistemi.Data;
using OneriSistemi.Models;
using System.Linq;

namespace OneriSistemi.Controllers
{
    public class UserController : Controller
    {
        private readonly AppDbContext _context;

        public UserController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Profile()
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            ViewBag.UserName = HttpContext.Session.GetString("UserName");

            ViewBag.FavoriteCount = _context.UserLists
                .Count(x => x.UserId == userId.Value && x.IsFavorite == true);

            ViewBag.CommentCount = _context.Comments
                .Count(x => x.UserId == userId.Value);

            ViewBag.ListCount = _context.UserLists
                .Count(x => x.UserId == userId.Value);

            return View();
        }

        public IActionResult Favorites()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = HttpContext.Session.GetInt32("UserId").Value;

            var favorites = _context.UserLists
                .Include(x => x.Content)
                .Where(x => x.UserId == userId && x.IsFavorite == true)
                .ToList();

            return View(favorites);
        }

        public IActionResult AddFavorite(int id)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = HttpContext.Session.GetInt32("UserId").Value;

            var existing = _context.UserLists
                .FirstOrDefault(x => x.UserId == userId && x.ContentId == id);

            if (existing == null)
            {
                var favorite = new UserList
                {
                    UserId = userId,
                    ContentId = id,
                    IsFavorite = true,
                    Status = "Favori",
                    Score = 0
                };

                _context.UserLists.Add(favorite);
            }
            else
            {
                existing.IsFavorite = true;
                existing.Status = "Favori";
            }

            _context.SaveChanges();

            return RedirectToAction("Favorites");
        }

        public IActionResult RemoveFavorite(int id)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = HttpContext.Session.GetInt32("UserId").Value;

            var favorite = _context.UserLists
                .FirstOrDefault(x => x.UserId == userId && x.ContentId == id);

            if (favorite != null)
            {
                favorite.IsFavorite = false;
                _context.SaveChanges();
            }

            return RedirectToAction("Favorites");
        }

        public IActionResult MyComments()
        {
            return View();
        }
        public IActionResult AddToMyList(int id, string status)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var existing = _context.UserLists
                .FirstOrDefault(x => x.UserId == userId.Value && x.ContentId == id);

            if (existing == null)
            {
                var item = new UserList
                {
                    UserId = userId.Value,
                    ContentId = id,
                    Status = status,
                    IsFavorite = false,
                    Score = 0
                };

                _context.UserLists.Add(item);
            }
            else
            {
                existing.Status = status;
            }

            _context.SaveChanges();

            return RedirectToAction("MyList");
        }

        public IActionResult MyList(string filter)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var query = _context.UserLists
                .Include(x => x.Content)
                .ThenInclude(x => x.Category)
                .Where(x => x.UserId == userId.Value)
                .AsQueryable();

            if (!string.IsNullOrEmpty(filter))
            {
                query = query.Where(x => x.Status == filter);
            }

            var list = query.ToList();

            return View(list);
        }

        public IActionResult Recommendations()
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Kullanıcının puan verdiği içerikler
            var userRatings = _context.UserLists
                .Include(x => x.Content)
                .Where(x => x.UserId == userId.Value && x.Score > 0)
                .ToList();

            // Eğer hiç puan vermediyse fallback (eski sistem)
            if (userRatings.Count == 0)
            {
                var fallback = _context.Contents
                    .OrderByDescending(x => x.AverageScore)
                    .Take(6)
                    .ToList();

                return View(fallback);
            }

            // En çok sevilen kategoriyi bul
            var favoriteCategoryId = userRatings
                .GroupBy(x => x.Content.CategoryId)
                .OrderByDescending(g => g.Average(x => x.Score))
                .First()
                .Key;

            // Kullanıcının eklediği içerikleri al
            var userContentIds = userRatings
                .Select(x => x.ContentId)
                .ToList();

            // Aynı kategoriden öneri getir
            var recommendations = _context.Contents
                .Where(x => x.CategoryId == favoriteCategoryId &&
                            !userContentIds.Contains(x.ContentId))
                .OrderByDescending(x => x.AverageScore)
                .Take(6)
                .ToList();

            return View(recommendations);
        }
        public IActionResult RemoveFromMyList(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var item = _context.UserLists
                .FirstOrDefault(x => x.UserId == userId.Value && x.ContentId == id);

            if (item != null)
            {
                _context.UserLists.Remove(item);
                _context.SaveChanges();
            }

            return RedirectToAction("MyList");
        }

        public IActionResult ChangeStatus(int id, string status)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var item = _context.UserLists
                .FirstOrDefault(x => x.UserId == userId.Value && x.ContentId == id);

            if (item != null)
            {
                item.Status = status;
                _context.SaveChanges();
            }

            return RedirectToAction("MyList");
        }
        [HttpGet]
        public IActionResult AddContent()
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            ViewBag.Categories = new SelectList(_context.Categories.ToList(), "CategoryId", "CategoryName");
            return View();
        }

        [HttpPost]
        public IActionResult AddContent(Content content)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }
            content.UserId = userId.Value;
            content.IsApproved = false;
            content.AverageScore = 0;

            content.Description = content.Description ?? "Test açıklama";

            _context.Contents.Add(content);
            _context.SaveChanges();

            TempData["Message"] = "İçerik öneriniz admin onayına gönderildi.";
            return RedirectToAction("MyList");
        }
        public IActionResult MyContents()
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            var contents = _context.Contents
                .Include(x => x.Category)
                .Where(x => x.UserId == userId)
                .ToList();

            return View(contents);
        }
    }
}