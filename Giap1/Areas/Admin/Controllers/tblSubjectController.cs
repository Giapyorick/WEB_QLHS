using Giap1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;

namespace Giap1.Areas.Admin.Controllers
{
    [Area("Admin")]   
    
    public class tblSubjectController : Controller
    {
            private readonly DoAn1Context dcontext;
            public tblSubjectController(DoAn1Context context)
            {
                dcontext = context;
            }
            [HttpGet]
            public IActionResult Add()
            {
                return View();
            }
            [HttpPost]
            public async Task<IActionResult> Add(AddNewSubject anm)
            {
                if (ModelState.IsValid)
                {
                    var item = new TblSubject
                    {

                        SubjectId = anm.SubjectId,
                        SubjectName = anm.SubjectName,
                        Term = anm.Term,
                        ReferenceBook = anm.ReferenceBook,

                    };
                    await dcontext.TblSubjects.AddAsync(item);
                    await dcontext.SaveChangesAsync();
                    return RedirectToAction("List");
                }
                return View();
            }
            [HttpGet]
            public async Task<IActionResult> List(string? searchNamesj, int page = 1, int pageSize = 5)
            {
            var query = dcontext.TblSubjects.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchNamesj))
            {
                query = query.Where(s =>
                    (!string.IsNullOrEmpty(s.SubjectName) && s.SubjectName.Contains(searchNamesj)) ||
                    (!string.IsNullOrEmpty(s.Term) && s.Term.Contains(searchNamesj)) ||
                    (!string.IsNullOrEmpty(s.ReferenceBook) && s.ReferenceBook.Contains(searchNamesj))
                );
            }
            int totalItems = await query.CountAsync();
            var subject = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.TotalPagessj = (int)Math.Ceiling((double)totalItems / pageSize);
            ViewBag.CurrentPagesj = page;

            return View(subject);
        }
            [HttpGet]
            public async Task<IActionResult> Edit(int id)
            {
                var items = await dcontext.TblSubjects.FindAsync(id);
                return View(items);
            }
            [HttpPost]
            public async Task<IActionResult> Edit(TblSubject view)
            {
                var menu = await dcontext.TblSubjects.FindAsync(view.SubjectId);
                if (menu is not null)
                {
                    menu.SubjectName = view.SubjectName;
                    menu.Term = view.Term;
                    menu.ReferenceBook = view.ReferenceBook;
                    await dcontext.SaveChangesAsync();
                }
                return RedirectToAction("List");
            }
            [HttpPost]
            public async Task<IActionResult> Delete(TblSubject view)
            {
            try
            {

                var menu = await dcontext.TblSubjects.AsNoTracking().FirstOrDefaultAsync(x => x.SubjectId == view.SubjectId);
                if (menu is not null)
                {
                    dcontext.TblSubjects.Remove(menu);
                    await dcontext.SaveChangesAsync();
                }
                TempData["SuccessMessage"] = "Xóa môn học thành công";
            }
            catch (DbUpdateException ex)
            {
                TempData["ErrorMessage"] = "Dữ liệu môn học đang được sử dụng nên không thể xóa";
            }
                return RedirectToAction("List");
            }
            public async Task<IActionResult> ExportExcel()
        {
            List<TblSubject> list;
            using (var context = new DoAn1Context())
            {
                list = await context.TblSubjects.ToListAsync();
            }

            var curentdate = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("tblSubject");

                worksheet.Cells["A1"].Value = "SubjectID";
                worksheet.Cells["B1"].Value = "SubjectName";
                worksheet.Cells["C1"].Value = "Term";
                worksheet.Cells["D1"].Value = "ReferenceBook";

                for (int i = 0; i < list.Count; i++)
                {
                    worksheet.Cells[i + 2, 1].Value = list[i].SubjectId;
                    worksheet.Cells[i + 2, 2].Value = list[i].SubjectName;
                    worksheet.Cells[i + 2, 3].Value = list[i].Term;
                    worksheet.Cells[i + 2, 4].Value = list[i].ReferenceBook;
                }

                worksheet.Cells.AutoFitColumns();

                var stream = new MemoryStream(await package.GetAsByteArrayAsync());
                stream.Position = 0;
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"TblSubject{curentdate}.xlsx");
            }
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
                                var subjectname = worksheet.Cells[row, 1].Value?.ToString();
                                var term = worksheet.Cells[row, 2].Value?.ToString();
                                var referencebook = worksheet.Cells[row, 3].Value?.ToString();
                                if (!string.IsNullOrEmpty(subjectname))
                                {
                                    var tblsubject = new TblSubject
                                    {
                                        SubjectName = subjectname,
                                        Term = term,
                                        ReferenceBook = referencebook
                                    };

                                    context.TblSubjects.Add(tblsubject);
                                }
                                else
                                {
                                    TempData["Success"] = $"Bỏ qua dòng {row}: thiếu dữ liệu bắt buộc.";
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

    }
    
}
