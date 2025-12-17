using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicPlc
{
    public long Id { get; set; }

    public long WorkCenterId { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Hkey { get; set; } = null!;

    public string Remark { get; set; } = null!;

    public int Type { get; set; }

    public string Hstartkey { get; set; } = null!;

    public int ConnectStatus { get; set; }

    public DateTime ConnectDate { get; set; }
}
