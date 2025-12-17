using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class RtRouting
{
    public long Id { get; set; }

    public long MaterialId { get; set; }

    public long WorkCenterId { get; set; }

    public decimal WorkQty { get; set; }

    public int No { get; set; }

    public string Remark { get; set; } = null!;

    public string WireType { get; set; } = null!;

    public decimal Diameter { get; set; }

    public string DeviceModel { get; set; } = null!;
}
