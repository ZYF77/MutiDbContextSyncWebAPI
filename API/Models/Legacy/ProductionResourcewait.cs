using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ProductionResourcewait
{
    public long Id { get; set; }

    public long Workcenterid { get; set; }

    public long Resourcegroupid { get; set; }

    public DateTime Starttime { get; set; }

    public DateTime Stoptime { get; set; }

    public int Status { get; set; }
}
