using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class SysEntity
{
    public long Id { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public int Status { get; set; }

    public string Remark { get; set; } = null!;

    public int LocalFlag { get; set; }

    public string HsupplierCodeKzzdb { get; set; } = null!;

    public string HcustCodeKzzdb { get; set; } = null!;
}
