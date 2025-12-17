using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicResourceHourQty
{
    public int Id { get; set; }

    public DateTime Date { get; set; }

    public int Hours { get; set; }

    public long MaterialId { get; set; }

    public int Type { get; set; }

    public int Qty { get; set; }

    public int PlanId { get; set; }

    public long ResourceId { get; set; }

    public long PositionId { get; set; }

    public decimal UnitQty { get; set; }

    public decimal CoefficientQty { get; set; }

    public string Czybm { get; set; } = null!;

    public decimal StandardHours { get; set; }

    public string Reason { get; set; } = null!;

    public long ClassSubId { get; set; }

    public DateTime ClassDate { get; set; }

    public int? Herpbomid { get; set; }
}
