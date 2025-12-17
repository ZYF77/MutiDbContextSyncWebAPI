using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ProductionTeamRecordSub
{
    public long? Id { get; set; }

    public long? MainId { get; set; }

    public long? UserId { get; set; }

    public DateTime? Startdate { get; set; }

    public DateTime? DownDate { get; set; }

    public int? Status { get; set; }

    public string? Remark { get; set; }
}
