using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ProductionChallengeRecordSub
{
    public long? Id { get; set; }

    public long? MainId { get; set; }

    public long? Acquisitionid { get; set; }

    /// <summary>
    /// 是否合格（0：合格，1：不合格
    /// </summary>
    public string? Hvalue { get; set; }

    public string? Remark { get; set; }

    public DateTime? CreateDate { get; set; }

    public long? Resourceid { get; set; }
}
