using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ProductionHourProduction
{
    public int HinterId { get; set; }

    public long HworkCenterId { get; set; }

    public long HresourceId { get; set; }

    public long HpositionId { get; set; }

    public long HitemId { get; set; }

    public DateOnly Hdate { get; set; }

    public long HclassId { get; set; }

    public int Hhour { get; set; }

    public int Htarget { get; set; }

    public int Hqty { get; set; }

    public DateOnly HclassDate { get; set; }

    public int HbadQty { get; set; }
}
