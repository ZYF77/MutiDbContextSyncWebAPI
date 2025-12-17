using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class LayBoard
{
    public long Id { get; set; }

    public string HlayoutName { get; set; } = null!;

    public string HlayoutFbl { get; set; } = null!;

    public string HlayoutBackground { get; set; } = null!;

    public DateTime HcreateDate { get; set; }

    public DateTime HupdateTime { get; set; }

    public string Hcontent { get; set; } = null!;

    public int Hdeleted { get; set; }

    public string Hcategory { get; set; } = null!;
}
