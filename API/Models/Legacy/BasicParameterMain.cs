using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicParameterMain
{
    public long? Id { get; set; }

    public long? MaterialId { get; set; }

    /// <summary>
    /// 是否启用（0：启用，1：禁用
    /// </summary>
    public int? Status { get; set; }

    public long? CreateUserId { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? Remark { get; set; }

    public long? HworkCenterId { get; set; }
}
