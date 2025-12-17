using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class MaterialAttribute
{
    public long Id { get; set; }

    public long Materialid { get; set; }

    public string Attribute { get; set; } = null!;

    public decimal DryingTime { get; set; }

    public string? MaterialCode { get; set; }
}
