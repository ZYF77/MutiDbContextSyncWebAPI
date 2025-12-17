using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class VBasicTeamMain
{
    public long? Id { get; set; }

    public long? TeamLeaderId { get; set; }

    public string? Code { get; set; }

    public string? Name { get; set; }

    public string TeamLeaderCode { get; set; } = null!;

    public string TeamLeaderName { get; set; } = null!;
}
