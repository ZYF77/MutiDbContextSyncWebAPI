using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ProductionBarcodeTransfer
{
    /// <summary>
    /// ID
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 条码
    /// </summary>
    public string Hbarcode { get; set; } = null!;

    /// <summary>
    /// 物料ID
    /// </summary>
    public long HmaterialId { get; set; }

    /// <summary>
    /// 事物ID
    /// </summary>
    public int HtransferId { get; set; }

    /// <summary>
    /// 数量
    /// </summary>
    public decimal Hqty { get; set; }

    /// <summary>
    /// 状态
    /// </summary>
    public int Hstatus { get; set; }

    /// <summary>
    /// 计划ID
    /// </summary>
    public long HbillId { get; set; }

    /// <summary>
    /// 单号类型
    /// </summary>
    public int HbillType { get; set; }

    /// <summary>
    /// 任务单子表ID
    /// </summary>
    public long HtaskBillSubId { get; set; }

    /// <summary>
    /// 时间
    /// </summary>
    public DateTime HmakerDate { get; set; }

    /// <summary>
    /// 人员编码
    /// </summary>
    public string HmakerNumber { get; set; } = null!;

    /// <summary>
    /// 生产资源ID
    /// </summary>
    public long HresourceId { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Hremark { get; set; } = null!;

    public long HprocId { get; set; }

    public string Hrfid { get; set; } = null!;
}
