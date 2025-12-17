using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicChangeBarcode
{
    public long Id { get; set; }

    public string Czybm { get; set; } = null!;

    public string BarCode { get; set; } = null!;

    public long ResourceId { get; set; }

    public DateTime? DateTime { get; set; }

    public long PlanId { get; set; }
}
