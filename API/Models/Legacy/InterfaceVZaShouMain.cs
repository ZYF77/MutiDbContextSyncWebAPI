using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class InterfaceVZaShouMain
{
    public DateOnly BusinessDate { get; set; }

    public string MiscRcvDocType { get; set; } = null!;
}
