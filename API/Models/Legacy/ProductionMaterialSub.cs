using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ProductionMaterialSub
{
    public long Id { get; set; }

    public long MainId { get; set; }

    public long AcquisitionId { get; set; }

    public string Hvalue { get; set; } = null!;

    public string Remark { get; set; } = null!;
}
