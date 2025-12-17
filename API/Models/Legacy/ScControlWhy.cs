using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ScControlWhy
{
    public long HitemId { get; set; }

    public string? Hname { get; set; }

    public long? HparentId { get; set; }

    public virtual ScControlWhy? Hparent { get; set; }

    public virtual ICollection<ScControlWhy> InverseHparent { get; set; } = new List<ScControlWhy>();
}
