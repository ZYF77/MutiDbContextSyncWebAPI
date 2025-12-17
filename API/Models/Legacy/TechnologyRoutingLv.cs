using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class TechnologyRoutingLv
{
    public long Id { get; set; }

    public long RoutingInfoId { get; set; }

    public int Station { get; set; }

    public string Rivet1 { get; set; } = null!;

    public int Bend1 { get; set; }

    public string FunctionPiece1 { get; set; } = null!;

    public string Resource1 { get; set; } = null!;

    public string ColorStd1 { get; set; } = null!;

    public string Rivet2 { get; set; } = null!;

    public int Bend2 { get; set; }

    public string FunctionPiece2 { get; set; } = null!;

    public string Resource2 { get; set; } = null!;

    public string ColorStd2 { get; set; } = null!;

    public string Remark { get; set; } = null!;

    public int Status { get; set; }

    public long CreateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public long LastUpdateUserId { get; set; }

    public DateTime LastUpdateDate { get; set; }

    public virtual TechnologyRoutingInfo RoutingInfo { get; set; } = null!;
}
