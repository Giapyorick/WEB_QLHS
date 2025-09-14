using Giap1.Models;
using Microsoft.AspNetCore.Mvc;

namespace Giap1.Components
{
    [ViewComponent(Name = "Index1")]
    public class Index1Component : ViewComponent
    {
        private readonly DoAn1Context _context;
        public Index1Component(DoAn1Context context)
        {
            _context = context;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var listofIndex1 = (from i in _context.TblIndex1s
                                where (i.IsActive == true)
                                select i).Take(1).ToList();
            return await Task.FromResult((IViewComponentResult)View("Default",listofIndex1));                    
        }
    }
}
