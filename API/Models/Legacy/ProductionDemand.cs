using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ProductionDemand
{
    /// <summary>
    /// ID
    /// </summary>
    public long Id { get; set; }

    public string BillCode { get; set; } = null!;

    /// <summary>
    /// ³µ¼ä
    /// </summary>
    public long DeptId { get; set; }

    /// <summary>
    /// ¹¤Ðò
    /// </summary>
    public long ProcessId { get; set; }

    /// <summary>
    /// ÈÕÆÚ
    /// </summary>
    public DateTime Date { get; set; }

    /// <summary>
    /// Åú´Î
    /// </summary>
    public string ProductBatch { get; set; } = null!;

    /// <summary>
    /// ÎïÁÏID
    /// </summary>
    public long MaterialId { get; set; }

    /// <summary>
    /// ¼Æ»®ÊýÁ¿
    /// </summary>
    public decimal Qty { get; set; }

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

    public decimal ApsQty { get; set; }

    public long VersionId { get; set; }
}
