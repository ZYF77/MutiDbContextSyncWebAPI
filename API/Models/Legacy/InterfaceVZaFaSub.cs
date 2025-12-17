using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class InterfaceVZaFaSub
{
    public long? Id { get; set; }

    public decimal CostUomqty { get; set; }

    public string? ItemInfo { get; set; }

    public string? ItemVersion { get; set; }

    public string CustomerInfo { get; set; } = null!;

    public string WhMan { get; set; } = null!;

    public string? Wh { get; set; }
}
