using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class TechnologyRoutingRemark
{
    public long Id { get; set; }

    public long RoutingInfoId { get; set; }

    public string Accessory1 { get; set; } = null!;

    public string Accessory1Code0 { get; set; } = null!;

    public string Accessory1Name0 { get; set; } = null!;

    public string Accessory1Code1 { get; set; } = null!;

    public string Accessory1Name1 { get; set; } = null!;

    public string Accessory1Code2 { get; set; } = null!;

    public string Accessory1Name2 { get; set; } = null!;

    public string Remark1 { get; set; } = null!;

    public string Accessory2 { get; set; } = null!;

    public string Accessory2Code0 { get; set; } = null!;

    public string Accessory2Name0 { get; set; } = null!;

    public string Accessory2Code1 { get; set; } = null!;

    public string Accessory2Name1 { get; set; } = null!;

    public string Accessory2Code2 { get; set; } = null!;

    public string Accessory2Name2 { get; set; } = null!;

    public string Remark2 { get; set; } = null!;

    public string Remark { get; set; } = null!;

    public int Status { get; set; }

    public long CreateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public long LastUpdateUserId { get; set; }

    public DateTime LastUpdateDate { get; set; }

    public virtual TechnologyRoutingInfo RoutingInfo { get; set; } = null!;
}
