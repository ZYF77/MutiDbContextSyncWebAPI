using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WmsErpPurchaseSub
{
    public long Id { get; set; }

    /// <summary>
    /// 采购入库/出库主表ID
    /// </summary>
    public long MainId { get; set; }

    /// <summary>
    /// 物料ID
    /// </summary>
    public long MaterialId { get; set; }

    /// <summary>
    /// 数量
    /// </summary>
    public decimal Quantity { get; set; }

    /// <summary>
    /// 单价
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// 税率
    /// </summary>
    public decimal TaxRate { get; set; }

    /// <summary>
    /// 金额
    /// </summary>
    public decimal Money { get; set; }

    /// <summary>
    /// ERPId
    /// </summary>
    public long Erpid { get; set; }

    /// <summary>
    /// ERPsubid
    /// </summary>
    public long Erpsubid { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; } = null!;

    /// <summary>
    /// 状态
    /// </summary>
    public int Status { get; set; }

    /// <summary>
    /// 创建人
    /// </summary>
    public long CreateUserId { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// 修改人
    /// </summary>
    public long LastUpdateUserId { get; set; }

    /// <summary>
    /// 修改时间
    /// </summary>
    public DateTime LastUpdateDate { get; set; }

    /// <summary>
    /// 源单主表ID
    /// </summary>
    public long SourceMainId { get; set; }

    /// <summary>
    /// 源单子表ID
    /// </summary>
    public long SourceSubId { get; set; }

    /// <summary>
    /// 源单类型
    /// </summary>
    public long SourceTypeId { get; set; }

    /// <summary>
    /// 退货箱数
    /// </summary>
    public decimal BoxsQuantity { get; set; }

    /// <summary>
    /// 接收数量
    /// </summary>
    public decimal ReceiveQuantity { get; set; }

    /// <summary>
    /// 接收箱数
    /// </summary>
    public decimal ReceiveBoxsQuantity { get; set; }

    /// <summary>
    /// 退货原因
    /// </summary>
    public string Reason { get; set; } = null!;

    /// <summary>
    /// 批号
    /// </summary>
    public string BatchNum { get; set; } = null!;

    /// <summary>
    /// 单包数量
    /// </summary>
    public decimal PackQuantity { get; set; }

    /// <summary>
    /// 入库仓库
    /// </summary>
    public long WareHouseId { get; set; }
}
