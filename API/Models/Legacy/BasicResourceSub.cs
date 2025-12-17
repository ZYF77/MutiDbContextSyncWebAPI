using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicResourceSub
{
    public long Id { get; set; }

    public long Mainid { get; set; }

    public long Acquisitionid { get; set; }

    public string Hkey { get; set; } = null!;

    public string? Remark { get; set; }

    public string? ParamValue { get; set; }

    public int? Type { get; set; }

    public DateTime? HlastUpdateDate { get; set; }
}
