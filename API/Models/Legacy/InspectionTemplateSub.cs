using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class InspectionTemplateSub
{
    public long Id { get; set; }

    public long MainId { get; set; }

    public long ItemId { get; set; }

    public string Project { get; set; } = null!;

    public string CheckMethod { get; set; } = null!;

    public string UpkeepMethod { get; set; } = null!;

    public string Frequency { get; set; } = null!;

    public int DataType { get; set; }

    public decimal MinValue { get; set; }

    public decimal MinStdValue { get; set; }

    public decimal StdValue { get; set; }

    public decimal MaxStdValue { get; set; }

    public decimal MaxValue { get; set; }

    public string Remark { get; set; } = null!;

    public int Status { get; set; }

    public long CreateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public long LastUpdateUserId { get; set; }

    public DateTime LastUpdateDate { get; set; }
}
