using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ProductionChallengeRecordMain
{
    public long? Id { get; set; }

    public string? Billno { get; set; }

    public long? TeamRecordMainId { get; set; }

    public long? MaterialId { get; set; }

    public string? BarCode { get; set; }

    /// <summary>
    /// 是否合格（0：合格，1：不合格
    /// </summary>
    public int? Qualified { get; set; }

    public long? ClassId { get; set; }

    public long? WorkCenterId { get; set; }

    public DateOnly? ClassDate { get; set; }

    /// <summary>
    /// 是否启用（0：启用，1：禁用
    /// </summary>
    public int? Status { get; set; }

    public long? CreateUserId { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? Remark { get; set; }

    public long? ProcId { get; set; }

    public DateTime? InterfaceTime { get; set; }

    public string? SJson { get; set; }
}
