using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ScControlinBillDetail
{
    public long HinterId { get; set; }

    public long HitemId { get; set; }

    public decimal Hqty { get; set; }

    public virtual ScControlInBillMain Hinter { get; set; } = null!;
}
