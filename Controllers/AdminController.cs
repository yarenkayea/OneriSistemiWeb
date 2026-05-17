using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Rendering;
using OneriSistemi.Data;
using OneriSistemi.Models;
using System.Linq;

namespace OneriSistemi.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var roleId = HttpContext.Session.GetInt32("RoleId");

            if (roleId == null || roleId != 1)
            {
                context.Result = RedirectToAction("Login", "Account");
            }

            base.OnActionExecuting(context);
        }

        public IActionResult Dashboard()
        {
            ViewBag.UserCount = _context.Users.Count();
            ViewBag.ContentCount = _context.Contents.Count();
            ViewBag.CommentCount = _context.Comments.Count();
            ViewBag.FavoriteCount = _context.UserLists.Count(x => x.IsFavorite == true);

            return View();
        }

        public IActionResult UserList()
        {
            var users = _context.Users.ToList();
            return View(users);
        }

        public IActionResult ContentList()
        {
            var contents = _context.Contents
                .Include(x => x.Category)
                .ToList();

            return View(contents);
        }

        public IActionResult CategoryList()
        {
            var categories = _context.Categories.ToList();
            return View(categories);
        }

        public IActionResult CommentList()
        {
            var comments = _context.Comments
                .Include(x => x.User)
                .Include(x => x.Content)
                .ToList();

            return View(comments);
        }

        [HttpGet]
        public IActionResult AddContent()
        {
            ViewBag.Categories = new SelectList(_context.Categories.ToList(), "CategoryId", "CategoryName");
            return View();
        }

        [HttpPost]
        public IActionResult AddContent(Content content)
        {
            if (ModelState.IsValid)
            {
                _context.Contents.Add(content);
                _context.SaveChanges();

                return RedirectToAction("ContentList");
            }

            ViewBag.Categories = new SelectList(_context.Categories.ToList(), "CategoryId", "CategoryName");
            return View(content);
        }

        [HttpGet]
        public IActionResult EditContent(int id)
        {
            var content = _context.Contents.FirstOrDefault(x => x.ContentId == id);

            if (content == null)
            {
                return NotFound();
            }

            ViewBag.Categories = new SelectList(_context.Categories.ToList(), "CategoryId", "CategoryName");
            return View(content);
        }

        [HttpPost]
        public IActionResult EditContent(Content content)
        {
            if (ModelState.IsValid)
            {
                _context.Contents.Update(content);
                _context.SaveChanges();

                return RedirectToAction("ContentList");
            }

            ViewBag.Categories = new SelectList(_context.Categories.ToList(), "CategoryId", "CategoryName");
            return View(content);
        }

        public IActionResult DeleteContent(int id)
        {
            var content = _context.Contents.FirstOrDefault(x => x.ContentId == id);

            if (content != null)
            {
                _context.Contents.Remove(content);
                _context.SaveChanges();
            }

            return RedirectToAction("ContentList");
        }
        public IActionResult PendingContents()
        {
            var pendingContents = _context.Contents
                .Include(x => x.Category)
                .Where(x => x.IsApproved == false)
                .ToList();

            return View(pendingContents);
        }

        public IActionResult ApproveContent(int id)
        {
            var content = _context.Contents.FirstOrDefault(x => x.ContentId == id);

            if (content != null)
            {
                content.IsApproved = true;
                _context.SaveChanges();
            }

            return RedirectToAction("PendingContents");
        }
        public IActionResult DeleteComment(int id)
        {
            var comment = _context.Comments.FirstOrDefault(x => x.CommentId == id);

            if (comment != null)
            {
                _context.Comments.Remove(comment);
                _context.SaveChanges();
            }

            return RedirectToAction("CommentList");
        }

    }
}