using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ScParaSetting
{
    public long HinterId { get; set; }

    public string Hxmh { get; set; } = null!;

    public bool Hstopflag { get; set; }

    public DateTime HcreateDate { get; set; }

    public string HcreateUser { get; set; } = null!;

    public DateTime HupdateDate { get; set; }

    public string HupdateUser { get; set; } = null!;
}
