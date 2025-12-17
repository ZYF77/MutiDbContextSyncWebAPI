using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class SysPeriod
{
    public long Id { get; set; }

    public int Hmonth { get; set; }

    public DateOnly HstartDate { get; set; }

    public DateOnly HendDate { get; set; }
}
