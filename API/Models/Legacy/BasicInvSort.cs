using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicInvSort
{
    public int HitemId { get; set; }

    public string Hnumber { get; set; } = null!;

    public string Hname { get; set; } = null!;

    public bool HstopFlag { get; set; }

    public string? Hremark { get; set; }

    public int? HparentId { get; set; }

    public int Hlevel { get; set; }

    public bool HendFlag { get; set; }

    public long NewMesId { get; set; }
}
