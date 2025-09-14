using Giap1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Giap1.Controllers
{
    public class TblNewsController : Controller
    {
        private readonly DoAn1Context _context;
        public TblNewsController(DoAn1Context context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }
       [Route("/Tblnews-{slug}-{id:long}.html",Name = "Details")]
        public IActionResult Details(long? id)
        {
            if (id == null) return NotFound();
            var news = _context.TblNews.FirstOrDefault(m =>( m.NewsID == id) && (m.IsActive == true));
            if (news == null) return NotFound();
            return View(news);
        }
        [HttpPost]
        public async Task<IActionResult> Add(AddNewNews ann)
        {
            if (ModelState.IsValid)
            {
                var news = new TblNews
                {
                   NewsID = ann.NewsID,
                   Title = ann.Title,
                   Contents = ann.Contents,
                   Category = ann.Category,
                   ImgNews = ann.ImgNews,
                   IsActive = ann.IsActive,
                   
                };
                await _context.TblNews.AddAsync(news);
                await _context.SaveChangesAsync();
                return RedirectToAction("List");
            }
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> List()
        {
            var news = await _context.TblNews.ToListAsync();
            return View(news);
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

                await _context.SaveChangesAsync();
            }
            return RedirectToAction("List");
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
            return RedirectToAction("List");
        }
    }
}
