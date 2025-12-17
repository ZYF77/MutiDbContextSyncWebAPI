using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicProductionTemplateMain
{
    public long? Id { get; set; }

    public long? WorkCenterId { get; set; }

    public int? Status { get; set; }

    public long? CreateUserId { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? Remark { get; set; }

    public int? Interval { get; set; }

    public int? Earlywarning { get; set; }
}
