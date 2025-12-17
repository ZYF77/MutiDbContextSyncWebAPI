using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicDefect
{
    public long? Id { get; set; }

    public long? BilltypeId { get; set; }

    public string? Code { get; set; }

    public string? Name { get; set; }

    public string? Describe { get; set; }

    public string? Remark { get; set; }

    public int? Status { get; set; }

    public long? CreateUserId { get; set; }

    public DateTime? CreateDate { get; set; }

    public long? LastUpdateUserId { get; set; }

    public DateTime? LastUpdateDate { get; set; }
}
