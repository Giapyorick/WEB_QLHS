using Giap1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Giap1.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class tblIndex1Controller : Controller
    {
        private readonly DoAn1Context _context;
        public tblIndex1Controller(DoAn1Context context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Add(AddNewIndex1 ani1)
        {
            if (ModelState.IsValid)
            {
                var item = new TblIndex1
                {
                    IDIndex1 = ani1.IDIndex1,
                    Title = ani1.Title,
                    Title2 = ani1.Title2,
                    BigIMG = ani1.BigIMG,
                    SubTitle = ani1.SubTitle,
                    InsTitle = ani1.InsTitle,
                    SubInsTilte = ani1.SubInsTilte,
                    InsIMG = ani1.InsIMG,
                    Tick1 = ani1.Tick1,
                    Tick2 = ani1.Tick2,
                    Tick3 = ani1.Tick3,
                    IsActive = ani1.IsActive,
                };
                await _context.TblIndex1s.AddAsync(item);
                await _context.SaveChangesAsync();
                return RedirectToAction("List");
            }
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> List()
        {
            var items = await _context.TblIndex1s.ToListAsync();
            return View(items);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var items = await _context.TblIndex1s.FindAsync(id);
            return View(items);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(TblIndex1 view)
        {
            var menu = await _context.TblIndex1s.FindAsync(view.IDIndex1);
            if (menu is not null)
            {
                menu.IDIndex1 = view.IDIndex1;
                menu.Title = view.Title;
                menu.Title2 = view.Title2;
                menu.BigIMG = view.BigIMG;
                menu.SubTitle = view.SubTitle;
                menu.InsTitle = view.InsTitle;
                menu.SubInsTilte = view.SubInsTilte;
                menu.InsIMG = view.InsIMG;
                menu.Tick1 = view.Tick1;
                menu.Tick2 = view.Tick2;
                menu.Tick3 = view.Tick3;
                menu.IsActive = view.IsActive;

                await _context.SaveChangesAsync();
            }
            return RedirectToAction("List");
        }
        [HttpPost]
        public async Task<IActionResult> Delete(TblIndex1 view)
        {
            var menu = await _context.TblIndex1s.AsNoTracking().FirstOrDefaultAsync(x => x.IDIndex1 == view.IDIndex1);
            if (menu is not null)
            {
                _context.TblIndex1s.Remove(menu);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("List");
        }
    }
}
