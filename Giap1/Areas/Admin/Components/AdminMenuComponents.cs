using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Giap1.Models;
using Microsoft.AspNetCore.Mvc;

namespace Giap1.Areas.Admin.Components
{
    [ViewComponent(Name = "AdminMenu")]
    public class AdminMenuComponents : ViewComponent
    {
        private readonly DoAn1Context _context;
        public AdminMenuComponents(DoAn1Context context)
        {
            _context = context;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var mnList = (from mn in _context.TblAdminMenus
                          where(mn.IsActive == true)
                          select mn).ToList();
            return await Task.FromResult((IViewComponentResult)View("Default",mnList));
        }
        
    }
}