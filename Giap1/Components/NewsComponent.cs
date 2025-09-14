using Giap1.Models;
using Microsoft.AspNetCore.Mvc;

namespace Giap1.Components
{
    [ViewComponent(Name = "News")]
    public class NewsComponent : ViewComponent
    {
        private readonly DoAn1Context _context;
        public NewsComponent(DoAn1Context context)
        {
            _context = context;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var listofNews = (from i in _context.TblNews
                                where (i.IsActive == true)
                                select i).Take(6).ToList();
            return await Task.FromResult((IViewComponentResult)View("Default", listofNews));
        }
    }
}
