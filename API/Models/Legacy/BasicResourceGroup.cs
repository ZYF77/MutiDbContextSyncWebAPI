using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicResourceGroup
{
    public long Id { get; set; }

    public string GroupName { get; set; } = null!;

    public string? GroupCode { get; set; }

    public string? StationName { get; set; }

    public string? StationNumber { get; set; }

    public int Status { get; set; }

    public DateTime InterfaceTime { get; set; }

    public string SJson { get; set; } = null!;

    public string SResult { get; set; } = null!;
}
