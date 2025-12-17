using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicChallengeMain
{
    public long Id { get; set; }

    public long MaterialId { get; set; }

    public string BarCode { get; set; } = null!;

    /// <summary>
    /// 是否合格（0：合格，1：不合格
    /// </summary>
    public int Qualified { get; set; }

    /// <summary>
    /// 是否启用（0：启用，1：禁用
    /// </summary>
    public int Status { get; set; }

    public long CreateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public string Remark { get; set; } = null!;

    public long ProcId { get; set; }

    public long HworkCenterId { get; set; }
}
