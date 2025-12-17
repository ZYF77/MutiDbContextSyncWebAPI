using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class XtUserLoginHistory
{
    public int HInterid { get; set; }

    public string? HUserId { get; set; }

    public long? HResourceId { get; set; }

    public DateTime HBeginTime { get; set; }

    public DateTime? HEndTime { get; set; }

    public long? HpositionId { get; set; }
}
