using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicResourceParaSub
{
    public long Id { get; set; }

    public long? MainId { get; set; }

    /// <summary>
    /// 物料类型
    /// </summary>
    public long MaterialType { get; set; }

    /// <summary>
    /// 字段
    /// </summary>
    public string Field { get; set; } = null!;

    /// <summary>
    /// 运算符
    /// </summary>
    public string Operator { get; set; } = null!;

    /// <summary>
    /// 值
    /// </summary>
    public string Value { get; set; } = null!;

    /// <summary>
    /// 启用标识
    /// </summary>
    public int Status { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; } = null!;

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

    public int Identifying { get; set; }
}
