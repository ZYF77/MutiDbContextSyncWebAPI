using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicDepartment
{
    public int HitemId { get; set; }

    public string Hnumber { get; set; } = null!;

    public string Hname { get; set; } = null!;

    public string? Hprincipal { get; set; }

    public string? Htelephone { get; set; }

    public bool HstopFlag { get; set; }

    public string? Hremark { get; set; }

    public int? HparentId { get; set; }

    public int Hlevel { get; set; }

    public bool HendFlag { get; set; }

    public virtual BasicDepartment? Hparent { get; set; }

    public virtual ICollection<BasicDepartment> InverseHparent { get; set; } = new List<BasicDepartment>();
}
