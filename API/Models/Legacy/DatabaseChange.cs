using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class DatabaseChange
{
    public long Id { get; set; }

    /// <summary>
    /// 表名
    /// </summary>
    public string TableName { get; set; } = null!;

    /// <summary>
    /// 字段名
    /// </summary>
    public string ColumnName { get; set; } = null!;

    /// <summary>
    /// 说明
    /// </summary>
    public string Instructions { get; set; } = null!;

    /// <summary>
    /// SQL语句
    /// </summary>
    public string Sqlstatements { get; set; } = null!;

    public int Status { get; set; }

    public long CreateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public long LastUpdateUserId { get; set; }

    public DateTime LastUpdateDate { get; set; }
}
