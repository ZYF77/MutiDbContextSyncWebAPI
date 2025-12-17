using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicWorkCenterHour
{
    public long HinterId { get; set; }

    public long HworkCenterId { get; set; }

    public int Hhour { get; set; }

    public int Hqty { get; set; }
}
