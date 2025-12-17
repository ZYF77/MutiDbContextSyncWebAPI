using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ProductionTongguolv
{
    public long Fid { get; set; }

    public string? Hcode { get; set; }

    public string Hname { get; set; } = null!;

    public int Htongguo { get; set; }

    public DateOnly Hdate { get; set; }
}
