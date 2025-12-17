using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ProductionStandardTime
{
    /// <summary>
    /// ID
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// ×ÊÔ´Id
    /// </summary>
    public long ResourceId { get; set; }

    /// <summary>
    /// ÎïÁÏID
    /// </summary>
    public long MaterialId { get; set; }

    /// <summary>
    /// ±ê×¼¹¤Ê±
    /// </summary>
    public decimal StandardTime { get; set; }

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
