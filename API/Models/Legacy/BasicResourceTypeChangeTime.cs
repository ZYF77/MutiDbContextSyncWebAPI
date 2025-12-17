using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicResourceTypeChangeTime
{
    public long Id { get; set; }

    public long ResourceTypeId { get; set; }

    public string ChangeName { get; set; } = null!;

    public decimal ChangeTime { get; set; }

    public string Remark { get; set; } = null!;

    public int Status { get; set; }

    public long CreateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public long LastUpdateUserId { get; set; }

    public DateTime LastUpdateDate { get; set; }
}
