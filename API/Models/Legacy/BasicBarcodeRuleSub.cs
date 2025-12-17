using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

/// <summary>
/// 条码规则子表
/// </summary>
public partial class BasicBarcodeRuleSub
{
    /// <summary>
    /// Id
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 条码规则主表ID
    /// </summary>
    public long MainId { get; set; }

    /// <summary>
    /// 顺序
    /// </summary>
    public int FieldName { get; set; }

    /// <summary>
    /// 字段类型
    /// </summary>
    public int FieldType { get; set; }

    /// <summary>
    /// 长度
    /// </summary>
    public int Length { get; set; }

    /// <summary>
    /// 日期时间格式化
    /// </summary>
    public string? Formate { get; set; }

    /// <summary>
    /// OData表
    /// </summary>
    public string? FromTable { get; set; }

    /// <summary>
    /// OData字段
    /// </summary>
    public string? FromField { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 单据状态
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
    /// 是否参与流水
    /// </summary>
    public int IfserialNumber { get; set; }
}
