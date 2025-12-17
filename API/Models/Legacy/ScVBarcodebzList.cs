using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ScVBarcodebzList
{
    public long? HresourceId { get; set; }

    public string HbarcodeCp { get; set; } = null!;

    public string Hbarcode { get; set; } = null!;

    public string Hpackagekey { get; set; } = null!;

    public long Hitemid { get; set; }

    public string? Hnumber { get; set; }

    public int Hminpackage { get; set; }
}
