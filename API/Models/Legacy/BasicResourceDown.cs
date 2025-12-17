using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicResourceDown
{
    public int HinterId { get; set; }

    public long HresourceId { get; set; }

    public long HreasonId { get; set; }

    public string HdownMaker { get; set; } = null!;

    public DateTime HdownTime { get; set; }

    public string? HrestoreMaker { get; set; }

    public DateTime? HrestoreTime { get; set; }

    public int? Himpact { get; set; }

    /// <summary>
    /// 0停机1开机
    /// </summary>
    public int? Hstate { get; set; }

    public int? HcheckNums { get; set; }

    public virtual BasicResource Hresource { get; set; } = null!;
}
