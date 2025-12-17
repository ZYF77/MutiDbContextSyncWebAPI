using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ProductionCapacityDetailed
{
    /// <summary>
    /// Ö÷¼üID
    /// </summary>
    public long Id { get; set; }

    public long CapacityId { get; set; }

    /// <summary>
    /// ÀàÐÍ 1¼Æ»®2»»ÐÍ
    /// </summary>
    public int Type { get; set; }

    public long PlanId { get; set; }

    /// <summary>
    /// ×ÊÔ´Id
    /// </summary>
    public long ResourceId { get; set; }

    /// <summary>
    /// ÎïÁÏID
    /// </summary>
    public long MaterialId { get; set; }

    /// <summary>
    /// ¼Æ»®ÊýÁ¿
    /// </summary>
    public decimal Qty { get; set; }

    /// <summary>
    /// ¼Æ»®¿ªÊ¼Ê±¼ä
    /// </summary>
    public DateTime PlanStartDate { get; set; }

    /// <summary>
    /// ¼Æ»®½áÊøÊ±¼ä
    /// </summary>
    public DateTime PlanEndDate { get; set; }

    /// <summary>
    /// Êµ¼Ê¿ªÊ¼Ê±¼ä
    /// </summary>
    public DateTime ActualStartDate { get; set; }

    /// <summary>
    /// Êµ¼Ê½áÊøÊ±¼ä
    /// </summary>
    public DateTime ActualEndDate { get; set; }

    public decimal Capacity { get; set; }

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
