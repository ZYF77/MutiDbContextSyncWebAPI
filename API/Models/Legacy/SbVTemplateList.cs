using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class SbVTemplateList
{
    public long HresourceId { get; set; }

    public long HfacilityId { get; set; }

    public long? HtheTemplateMainId { get; set; }

    public long? HtheTemplateSubId { get; set; }

    public long? HinspectionItemId { get; set; }

    public string? Hcontent { get; set; }

    public string? Hmethods { get; set; }

    public string? Hstandard { get; set; }

    public string? DataType { get; set; }

    public int Hbtype { get; set; }

    public string Hsql { get; set; } = null!;

    public string Hqty { get; set; } = null!;
}
