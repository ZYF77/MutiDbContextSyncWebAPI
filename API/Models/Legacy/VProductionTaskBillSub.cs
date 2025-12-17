using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class VProductionTaskBillSub
{
    public long Id { get; set; }

    public int HsubNo { get; set; }

    public string? Hnumber { get; set; }

    public string? Hname { get; set; }

    public long HtaskBillId { get; set; }

    public long HprocId { get; set; }

    public decimal? HgoodQty { get; set; }

    public decimal? HbadQty { get; set; }
}
