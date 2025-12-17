using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

/// <summary>
/// 物料关联对应客户
/// </summary>
public partial class BasicMaterialCustomer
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
    /// 客户ID
    /// </summary>
    public long CustomerId { get; set; }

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
    /// 条码规则
    /// </summary>
    public long BarcodeRuleId { get; set; }

    /// <summary>
    /// 最小包装
    /// </summary>
    public decimal MinPackage { get; set; }

    /// <summary>
    /// 打印模板
    /// </summary>
    public string Template { get; set; } = null!;

    /// <summary>
    /// 客户物料编码
    /// </summary>
    public string CustomerCode { get; set; } = null!;
}
