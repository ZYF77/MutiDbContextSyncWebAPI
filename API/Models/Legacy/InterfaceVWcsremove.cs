using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class InterfaceVWcsremove
{
    public long Id { get; set; }

    public string LocationNo { get; set; } = null!;

    public string TrayCode { get; set; } = null!;
}
