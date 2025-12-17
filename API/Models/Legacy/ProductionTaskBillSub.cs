using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ProductionTaskBillSub
{
    /// <summary>
    /// ID
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 序号
    /// </summary>
    public int HsubNo { get; set; }

    /// <summary>
    /// 任务单ID
    /// </summary>
    public long HtaskBillId { get; set; }

    /// <summary>
    /// 工序ID
    /// </summary>
    public long HprocId { get; set; }

    /// <summary>
    /// 完成数量
    /// </summary>
    public decimal HreportQty { get; set; }

    /// <summary>
    /// 生产时间
    /// </summary>
    public DateTime? HmakerDate { get; set; }

    /// <summary>
    /// 生产人ID
    /// </summary>
    public long? HmakerId { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Hremark { get; set; } = null!;

    /// <summary>
    /// 创建人ID
    /// </summary>
    public long? HcreateUserId { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime? HcreateDate { get; set; }

    /// <summary>
    /// 最后修改人ID
    /// </summary>
    public long? HlastUpdateUserId { get; set; }

    /// <summary>
    /// 最后修改时间
    /// </summary>
    public DateTime? HlastUpdateDate { get; set; }

    public int? HprocType { get; set; }

    public decimal? HgoodQty { get; set; }

    public decimal? HbadQty { get; set; }
}
