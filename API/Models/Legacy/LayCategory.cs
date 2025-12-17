using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class LayCategory
{
    public long Id { get; set; }

    public int HinterId { get; set; }

    public string Hname { get; set; } = null!;
}
