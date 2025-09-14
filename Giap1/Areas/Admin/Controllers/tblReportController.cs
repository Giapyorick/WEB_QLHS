using Giap1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;
using OfficeOpenXml;

namespace Giap1.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class tblReportController : Controller
    {
        private readonly DoAn1Context _context;

        public tblReportController(DoAn1Context context)
        {
            _context = context;
        }
        public void LayDL()
        {
            var students = _context.TblStudents
                .Select(s => new SelectListItem
                {
                    Value = s.StudentId.ToString(),
                    Text = s.StudentName
                }).ToList();

            ViewBag.Students = new SelectList(students, "Value", "Text");
        }

        [HttpGet]
        public IActionResult Add()
        {
            LayDL();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(AddNewReport anr)
        {
            if (ModelState.IsValid)
            {
                var currentDay = DateOnly.FromDateTime(DateTime.Now);
                var item = new TblReport
                {
                    ReportId = anr.ReportId,
                    StudentId = anr.StudentId,
                    ReportDate = currentDay,
                    Content = anr.Content,
                    Inspection = anr.Inspection
                };
                await _context.TblReports.AddAsync(item);
                await _context.SaveChangesAsync();

                return RedirectToAction("List", new { page = 1 });
            }
            LayDL();
            return View(anr);
        }

        [HttpGet]
        public async Task<IActionResult> List(string? searchNamer, int page = 1, int pageSize = 5)
        {
            LayDL();
            var query = _context.TblReports.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchNamer))
            {
                query = query.Where(s =>
                    s.ReportId.ToString() == searchNamer ||
                    s.StudentId.ToString().Contains(searchNamer)
                );
            }

            int totalItems = await query.CountAsync();
            var students = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.TotalPagesr = (int)Math.Ceiling((double)totalItems / pageSize);
            ViewBag.CurrentPager = page;

            return View(students);
        }
        [HttpGet]
        public async Task<IActionResult> Edit (int ID)
        {
            var items = await _context.TblReports.FindAsync(ID);
            LayDL();
            return View(items);
        }

        [HttpPost]
        public async Task<IActionResult> Edit (TblReport report)
        {
            var item = await _context.TblReports.FindAsync(report.ReportId);
            if (item is not null)
            {
                item.StudentId = report.ReportId;
                item.ReportId = report.ReportId;
                item.Content = report.Content;
                item.ReportDate = report.ReportDate;
                item.Inspection = report.Inspection;

                await _context.SaveChangesAsync();
            }
            LayDL();
            return RedirectToAction("List", new { page = 1 });
        }
        [HttpPost]
        public async Task<IActionResult> Delete(TblReport view)
        {
            try
            {
                var std = await _context.TblReports.AsNoTracking().FirstOrDefaultAsync(s => s.ReportId == view.ReportId);
                if (std is not null)
                {
                    _context.TblReports.Remove(std);
                    await _context.SaveChangesAsync();
                }
                TempData["SuccessMessage"] = "Xóa báo cáo thành công";
            }
            catch(DbUpdateException ex)
            {
                TempData["ErrorMessage"] = "Không thể xóa do báo cáo đang được sử dụng";
            }
            return RedirectToAction("List", new { page = 1 });
        }
        public async Task<IActionResult> ExportExcel()
        {
            List<TblReport> list;
            using (var context = new DoAn1Context())
            {
                list = await context.TblReports.ToListAsync();
            }

            var curentdate = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("TblStudent");

                worksheet.Cells["A1"].Value = "ReportID";
                worksheet.Cells["B1"].Value = "StudentID";
                worksheet.Cells["C1"].Value = "Date";
                worksheet.Cells["D1"].Value = "Contents";
                worksheet.Cells["E1"].Value = "Inspection";

                for (int i = 0; i < list.Count; i++)
                {
                    worksheet.Cells[i + 2, 1].Value = list[i].ReportId;
                    worksheet.Cells[i + 2, 2].Value = list[i].StudentId;
                    worksheet.Cells[i + 2, 3].Value = list[i].ReportDate.ToString();
                    worksheet.Cells[i + 2, 4].Value = list[i].Content;
                    worksheet.Cells[i + 2, 5].Value = list[i].Inspection;
                }

                worksheet.Cells.AutoFitColumns();

                var stream = new MemoryStream(await package.GetAsByteArrayAsync());
                stream.Position = 0;
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"TblReports{curentdate}.xlsx");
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
            List<string> Thongbaoloi = new List<string>();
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
                                var studentid = worksheet.Cells[row, 1].Value?.ToString();
                                var date = worksheet.Cells[row, 2].Value?.ToString();
                                var contents = worksheet.Cells[row, 3].Value?.ToString();
                                var inspection = worksheet.Cells[row, 4].Value?.ToString();
                                var datee = date.Substring(0, 10);
                                var dateonly = DateOnly.Parse(datee);
                                if (!string.IsNullOrEmpty(studentid))
                                {
                                    var tblreport = new TblReport
                                    {
                                        StudentId = int.TryParse(studentid, out int student) ? student : 0,
                                        ReportDate = dateonly,
                                        Content = contents,
                                        Inspection = inspection

                                    };

                                    context.TblReports.Add(tblreport);
                                }
                                else
                                {
                                    Thongbaoloi.Add($"Bỏ qua dòng {row}: thiếu dữ liệu bắt buộc.");
                                    return RedirectToAction("ViewImport");
                                }
                            }


                            if (Thongbaoloi.Count == 0)
                            {
                                try
                                {
                                    await context.SaveChangesAsync();
                                    TempData["SuccessMessage"] = "Import dữ liệu thành công!";
                                }
                                catch (Exception ex)
                                {
                                    TempData["ErrorMessage"] = "Có lỗi khi lưu dữ liệu: " + ex.InnerException?.Message ?? ex.Message;
                                }
                            }
                            else
                            {
                                TempData["ErrorMessage"] = string.Join("<br/>", Thongbaoloi);
                            }

                        }
                    }
                }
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
