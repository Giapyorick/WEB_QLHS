using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Giap1.Models;
using Microsoft.AspNetCore.Mvc;

namespace Giap1.Components
{
    [ViewComponent(Name = "News2")]
    public class PostComponet : ViewComponent
    {
        private readonly DoAn1Context _context;

        public PostComponet(DoAn1Context context)
        {
            _context = context;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var listOfPost = (from p in _context.TblNews where (p.IsActive == true) orderby p.PostOrder descending select p).Take(6).ToList();
            return await Task.FromResult((IViewComponentResult)View("Default", listOfPost));
        }
    }
}