using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class SysParam
{
    public long Id { get; set; }

    public string ParaText { get; set; } = null!;

    public string ParaName { get; set; } = null!;

    public string ParaValue { get; set; } = null!;

    public string RehExp { get; set; } = null!;

    public short ControlType { get; set; }

    public short DataSourceType { get; set; }

    public string DataSourceExp { get; set; } = null!;

    public string ExtAttr { get; set; } = null!;

    public string PataNote { get; set; } = null!;

    public short SortNo { get; set; }
}
