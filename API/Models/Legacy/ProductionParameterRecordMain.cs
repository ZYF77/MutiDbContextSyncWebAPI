using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ProductionParameterRecordMain
{
    public long? Id { get; set; }

    public string? Billno { get; set; }

    public long? TaskBillid { get; set; }

    public long? TeamRecordMainId { get; set; }

    public long? MaterialId { get; set; }

    public DateTime? CreateDate { get; set; }

    public long? ClassId { get; set; }

    public DateOnly? ClassDate { get; set; }

    public long? WorkCenterId { get; set; }

    public string? Remark { get; set; }

    public long? CreateUserId { get; set; }

    /// <summary>
    /// 是否启用（0：启用，1：禁用
    /// </summary>
    public int? Status { get; set; }

    public long? HworkCenterId { get; set; }
}
