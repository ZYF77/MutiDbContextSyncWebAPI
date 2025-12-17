using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class TempSynchronizeSupplier
{
    public string Venderid { get; set; } = null!;

    public string? Vendername { get; set; }

    public string? Address { get; set; }

    public string? Linkman { get; set; }

    public string? Telephone { get; set; }

    public string? Fax { get; set; }

    public string? Postalcode { get; set; }

    public string? Email { get; set; }

    public string? Website { get; set; }

    public string? Artificalperson { get; set; }

    public DateTime? Begindate { get; set; }

    public string? Taxpayer { get; set; }

    public string? Evaluation { get; set; }

    public string? Buytraceperon { get; set; }

    public string? Dyetraceperon { get; set; }

    public string? Andtraceperon { get; set; }

    public string? Remark { get; set; }

    public string? Sourse { get; set; }
}
