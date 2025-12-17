using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicChallengeSub
{
    public long Id { get; set; }

    public long MainId { get; set; }

    public long Acquisitionid { get; set; }

    /// <summary>
    /// 是否合格（0：合格，1：不合格
    /// </summary>
    public int Type { get; set; }

    public string Remark { get; set; } = null!;

    public long? Resourceid { get; set; }

    public decimal MaxValue { get; set; }

    public decimal StdValue { get; set; }

    public decimal MinValue { get; set; }
}
