using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class VBasicChallengeMain
{
    public long? Id { get; set; }

    public long? HworkCenterId { get; set; }

    public long? MaterialId { get; set; }

    public string? BarCode { get; set; }

    public string Hnumber { get; set; } = null!;

    public string Hname { get; set; } = null!;

    public string Hmodel { get; set; } = null!;

    public string Qualified { get; set; } = null!;

    public int? Aqualified { get; set; }

    public string ProcCode { get; set; } = null!;

    public string ProcName { get; set; } = null!;

    public long? ProcId { get; set; }
}
