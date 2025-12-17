using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class TempSynchronizePrdOutprdsh
{
    public DateTime? Assigneddate { get; set; }

    public string Outprdshid { get; set; } = null!;

    public string? Orderid { get; set; }

    public string? Productid { get; set; }

    public string? Outpfactoryid { get; set; }

    public string? Outproductid { get; set; }

    public double? Planquantity { get; set; }

    public int? Planrollnum { get; set; }

    public double? Prdprice { get; set; }

    public double? Prdmoney { get; set; }

    public DateTime? Deliverydate { get; set; }

    public double? Finishquantity { get; set; }

    public int? Finishrollnum { get; set; }

    public string? Finishflag { get; set; }

    public DateTime? Finishdate { get; set; }

    public string? Finishperson { get; set; }

    public string Outprdplanid { get; set; } = null!;

    public string Sheetsentflag { get; set; } = null!;

    public DateTime? Sheetsentdate { get; set; }

    public string? Remark { get; set; }
}
