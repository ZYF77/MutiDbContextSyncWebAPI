using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

/// <summary>
/// 仓库档案
/// </summary>
public partial class BasicWareHouse
{
    /// <summary>
    /// ID
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 仓库编码
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 仓库名称
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 仓库分类ID
    /// </summary>
    public long WareHouseTypeId { get; set; }

    /// <summary>
    /// 地址ID
    /// </summary>
    public long AddressId { get; set; }

    /// <summary>
    /// 是否非条码库存(0否,1是)
    /// </summary>
    public int BarcodeStockFlag { get; set; }

    /// <summary>
    /// 是否根据批次先进先出(0否,1是)
    /// </summary>
    public int FirstBatchFlag { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; } = null!;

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

    public int Iqcflag { get; set; }

    /// <summary>
    /// ERPid
    /// </summary>
    public long Erpid { get; set; }
}
