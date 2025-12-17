using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class GyVMaterial
{
    public long Hitemid { get; set; }

    public string Hname { get; set; } = null!;

    public string Hnumber { get; set; } = null!;

    public int? HinvsortId { get; set; }

    public string? HinvSortNumber { get; set; }

    public string? HinvsortName { get; set; }

    public long? Hunitid { get; set; }

    public string? HunitName { get; set; }

    public string Hremark { get; set; } = null!;

    public bool? HStopflag { get; set; }

    public int IsZl { get; set; }

    public decimal Hminpackage { get; set; }

    public string? HitemType { get; set; }

    public string Model { get; set; } = null!;

    public string? Hcusname { get; set; }

    public string Hremark1 { get; set; } = null!;

    public string Hremark2 { get; set; } = null!;

    public string Hremark3 { get; set; } = null!;

    public string? Hwhposition { get; set; }
}
