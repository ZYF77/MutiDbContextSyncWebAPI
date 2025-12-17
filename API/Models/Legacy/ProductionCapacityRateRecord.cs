using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ProductionCapacityRateRecord
{
    /// <summary>
    /// Ö÷¼üID
    /// </summary>
    public long Id { get; set; }

    public string Versions { get; set; } = null!;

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
    /// ÎïÁÏID
    /// </summary>
    public long MaterialId { get; set; }

    public long DemandId { get; set; }

    /// <summary>
    /// ¼Æ»®ÊýÁ¿
    /// </summary>
    public decimal Qty { get; set; }

    /// <summary>
    /// ¼Æ»®ÊýÁ¿
    /// </summary>
    public decimal StandardTime { get; set; }

    /// <summary>
    /// ¼Æ»®ÊýÁ¿
    /// </summary>
    public decimal Capacity { get; set; }

    /// <summary>
    /// ¼Æ»®ÊýÁ¿
    /// </summary>
    public int Type { get; set; }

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

    public long VersionId { get; set; }
}
