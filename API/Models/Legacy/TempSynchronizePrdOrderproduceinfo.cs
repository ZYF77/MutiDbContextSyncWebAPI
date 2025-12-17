using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class TempSynchronizePrdOrderproduceinfo
{
    public string Orderid { get; set; } = null!;

    public string Productid { get; set; } = null!;

    public double? Noticedquantity { get; set; }

    public int? Noticedrollnum { get; set; }

    public DateTime? Deliverydate { get; set; }

    public double? Needplanquantity { get; set; }

    public DateTime? Earlyweavedate { get; set; }

    public DateTime? Lateweavedate { get; set; }

    public string? Producetype { get; set; }

    public double? Planedquantity { get; set; }

    public int? Planedrollnum { get; set; }

    public string? Mtrcomputeflag { get; set; }

    public string? Scdremark { get; set; }

    public string? Scdweaveplace { get; set; }

    public string? Scdclass { get; set; }

    public DateTime? Mtrcomputedate { get; set; }
}
