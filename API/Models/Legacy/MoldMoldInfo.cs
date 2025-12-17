using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class MoldMoldInfo
{
    public long Id { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Model { get; set; } = null!;

    public string Specs { get; set; } = null!;

    public string Supplier { get; set; } = null!;

    public int MaxUseDays { get; set; }

    public int MaxUseQuantity { get; set; }

    public int AlarmDays { get; set; }

    public int AlarmQuantity { get; set; }

    public long TemplateId { get; set; }

    public string WareArea { get; set; } = null!;

    public string Remark { get; set; } = null!;

    public int Status { get; set; }

    public long CreateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public long LastUpdateUserId { get; set; }

    public DateTime LastUpdateDate { get; set; }

    public long WareHouseId { get; set; }

    public long SupplierId { get; set; }

    public int RepairType { get; set; }

    public int Stopflag { get; set; }

    public int MonthCycle { get; set; }

    public int SeasonCycle { get; set; }

    public int YearCycle { get; set; }

    /// <summary>
    /// 机台ID
    /// </summary>
    public long ResourceId { get; set; }

    public long WareAreaId { get; set; }
}
