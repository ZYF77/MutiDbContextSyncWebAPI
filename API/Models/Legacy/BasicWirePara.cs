using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicWirePara
{
    public int Id { get; set; }

    public string WireType { get; set; } = null!;

    public string Diameter { get; set; } = null!;

    public double Max { get; set; }

    public double Min { get; set; }

    public int WireCoreQty { get; set; }
}
