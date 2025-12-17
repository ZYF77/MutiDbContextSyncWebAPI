using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class WfFormTempButton
{
    public long Id { get; set; }

    public long TempId { get; set; }

    public string Name { get; set; } = null!;

    public string Code { get; set; } = null!;

    public string BtnClass { get; set; } = null!;

    public int BtnOrder { get; set; }

    public int BtnPosition { get; set; }

    public string BtnType { get; set; } = null!;

    public string HiddenFilter { get; set; } = null!;

    public string DisableFilter { get; set; } = null!;

    public string BtnSql { get; set; } = null!;
}
