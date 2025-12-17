using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class SysApplication
{
    public long Id { get; set; }

    public string AppKey { get; set; } = null!;

    public string AppSecret { get; set; } = null!;

    public short Status { get; set; }

    public string Name { get; set; } = null!;

    public string ReturnUrl { get; set; } = null!;

    public string Remark { get; set; } = null!;

    public DateTime CreateTime { get; set; }
}
