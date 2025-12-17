using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WmsBillBarCodeCreateRecord
{
    /// <summary>
    /// ID
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 物料ID
    /// </summary>
    public long MaterialId { get; set; }

    /// <summary>
    /// 供应商ID
    /// </summary>
    public long SupplierId { get; set; }

    /// <summary>
    /// 客户
    /// </summary>
    public long CustomerId { get; set; }

    /// <summary>
    /// 产线ID
    /// </summary>
    public long WorkCenterId { get; set; }

    /// <summary>
    /// 物料标签ID
    /// </summary>
    public long MaterialPrintTemplateId { get; set; }

    /// <summary>
    /// 数量
    /// </summary>
    public decimal Quantity { get; set; }

    /// <summary>
    /// 包装量
    /// </summary>
    public decimal MinPackage { get; set; }

    /// <summary>
    /// 停用标记(0启用,1停用)
    /// </summary>
    public int Status { get; set; }

    /// <summary>
    /// 创建人ID
    /// </summary>
    public long CreateUserId { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// 最后修改人ID
    /// </summary>
    public long LastUpdateUserId { get; set; }

    /// <summary>
    /// 最后修改时间
    /// </summary>
    public DateTime LastUpdateDate { get; set; }

    /// <summary>
    /// 单据类型
    /// </summary>
    public long BillTypeId { get; set; }

    /// <summary>
    /// 单据Id
    /// </summary>
    public long BillId { get; set; }

    /// <summary>
    /// 单据明细Id
    /// </summary>
    public long BillSubId { get; set; }

    /// <summary>
    /// 批次
    /// </summary>
    public string BatchNum { get; set; } = null!;

    public string BillDate { get; set; } = null!;
}
