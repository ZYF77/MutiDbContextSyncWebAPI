using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class TempSynchronizePrdWeavingplan
{
    public string Planid { get; set; } = null!;

    public DateTime? Plandate { get; set; }

    public string Orderid { get; set; } = null!;

    public string Productid { get; set; } = null!;

    public double? Quantity { get; set; }

    public int? Rollnumber { get; set; }

    public DateTime? Beginproducedate { get; set; }

    public DateTime? Endproducedate { get; set; }

    public double? Assignedwarplength1 { get; set; }

    public double? Assignedwarplength2 { get; set; }

    public double? Fulfilquantity { get; set; }

    public int? Fulfilrollnumber { get; set; }

    public string? Mtrcomputeflag { get; set; }

    public string? Planweaveplace { get; set; }

    public string? Planremark { get; set; }
}
