using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class TempSynchronizePrdOutprdleadmtr
{
    public string Outprdshid { get; set; } = null!;

    public string Materialid { get; set; } = null!;

    public double? Requiremtrquantity { get; set; }

    public double? Factleadquantity { get; set; }

    public string? Leadremark { get; set; }
}
