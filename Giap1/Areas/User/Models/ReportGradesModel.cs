using Giap1.Models;

namespace Giap1.Areas.User.Models
{
    public class ReportGradesModel
    {
        public TblReport Report { get; set; }
        public List<TblGrade> Grades { get; set; }

        public TblStudent Student { get; set; }
    }
}
