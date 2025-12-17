using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicEntity
{
    public long Id { get; set; }

    public string Code { get; set; } = null!;

    public string Description { get; set; } = null!;
}
