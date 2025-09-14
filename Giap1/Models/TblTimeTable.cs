using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Giap1.Models
{
    [Table("tblTimeTable")]
    public class TblTimeTable
    {
        [Key]
        public int ID { get; set; }
        public string? DayOfWeek { get; set; }
        public int TimeSlot { get; set; }
        public int SubjectID { get; set; }
        public int TeacherID { get; set; }
        public string? Room { get; set; }
    }
}
