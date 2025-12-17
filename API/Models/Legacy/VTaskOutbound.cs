using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class VTaskOutbound
{
    public long Id { get; set; }

    public string TaskId { get; set; } = null!;

    public string WhCode { get; set; } = null!;

    public string Tpbarcode { get; set; } = null!;

    public string EndPoint { get; set; } = null!;
}
