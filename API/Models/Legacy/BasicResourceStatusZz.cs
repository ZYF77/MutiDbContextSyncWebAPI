using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicResourceStatusZz
{
    public int HinterId { get; set; }

    public long HresourceId { get; set; }

    public int Hstatus { get; set; }

    public int? HclassMainId { get; set; }

    public int? HclassSubId { get; set; }

    public DateOnly? Hdate { get; set; }
}
