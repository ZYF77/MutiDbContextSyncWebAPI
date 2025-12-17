using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class SysTableMain
{
    public long Id { get; set; }

    public string? Code { get; set; }

    public string? Name { get; set; }

    public string? Remark { get; set; }

    public int Status { get; set; }

    public long CreateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public long LastUpdateUserId { get; set; }

    public DateTime LastUpdateDate { get; set; }

    public string? JsonData { get; set; }
}
