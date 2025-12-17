using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ProductionCapacity
{
    /// <summary>
    /// Ö÷¼üID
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
    /// ²úÄÜ
    /// </summary>
    public decimal Capacity { get; set; }

    /// <summary>
    /// °à´Î¿ªÊ¼Ê±¼ä
    /// </summary>
    public DateTime StartDate { get; set; }

    /// <summary>
    /// °à´Î½áÊøÊ±¼ä
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// ¼Æ»®½áÊøÊ±¼ä
    /// </summary>
    public DateTime PlanEndDate { get; set; }

    /// <summary>
    /// Ê¹ÓÃ²úÄÜ
    /// </summary>
    public decimal UseCapacity { get; set; }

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

    public decimal SysCapacity { get; set; }

    /// <summary>
    /// Ê¹ÓÃ²úÄÜ
    /// </summary>
    public decimal UseCapacityOld { get; set; }

    /// <summary>
    /// ¼Æ»®½áÊøÊ±¼ä
    /// </summary>
    public DateTime PlanEndDateOld { get; set; }
}
