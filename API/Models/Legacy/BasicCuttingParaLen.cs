using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicCuttingParaLen
{
    public long Id { get; set; }

    public string WireType { get; set; } = null!;

    public string Diameter { get; set; } = null!;

    public int LenMin { get; set; }

    public int LenMax { get; set; }

    public decimal Value { get; set; }

    public decimal Value2 { get; set; }
}
