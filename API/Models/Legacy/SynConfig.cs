using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class SynConfig
{
    public int Id { get; set; }

    public string BusinessTypeCode { get; set; } = null!;

    public string BusinessDescription { get; set; } = null!;

    public int ExecuteFrequency { get; set; }

    public string TargetTable { get; set; } = null!;

    public string TargetStoredProcedure { get; set; } = null!;

    public DateTime? LastSyncTime { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreateTime { get; set; }

    public DateTime UpdateTime { get; set; }

    public string? Remarks { get; set; }

    public string? ExecuteSql { get; set; }

    public int? SynChannel { get; set; }
}
