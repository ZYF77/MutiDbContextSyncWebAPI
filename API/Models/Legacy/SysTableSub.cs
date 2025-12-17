using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class SysTableSub
{
    public long Id { get; set; }

    public long MainId { get; set; }

    public string FieldName { get; set; } = null!;

    public string FieldType { get; set; } = null!;

    public int? IsIncrement { get; set; }

    public int Length { get; set; }

    public string? FromTable { get; set; }

    public string? FromField { get; set; }

    public string? Remark { get; set; }

    public string? DefaultValue { get; set; }

    public int Status { get; set; }

    public long CreateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public long LastUpdateUserId { get; set; }

    public DateTime LastUpdateDate { get; set; }

    /// <summary>
    /// 导出顺序
    /// </summary>
    public int No { get; set; }

    /// <summary>
    /// 是否导出
    /// </summary>
    public int ExeclColFlag { get; set; }

    public string Explain { get; set; } = null!;
}
