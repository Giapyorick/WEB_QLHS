using System;
using System.Collections.Generic;

namespace Giap1.Models;

public partial class TblParent
{
    public int ParentId { get; set; }

    public string? ParentName { get; set; }

    public string? PhoneNumber { get; set; }

    public string? Email { get; set; }

    public string? Addresss { get; set; }

    public string? ImgParent { get; set; }

    public virtual ICollection<TblStudent> TblStudents { get; set; } = new List<TblStudent>();
}
