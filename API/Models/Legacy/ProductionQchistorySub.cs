using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ProductionQchistorySub
{
    public long Id { get; set; }

    public long? MainId { get; set; }

    public long? TaskBillSubQcid { get; set; }

    public string? Hvalue { get; set; }

    public int? Hcheck { get; set; }

    public DateTime? Hdate { get; set; }

    public long HacquisitionId { get; set; }

    public string? HbranchBarCode { get; set; }

    public string? HbranchStatus { get; set; }

    public string? Hremark { get; set; }
}
