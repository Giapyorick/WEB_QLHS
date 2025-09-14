using Giap1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;

namespace Giap1.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class tblClassController : Controller
    {
        private readonly DoAn1Context dcontext;
        public tblClassController(DoAn1Context context)
        {
            dcontext = context;
        }
        public void LayDL()
        {
            var teacher = dcontext.TblTeachers
                .Select(t => new SelectListItem
                {
                    Value = t.TeacherId.ToString(),
                    Text = t.TeacherName
                }).ToList();
            ViewBag.Teachers = new SelectList(teacher, "Value", "Text");
        }
        [HttpGet]
        public IActionResult Add()
        {
            LayDL();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Add(AddNewClass anm)
        {
            if (ModelState.IsValid)
            {
                var item = new TblClass
                {

                    ClassId = anm.ClassId,
                    ClassName = anm.ClassName,
                    TeacherId = anm.TeacherId,
                    Quantity = anm.Quantity,
                    Term = anm.Term

                };
                await dcontext.TblClasses.AddAsync(item);
                await dcontext.SaveChangesAsync();
                return RedirectToAction("List", new { page = 1 });
            }

            LayDL();
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> List( string? searchNameC, int page = 1, int pageSize = 5)
        {
            LayDL();
            var query = dcontext.TblClasses.AsQueryable();
            ViewBag.Rolec = HttpContext.Session.GetString("Role");
            if (!string.IsNullOrWhiteSpace(searchNameC))
            {
                query = query.Where(s =>
                    (!string.IsNullOrEmpty(s.ClassName) && s.ClassName.Contains(searchNameC)) ||
                    (!string.IsNullOrEmpty(s.Term) && s.Term.Contains(searchNameC)) ||
                    s.ClassId.ToString().Contains(searchNameC)

                );
            }
            int totalItems = await query.CountAsync();
            var classes = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.TotalPagesC = (int)Math.Ceiling((double)totalItems / pageSize);
            ViewBag.CurrentPageC = page;

            return View(classes);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var items = await dcontext.TblClasses.FindAsync(id);

            LayDL();
            return View(items);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(TblClass view)
        {
            var menu = await dcontext.TblClasses.FindAsync(view.ClassId);
            if (menu is not null)
            {
                menu.ClassName = view.ClassName;
                menu.TeacherId = view.TeacherId;
                menu.Quantity = view.Quantity;
                menu.Term = view.Term;
                await dcontext.SaveChangesAsync();
            }
            LayDL();
            return RedirectToAction("List");
        }
        [HttpPost]
        public async Task<IActionResult> Delete(TblClass view)
        {
            try 
            {
                var menu = await dcontext.TblClasses.AsNoTracking().FirstOrDefaultAsync(x => x.ClassId == view.ClassId);
                if (menu is not null)
                {
                    dcontext.TblClasses.Remove(menu);
                    await dcontext.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Xóa lớp học thành công!";
                }
            }
            catch(DbUpdateException ex)
            {
                TempData["ErrorMessage"] = "Không thể xóa lớp học này. Dữ liệu đang được sử dụng.";
            }
            return RedirectToAction("List");
        }
        [HttpGet]
        public IActionResult ViewImport()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ImportExcel(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                TempData["Error"] = "Vui lòng chọn một tệp Excel.";
                return RedirectToAction("ViewImport");
            }

            try
            {
                using (var stream = new MemoryStream())
                {
                    await file.CopyToAsync(stream);
                    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                    using (var package = new ExcelPackage(stream))
                    {
                        var worksheet = package.Workbook.Worksheets[0]; 
                        var rowCount = worksheet.Dimension.Rows;
                        

                        using (var context = new DoAn1Context())
                        {
                            for (int row = 2; row <= rowCount; row++)
                            {
                                var className = worksheet.Cells[row, 1].Value?.ToString();
                                var teacherId = worksheet.Cells[row, 2].Value?.ToString();
                                var quantity = worksheet.Cells[row, 3].Value?.ToString();
                                var term = worksheet.Cells[row, 4].Value?.ToString();

                                if (!string.IsNullOrEmpty(className))
                                {
                                    var tblClass = new TblClass
                                    {
                                        ClassName = className,
                                        TeacherId = int.TryParse(teacherId, out int teacher) ? teacher : 0,
                                        Quantity = int.TryParse(quantity, out int qty) ? qty : 0,
                                        Term = term
                                    };

                                    context.TblClasses.Add(tblClass);
                                    
                                }
                                else
                                {
                                    TempData["Success"] = "$\"Bỏ qua dòng {row}: thiếu dữ liệu bắt buộc ở cột ClassName.\"";
                                    return RedirectToAction("ViewImport");
                                }
                            }
                            try
                            {
                                await context.SaveChangesAsync();
                            }
                            catch (Exception ex)
                            {
                                TempData["Error"] = "Có lỗi khi lưu dữ liệu: " + ex.InnerException?.Message ?? ex.Message;
                                return RedirectToAction("ViewImport");
                            }

                        }
                    }
                }

                TempData["Success"] = "Import dữ liệu thành công!";
                return RedirectToAction("ViewImport");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Có lỗi xảy ra: " + ex.Message;
                return RedirectToAction("ViewImport");
            }
        }

        public async Task<IActionResult> ExportExcel()
        {
            
            List<TblClass> list;
            using (var context = new DoAn1Context()) 
            {
                list = await context.TblClasses.ToListAsync();
            }

            var curentdate = DateTime.Now.ToString("yyyyMMdd_HHmmss"); 
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("TblClass");

                worksheet.Cells["A1"].Value = "ClassID";
                worksheet.Cells["B1"].Value = "ClassName";
                worksheet.Cells["C1"].Value = "TeacherID";
                worksheet.Cells["D1"].Value = "Quantity";
                worksheet.Cells["E1"].Value = "Term";

                for (int i = 0; i < list.Count; i++)
                {
                    worksheet.Cells[i + 2, 1].Value = list[i].ClassId;
                    worksheet.Cells[i + 2, 2].Value = list[i].ClassName;
                    worksheet.Cells[i + 2, 3].Value = list[i].TeacherId;
                    worksheet.Cells[i + 2, 4].Value = list[i].Quantity;
                    worksheet.Cells[i + 2, 5].Value = list[i].Term;
                }

                worksheet.Cells.AutoFitColumns();

                var stream = new MemoryStream(await package.GetAsByteArrayAsync());
                stream.Position = 0; 
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"TblClass_{curentdate}.xlsx");
            }
        }

    }
}

