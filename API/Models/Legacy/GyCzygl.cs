using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class GyCzygl
{
    public string Czybm { get; set; } = null!;

    public string Czymc { get; set; } = null!;

    public string? Czmm { get; set; }

    public DateTime? Xgrq { get; set; }

    public string? AuthorityId { get; set; }

    public string? Explain { get; set; }

    public bool? ManagerFlag { get; set; }

    public string? Htype { get; set; }

    public int? HshiftId { get; set; }

    public int? HclassId { get; set; }

    public bool? Hstopflag { get; set; }

    public int? HpersonId { get; set; }

    public DateOnly? HarrivalDate { get; set; }

    public string? Groups { get; set; }
}
