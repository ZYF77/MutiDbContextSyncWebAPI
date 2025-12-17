using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class RtVBom
{
    public string HitemnumberMain { get; set; } = null!;

    public string Hitemnumber { get; set; } = null!;

    public long HinterId { get; set; }

    public long HitemMainId { get; set; }

    public long HitemId { get; set; }

    public decimal Hqty { get; set; }
}
