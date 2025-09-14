using Giap1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Giap1.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class tblNewsController : Controller
    {
                
            private readonly DoAn1Context _context;
            public tblNewsController(DoAn1Context context)
            {
                _context = context;
            }
            [HttpGet]
            public IActionResult Add()
            {
                return View();
            }
           /* [Route("/Tblnews-{slug}-{id:long}.html", Name = "Details")]*/
/*            public IActionResult Details(long? id)
            {
                if (id == null) return NotFound();
                var news = _context.TblNews.FirstOrDefault(m => (m.NewsID == id) && (m.IsActive == true));
                if (news == null) return NotFound();
                return View(news);
            }*/
            [HttpPost]
            public async Task<IActionResult> Add(AddNewNews ann)
            {
                if (ModelState.IsValid)
                {
                    var currentDateTime = DateTime.Now;
                    var news = new TblNews
                    {
                        NewsID = ann.NewsID,
                        Title = ann.Title,
                        Contents = ann.Contents,
                        Category = ann.Category,
                        ImgNews = ann.ImgNews,
                        IsActive = ann.IsActive,
                        Link = ann.Link,
                        Author = ann.Author,
                        CreateDate = currentDateTime,
                        PostOrder = ann.PostOrder,
                        MenuID = ann.MenuID,
                    };
                    await _context.TblNews.AddAsync(news);
                    await _context.SaveChangesAsync();
                    return RedirectToAction("List", new { page = 1 });
            }
                return View();
            }
            [HttpGet]
            public async Task<IActionResult> List(string? searchNamen, int page = 1, int pageSize = 5)
            {
            var query = _context.TblNews.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchNamen))
            {
                query = query.Where(s =>
                    (!string.IsNullOrEmpty(s.Title) && s.Title.Contains(searchNamen)) ||
                    s.NewsID.ToString().Contains(searchNamen) ||
                    (!string.IsNullOrEmpty(s.Author) && s.Author.Contains(searchNamen)) ||
                    (!string.IsNullOrEmpty(s.Category) && s.Category.Contains(searchNamen))
                );
            }

            int totalItems = await query.CountAsync();
            var students = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.TotalPagesn = (int)Math.Ceiling((double)totalItems / pageSize);
            ViewBag.CurrentPagen = page;

            return View(students);
        }
            [HttpGet]
            public async Task<IActionResult> Edit(int id)
            {
                var items = await _context.TblNews.FindAsync(id);
                return View(items);
            }
            [HttpPost]
            public async Task<IActionResult> Edit(TblNews view)
            {
                var menu = await _context.TblNews.FindAsync(view.NewsID);
                if (menu is not null)
                {
                    menu.NewsID = view.NewsID;
                    menu.Title = view.Title;
                    menu.Contents = view.Contents;
                    menu.Category = view.Category;
                    menu.ImgNews = view.ImgNews;
                    menu.IsActive = view.IsActive;
                    menu.Link = view.Link;
                    menu.Author = view.Author;
                    menu.CreateDate = view.CreateDate;
                    menu.PostOrder = view.PostOrder;
                    menu.MenuID = view.MenuID;

                    await _context.SaveChangesAsync();
                }
                return RedirectToAction("List", new { page = 1 });
        }
            [HttpPost]
            public async Task<IActionResult> Delete(TblNews view)
            {
                var menu = await _context.TblNews.AsNoTracking().FirstOrDefaultAsync(x => x.NewsID == view.NewsID);
                if (menu is not null)
                {
                    _context.TblNews.Remove(menu);
                    await _context.SaveChangesAsync();
                }
                return RedirectToAction("List", new { page = 1 });
        }
        }
}
