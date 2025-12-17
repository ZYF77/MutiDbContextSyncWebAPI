using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicVProcessMaterialArea
{
    public string? GroupCode { get; set; }

    public string GroupName { get; set; } = null!;

    public string? StationNumber { get; set; }

    public string ProcessCode { get; set; } = null!;

    public long? HareaId { get; set; }

    public long HmaterialId { get; set; }

    public string WorkCenterCode { get; set; } = null!;

    public long HworkCenterId { get; set; }

    public string? AreaCode { get; set; }

    public string? AreaName { get; set; }

    public long? Whid { get; set; }
}
