using Giap1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Giap1.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class TblMenuController : Controller
    {
        private readonly DoAn1Context dcontext;
        public TblMenuController(DoAn1Context context)
        {
            dcontext = context;
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Add(AddNewMenu anm)
        {
            if (ModelState.IsValid)
            {
                var item = new TblMenu
                {

                    MenuName = anm.MenuName,
                    IsActive = anm.IsActive,
                    ControllerName = anm.ControllerName,
                    ActionName = anm.ActionName,
                    Levels = anm.Levels,
                    ParentId = anm.ParentId,
                    Link = anm.Link,
                    MenuOrder = anm.MenuOrder,
                    Position = anm.Position,
                };
                await dcontext.TblMenus.AddAsync(item);
                await dcontext.SaveChangesAsync();
                return RedirectToAction("List", new { page = 1 });
            }
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> List(string? searchNamem, int page = 1, int pageSize = 5)
        {
            var query = dcontext.TblMenus.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchNamem))
            {
                query = query.Where(s =>
                    (!string.IsNullOrEmpty(s.MenuName) && s.MenuName.Contains(searchNamem)) ||
                    s.MenuId.ToString().Contains(searchNamem) ||
                    (!string.IsNullOrEmpty(s.ControllerName) && s.ControllerName.Contains(searchNamem)) ||
                    (!string.IsNullOrEmpty(s.ActionName) && s.ActionName.Contains(searchNamem))
                );
            }

            int totalItems = await query.CountAsync();
            var students = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.TotalPagesm = (int)Math.Ceiling((double)totalItems / pageSize);
            ViewBag.CurrentPagem = page;

            return View(students);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var items = await dcontext.TblMenus.FindAsync(id);
            return View(items);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(TblMenu view)
        {
            var menu = await dcontext.TblMenus.FindAsync(view.MenuId);
            if (menu is not null)
            {
                menu.MenuName = view.MenuName;
                menu.MenuOrder = view.MenuOrder;
                menu.ParentId = view.ParentId;
                menu.Link = view.Link;
                menu.ActionName = view.ActionName;
                menu.Position = view.Position;
                menu.Levels = view.Levels;
                menu.ControllerName = view.ControllerName;
                menu.IsActive = view.IsActive;

                await dcontext.SaveChangesAsync();
            }
            return RedirectToAction("List", new { page = 1 });
        }
        [HttpPost]
        public async Task<IActionResult> Delete(TblMenu view)
        {
            var menu = await dcontext.TblMenus.AsNoTracking().FirstOrDefaultAsync(x => x.MenuId == view.MenuId);
            if (menu is not null)
            {
                dcontext.TblMenus.Remove(menu);
                await dcontext.SaveChangesAsync();
            }
            return RedirectToAction("List", new { page = 1 });
        }
    }
}
