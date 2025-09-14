using Giap1.Models;
using Microsoft.AspNetCore.Mvc;

namespace Giap1.Components
{
    [ViewComponent(Name = "MenuView")]
    public class MenuViewComponents : ViewComponent
    {
        private readonly DoAn1Context _context;
        public MenuViewComponents(DoAn1Context context)
        {
            _context = context;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var listofMenu = (from m in _context.TblMenus
                              where(m.IsActive == true) && (m.Position ==1)
                              select m).ToList();
            return await Task.FromResult((IViewComponentResult)View("Default",listofMenu));
        }
    }
}
