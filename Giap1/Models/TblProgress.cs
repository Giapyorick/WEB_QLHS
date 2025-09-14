using System;
using System.Collections.Generic;

namespace Giap1.Models;

public partial class TblProgress
{
    public int ProgressId { get; set; }

    public int? StudentId { get; set; }

    public int? SubjectId { get; set; }

    public DateOnly? ProgressDate { get; set; }

    public string? Remarks { get; set; }

    public virtual TblStudent? Student { get; set; }

    public virtual TblSubject? Subject { get; set; }
}
