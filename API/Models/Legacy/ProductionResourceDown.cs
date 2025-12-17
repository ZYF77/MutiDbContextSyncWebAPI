using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ProductionResourceDown
{
    public long Id { get; set; }

    public long Resourceid { get; set; }

    public long Shutdownreasonid { get; set; }

    public DateTime Starttime { get; set; }

    public DateTime Stoptime { get; set; }

    public int Status { get; set; }

    public int? Interfacestatus { get; set; }
}
