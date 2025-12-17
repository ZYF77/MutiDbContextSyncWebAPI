using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WmsMesintoPurchase
{
    public long Id { get; set; }

    /// <summary>
    /// 生产订单id
    /// </summary>
    public long ProductionOrderMainId { get; set; }

    /// <summary>
    /// 物料ID
    /// </summary>
    public long MaterialId { get; set; }

    /// <summary>
    /// MES批号
    /// </summary>
    public string MeslotNo { get; set; } = null!;

    /// <summary>
    /// 0
    /// </summary>
    public decimal Quantity { get; set; }

    /// <summary>
    /// 单据日期
    /// </summary>
    public DateTime BillDate { get; set; }

    /// <summary>
    /// 是否有条码（0否1是）
    /// </summary>
    public int BarCodeFlag { get; set; }

    /// <summary>
    /// 是否倒扣料（0否1是）
    /// </summary>
    public int DeductFlag { get; set; }

    /// <summary>
    /// 条码
    /// </summary>
    public string BarCode { get; set; } = null!;

    /// <summary>
    /// 器具条码
    /// </summary>
    public string UtensilBarCode { get; set; } = null!;

    /// <summary>
    /// 入库单号
    /// </summary>
    public string ProductionBillCode { get; set; } = null!;

    public string Remark { get; set; } = null!;

    public int Status { get; set; }

    public long CreateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public long LastUpdateUserId { get; set; }

    public DateTime LastUpdateDate { get; set; }

    public long WorkCenterId { get; set; }

    public long ProductionOrderSubId { get; set; }

    public long WareHouseId { get; set; }

    public string Stage { get; set; } = null!;

    public DateTime StartDate { get; set; }

    public DateTime CompleteDate { get; set; }
}
