using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ProductionChangeRecord
{
    /// <summary>
    /// Ö÷¼üId
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// °à´ÎÈÕÆÚ
    /// </summary>
    public DateTime Date { get; set; }

    /// <summary>
    /// ¹¤ÐòID
    /// </summary>
    public long ProcessId { get; set; }

    /// <summary>
    /// ³µ¼äId
    /// </summary>
    public long DeptId { get; set; }

    /// <summary>
    /// ×ÊÔ´Id
    /// </summary>
    public long ResourceId { get; set; }

    /// <summary>
    /// °à´ÎID
    /// </summary>
    public long ClassId { get; set; }

    /// <summary>
    /// 类型
    /// </summary>
    public int Type { get; set; }

    /// <summary>
    /// ³µ¼äId
    /// </summary>
    public long FrontMaterialId { get; set; }

    public long RearMaterialId { get; set; }

    /// <summary>
    /// ³µ¼äId
    /// </summary>
    public long Planid { get; set; }

    /// <summary>
    /// 换型时间
    /// </summary>
    public DateTime ChangeDate { get; set; }

    /// <summary>
    /// 换型时间
    /// </summary>
    public decimal ChangeTime { get; set; }

    /// <summary>
    /// ÆôÓÃ±êÊ¶
    /// </summary>
    public int Status { get; set; }

    /// <summary>
    /// ±¸×¢
    /// </summary>
    public string Remark { get; set; } = null!;

    /// <summary>
    /// ´´½¨ÈË
    /// </summary>
    public long CreateUserId { get; set; }

    /// <summary>
    /// ´´½¨Ê±¼ä
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// ×îºóÐÞ¸ÄÈË
    /// </summary>
    public long LastUpdateUserId { get; set; }

    /// <summary>
    /// ×îºóÐÞ¸ÄÊ±¼ä
    /// </summary>
    public DateTime LastUpdateDate { get; set; }
}
