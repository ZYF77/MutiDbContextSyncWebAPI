using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicMaterialCustomerMain
{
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
    /// 包装附件
    /// </summary>
    public string PackAppendix { get; set; } = null!;

    /// <summary>
    /// 供应商物料编码
    /// </summary>
    public string CustomerMaterialCode { get; set; } = null!;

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
    /// 最后更新人
    /// </summary>
    public long LastUpdateUserId { get; set; }

    /// <summary>
    /// 最后更新时间
    /// </summary>
    public DateTime LastUpdateDate { get; set; }

    /// <summary>
    /// 配送周期
    /// </summary>
    public int DeliveryCycle { get; set; }

    public long BillTypeId { get; set; }

    /// <summary>
    /// 湿敏等级
    /// </summary>
    public string Msd { get; set; } = null!;

    /// <summary>
    /// 生产原厂
    /// </summary>
    public string Mfg { get; set; } = null!;
}
