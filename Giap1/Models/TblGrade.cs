using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
namespace Giap1.Models
{
    [Table("tblGrade")]
    public class TblGrade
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
