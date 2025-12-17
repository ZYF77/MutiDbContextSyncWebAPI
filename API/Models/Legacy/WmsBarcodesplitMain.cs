using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WmsBarcodesplitMain
{
    public long Id { get; set; }

    /// <summary>
    /// 单据编码
    /// </summary>
    public string BillCode { get; set; } = null!;

    /// <summary>
    /// 单据类型
    /// </summary>
    public long BillTypeId { get; set; }

    /// <summary>
    /// 源条码
    /// </summary>
    public string SourceBarCode { get; set; } = null!;

    /// <summary>
    /// 拆分类型
    /// </summary>
    public long Type { get; set; }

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

    /// <summary>
    /// 部门
    /// </summary>
    public long DeptId { get; set; }

    public decimal Quantity { get; set; }

    /// <summary>
    /// 单据日期
    /// </summary>
    public DateOnly BillDate { get; set; }

    /// <summary>
    /// 物料ID
    /// </summary>
    public long MaterialId { get; set; }

    /// <summary>
    /// 库位ID
    /// </summary>
    public long WareHouseId { get; set; }

    public decimal MinPackage { get; set; }

    public string Unpack { get; set; } = null!;

    public string Recovery { get; set; } = null!;

    public long AreaId { get; set; }

    public long OutAreaId { get; set; }

    /// <summary>
    /// 库位ID
    /// </summary>
    public long OutWareHouseId { get; set; }

    /// <summary>
    /// 拆分包数
    /// </summary>
    public decimal LackQty { get; set; }
}
