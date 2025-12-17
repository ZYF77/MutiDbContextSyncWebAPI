using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class LdYtmplan
{
    public int HinterId { get; set; }

    public long HresourceId { get; set; }

    public int HplanId { get; set; }

    public long Hdzid { get; set; }

    public long Hmfsid { get; set; }

    public string Hdxxh { get; set; } = null!;

    public string Hxj { get; set; } = null!;

    public long HmouldId { get; set; }

    public string? Hmaker { get; set; }

    public int Hstatus { get; set; }

    public DateTime HactionTime { get; set; }

    public int? Hrl { get; set; }

    public long? HytmresourceId { get; set; }
}
