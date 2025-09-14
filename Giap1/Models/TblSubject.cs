using System;
using System.Collections.Generic;

namespace Giap1.Models;

public partial class TblSubject
{
    public int SubjectId { get; set; }

    public string? SubjectName { get; set; }
    public string? Term {  get; set; }
    public string? ReferenceBook { get; set; }

    public virtual ICollection<TblGrade> TblGrades { get; set; } = new List<TblGrade>();

    public virtual ICollection<TblProgress> TblProgresses { get; set; } = new List<TblProgress>();
}
