namespace Giap1.Models
{
    public class AddNewGrade
    {
        public int GradeId { get; set; }

        public int? StudentId { get; set; }

        public int? SubjectId { get; set; }

        public double? Grade { get; set; }

        public string? Term { get; set; }

        public virtual TblStudent? Student { get; set; }

        public virtual TblSubject? Subject { get; set; }
    }
}
