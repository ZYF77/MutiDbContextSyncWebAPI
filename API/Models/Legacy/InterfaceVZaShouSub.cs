using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class InterfaceVZaShouSub
{
    public long Id { get; set; }

    public long Subid { get; set; }

    public decimal CostUomqty { get; set; }

    public string? ItemCode { get; set; }

    public string? ItemVersion { get; set; }

    public string? SupplierInfo { get; set; }

    public string? BenefitDept { get; set; }

    public string BenefitProject { get; set; } = null!;

    public string? WhMan { get; set; }

    public string? Wh { get; set; }
}
