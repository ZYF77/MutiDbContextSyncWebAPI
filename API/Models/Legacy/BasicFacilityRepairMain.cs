using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicFacilityRepairMain
{
    public int HinterId { get; set; }

    public string HbillNo { get; set; } = null!;

    public DateTime HbillDate { get; set; }

    public long HfacilityId { get; set; }

    public string Hmaker { get; set; } = null!;

    public DateTime HmakerDate { get; set; }

    public string? Hremark { get; set; }

    public string? Happoint { get; set; }

    public DateTime? HappointDate { get; set; }

    public string? HoperatorConfirm { get; set; }

    public DateTime? HoperatorConfirmDate { get; set; }

    public string? Hrepair { get; set; }

    public DateTime? HrepairDate { get; set; }

    public string? Hreason { get; set; }

    public int Hstatus { get; set; }

    public string? HqualityConfirm { get; set; }

    public DateTime? HqualityConfirmDate { get; set; }

    public long NewMesId { get; set; }
}
