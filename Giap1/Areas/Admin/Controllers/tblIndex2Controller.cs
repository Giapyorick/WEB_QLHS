using Giap1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Giap1.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class tblIndex2Controller : Controller
    {
        private readonly DoAn1Context dcontext;
        public tblIndex2Controller(DoAn1Context context)
        {
            dcontext = context;
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Add(AddNewsIndex2 ani2)
        {
            if (ModelState.IsValid)
            {
                var item = new TblIndex2
                {
                    IDIndex2 = ani2.IDIndex2,
                    Title1 = ani2.Title1,
                    Description1 = ani2.Description1,
                    Title2 = ani2.Title2,
                    Description2 = ani2.Description2,
                    Title3 = ani2.Title3,
                    Description3 = ani2.Description3,
                    IsActive = ani2.IsActive
                };
                await dcontext.TblIndex2s.AddAsync(item);
                await dcontext.SaveChangesAsync();
                return RedirectToAction("List");
            }
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> List()
        {
            var items = await dcontext.TblIndex2s.ToListAsync();
            return View(items);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var items = await dcontext.TblIndex2s.FindAsync(id);
            return View(items);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(TblIndex2 view)
        {
            var menu = await dcontext.TblIndex2s.FindAsync(view.IDIndex2);
            if (menu is not null)
            {
                menu.IDIndex2 = view.IDIndex2;
                menu.Title1 = view.Title1;
                menu.Description1 = view.Description1;
                menu.Title2 = view.Title2;
                menu.Description2 = view.Description2;
                menu.Title3 = view.Title3;
                menu.Description3 = view.Description3;
                menu.IsActive = view.IsActive;

                await dcontext.SaveChangesAsync();
            }
            return RedirectToAction("List");
        }
        [HttpPost]
        public async Task<IActionResult> Delete(TblIndex2 view)
        {
            var menu = await dcontext.TblIndex2s.AsNoTracking().FirstOrDefaultAsync(x => x.IDIndex2 == view.IDIndex2);
            if (menu is not null)
            {
                dcontext.TblIndex2s.Remove(menu);
                await dcontext.SaveChangesAsync();
            }
            return RedirectToAction("List");
        }
    }
}
