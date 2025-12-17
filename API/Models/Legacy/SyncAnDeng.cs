using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class SyncAnDeng
{
    public long Id { get; set; }

    public long BillTypeId { get; set; }

    public long BillId { get; set; }

    public long UserId { get; set; }

    public string Value { get; set; } = null!;

    public int Status { get; set; }

    public long CreateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public long LastUpdateUserId { get; set; }

    public DateTime LastUpdateDate { get; set; }
}
