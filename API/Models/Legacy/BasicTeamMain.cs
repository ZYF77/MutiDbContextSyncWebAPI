using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicTeamMain
{
    public long? Id { get; set; }

    public string? Code { get; set; }

    public string? Name { get; set; }

    public long? TeamLeaderId { get; set; }

    public long? CreateUserId { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? Remark { get; set; }
}
