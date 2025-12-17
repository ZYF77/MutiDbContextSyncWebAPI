using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicAcquisition
{
    public long Id { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Remark { get; set; } = null!;
}
