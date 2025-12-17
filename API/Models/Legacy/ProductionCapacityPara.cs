using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ProductionCapacityPara
{
    /// <summary>
    /// Ö÷¼üID
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// ³µ¼äId
    /// </summary>
    public long DeptId { get; set; }

    /// <summary>
    /// ¹¤ÐòID
    /// </summary>
    public long ProcessId { get; set; }

    /// <summary>
    /// ×Ü²úÄÜÊÇ·ñÔÊÐí³¬³ö
    /// </summary>
    public int CapacityFlag { get; set; }

    /// <summary>
    /// ×Ü²úÄÜ³¬³ö±ÈÀý
    /// </summary>
    public decimal CapacityRate { get; set; }

    /// <summary>
    /// ÌØÊâÏß¾¶²úÄÜÊÇ·ñÔÊÐí³¬³ö
    /// </summary>
    public int SpecialWireSizeFlag { get; set; }

    /// <summary>
    /// ÌØÊâÏß¾¶²úÄÜ³¬³ö±ÈÀý
    /// </summary>
    public decimal SpecialWireSizeRate { get; set; }

    /// <summary>
    /// ÌØÊâÏß³¤²úÄÜÊÇ·ñÔÊÐí³¬³ö
    /// </summary>
    public int SpecialWireLenFlag { get; set; }

    /// <summary>
    /// ÌØÊâÏß³¤²úÄÜ³¬³ö±ÈÀý
    /// </summary>
    public decimal SpecialWireLenRate { get; set; }

    /// <summary>
    /// Ë«Èû²úÄÜÊÇ·ñÔÊÐí³¬³ö
    /// </summary>
    public int SealDoubleFlag { get; set; }

    /// <summary>
    /// Ë«Èû²úÄÜ³¬³ö±ÈÀý
    /// </summary>
    public decimal SealDoubleRate { get; set; }

    /// <summary>
    /// Èû²úÄÜÊÇ·ñÔÊÐí³¬³ö
    /// </summary>
    public int SealFlag { get; set; }

    /// <summary>
    /// Èû²úÄÜ³¬³ö±ÈÀý
    /// </summary>
    public decimal SealRate { get; set; }

    /// <summary>
    /// ²úÄÜºÄÓÃÄ£Ê½
    /// </summary>
    public int Way { get; set; }

    /// <summary>
    /// ÁÙÊ±»úÌ¨
    /// </summary>
    public long ResourceId { get; set; }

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
