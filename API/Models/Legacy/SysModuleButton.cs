using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class SysModuleButton
{
    public long Id { get; set; }

    public long ModuleId { get; set; }

    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string DomId { get; set; } = null!;

    public string Script { get; set; } = null!;

    public string Icon { get; set; } = null!;

    public string Class { get; set; } = null!;

    public string ExtAttr { get; set; } = null!;

    public int SortNo { get; set; }

    public short Status { get; set; }

    public string ParentDomId { get; set; } = null!;
}
