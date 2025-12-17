using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WmsQmstoWmsmain
{
    public long Id { get; set; }

    public string WmsbillCode { get; set; } = null!;

    public string QcbillCode { get; set; } = null!;

    public DateTime Qcdate { get; set; }

    public int Qcstatus { get; set; }

    public decimal Okquantity { get; set; }

    public decimal Ngquantity { get; set; }

    public int Type { get; set; }

    public string Remark { get; set; } = null!;

    public int Status { get; set; }

    public long CreateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public long LastUpdateUserId { get; set; }

    public DateTime LastUpdateDate { get; set; }

    public string PurchaseBillCode { get; set; } = null!;
}
