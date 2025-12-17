using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WmsBarcodesplitSub
{
    public long Id { get; set; }

    /// <summary>
    /// 主表id
    /// </summary>
    public long MainId { get; set; }

    /// <summary>
    /// 条码编码
    /// </summary>
    public string BarCode { get; set; } = null!;

    /// <summary>
    /// 源条码
    /// </summary>
    public string SourceBarCode { get; set; } = null!;

    /// <summary>
    /// 供应商
    /// </summary>
    public long SupplierId { get; set; }

    /// <summary>
    /// 客户
    /// </summary>
    public long CustomerId { get; set; }

    /// <summary>
    /// 产线
    /// </summary>
    public long WorkCenterId { get; set; }

    /// <summary>
    /// 优先号
    /// </summary>
    public int Level { get; set; }

    /// <summary>
    /// 打印模板
    /// </summary>
    public string Template { get; set; } = null!;

    /// <summary>
    /// 单据id
    /// </summary>
    public long BillId { get; set; }

    /// <summary>
    /// 单据明细id
    /// </summary>
    public long BillSubId { get; set; }

    /// <summary>
    /// 单据类型
    /// </summary>
    public long BillTypeId { get; set; }

    /// <summary>
    /// 物料id
    /// </summary>
    public long MaterialId { get; set; }

    /// <summary>
    /// 数量
    /// </summary>
    public decimal Quantity { get; set; }

    /// <summary>
    /// 包装数
    /// </summary>
    public decimal MinPackage { get; set; }

    /// <summary>
    /// 批次
    /// </summary>
    public string BatchNum { get; set; } = null!;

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
    /// 最后修改人
    /// </summary>
    public long LastUpdateUserId { get; set; }

    /// <summary>
    /// 最后修改时间
    /// </summary>
    public DateTime LastUpdateDate { get; set; }

    public long RecordId { get; set; }

    public string Pdatemplate { get; set; } = null!;
}
