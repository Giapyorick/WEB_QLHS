using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Giap1.Models
{
    [Table("tblIndex2")]
    public class TblIndex2
    {
        [Key]
        public int IDIndex2 { get; set; }
        public string? Title1 { get; set; }
        public string? Description1 { get; set; }
        public string? Title2 { get; set; }
        public string? Description2 { get; set; }
        public string? Title3 { get; set; }
        public string? Description3 { get; set; }
        public bool? IsActive { get; set; }
    }
}
