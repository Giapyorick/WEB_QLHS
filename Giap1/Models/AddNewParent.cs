using System.ComponentModel.DataAnnotations.Schema;

namespace Giap1.Models
{
    public class AddNewParent
    {
        public int ParentId { get; set; }

        public string? ParentName { get; set; }

        public string? PhoneNumber { get; set; }

        public string? Email { get; set; }

        public string? Addresss { get; set; }

        public string? ImgParent { get; set; }
        [NotMapped]
        public IFormFile? formFile { get; set; }
    }
}
