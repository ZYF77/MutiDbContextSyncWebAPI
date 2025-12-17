using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class SysLog
{
    public long Id { get; set; }

    public int? ThreadId { get; set; }

    public DateTime? CreateTime { get; set; }

    public string? LogLevel { get; set; }

    public string? Logger { get; set; }

    public string? OperateName { get; set; }

    public string? Operation { get; set; }

    public string? Reault { get; set; }

    public long? UserId { get; set; }

    public string? UserName { get; set; }

    public string? UserIp { get; set; }
}
