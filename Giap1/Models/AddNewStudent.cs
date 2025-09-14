using System.ComponentModel.DataAnnotations.Schema;

namespace Giap1.Models
{
    public class AddNewStudent
    {
        public int StudentId { get; set; }

        public string? StudentName { get; set; }

        public DateOnly? DateOfBirth { get; set; }

        public string? Gender { get; set; }

        public string? Addresss { get; set; }

        public string? ParentPhoneNumber { get; set; }

        public string? ImgStudent { get; set; }

        public int? ClassId { get; set; }

        public int? ParentId { get; set; }
        [NotMapped]
        public IFormFile? formFile { get; set; }
    }
}
