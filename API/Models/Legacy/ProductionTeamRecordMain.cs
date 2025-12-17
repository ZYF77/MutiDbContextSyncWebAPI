using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ProductionTeamRecordMain
{
    public long? Id { get; set; }

    public string? Code { get; set; }

    public string? Name { get; set; }

    public long? ClassId { get; set; }

    public DateTime? ClassDate { get; set; }

    public long? WorkCenterId { get; set; }

    public long? TeamMainId { get; set; }

    public long? TeamLeaderId { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? Remark { get; set; }

    public long? UpUserId { get; set; }

    public DateTime? Startdate { get; set; }

    public long? DownUserId { get; set; }

    public DateTime? DownDate { get; set; }

    public int? Status { get; set; }
}
