using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class TempSynchronizePrdWarpleadmtr
{
    public string Warpplanid { get; set; } = null!;

    public string Materialid { get; set; } = null!;

    public double? Requiremtrquantity { get; set; }

    public double? Factleadquantity { get; set; }
}
