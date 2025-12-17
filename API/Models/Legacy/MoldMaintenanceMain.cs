using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class MoldMaintenanceMain
{
    public long Id { get; set; }

    public string BillCode { get; set; } = null!;

    public long BillTypeId { get; set; }

    public DateOnly BillDate { get; set; }

    /// <summary>
    /// 类型
    /// </summary>
    public int Type { get; set; }

    /// <summary>
    /// 模具名称
    /// </summary>
    public string Name { get; set; } = null!;

    public string Remark { get; set; } = null!;

    public int Status { get; set; }

    public long CreateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public long LastUpdateUserId { get; set; }

    public DateTime LastUpdateDate { get; set; }
}
