using Giap1.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Giap1.Areas.User.Models
{
    [Table("tblSUser")]
    public class tblSUser
    {
        [Key]
        public int SUser { get; set; }
        public string? SUserName { get; set; }
        public string? SPassword { get; set; }
        public string? SParentPhone { get; set; }
        public int StudentID { get; set; }
        public bool? IsActive { get; set; }
       

        [ForeignKey("StudentID")]
        public virtual TblStudent? Student { get; set; }
    }
}
