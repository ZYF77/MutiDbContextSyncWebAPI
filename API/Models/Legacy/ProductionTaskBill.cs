using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ProductionTaskBill
{
    /// <summary>
    /// ID
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 任务单号
    /// </summary>
    public string HtaskBillNo { get; set; } = null!;

    /// <summary>
    /// 物料ID
    /// </summary>
    public long HmaterialId { get; set; }

    /// <summary>
    /// 日期
    /// </summary>
    public DateTime Hdate { get; set; }

    /// <summary>
    /// 状态
    /// </summary>
    public int Hstatus { get; set; }

    /// <summary>
    /// 计划数量
    /// </summary>
    public decimal Hqty { get; set; }

    /// <summary>
    /// 完成数量
    /// </summary>
    public decimal HreportQty { get; set; }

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

    /// <summary>
    /// 批次号
    /// </summary>
    public string? HproductBatch { get; set; }

    public long? HworkCenterId { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Hremark1 { get; set; }

    public decimal? Hbfqty { get; set; }

    public long? HstartUserId { get; set; }

    public DateTime? Hstartdate { get; set; }

    public long? HendUserId { get; set; }

    public DateTime? Henddate { get; set; }
}
