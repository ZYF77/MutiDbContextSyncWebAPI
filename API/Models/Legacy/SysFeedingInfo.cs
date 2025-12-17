using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class SysFeedingInfo
{
    public long Id { get; set; }

    public long PlanEntryId { get; set; }

    public long MaterialId { get; set; }

    public long ResourceId { get; set; }

    public long ShiftId { get; set; }

    public string ShiftName { get; set; } = null!;

    public string BatchNum { get; set; } = null!;

    public int Quantity { get; set; }

    public long CreateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public long LastUpdateUserId { get; set; }

    public DateTime LastUpdateDate { get; set; }
}
