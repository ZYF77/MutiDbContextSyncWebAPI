using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ParameterQualityCrimp
{
    public long Id { get; set; }

    public long TerminalId { get; set; }

    public long SealId { get; set; }

    public long MoldId { get; set; }

    public string WireType { get; set; } = null!;

    public string Diameter { get; set; } = null!;

    public decimal CchminValue { get; set; }

    public decimal CchstdValue { get; set; }

    public decimal CchmaxValue { get; set; }

    public decimal IchminValue { get; set; }

    public decimal IchstdValue { get; set; }

    public decimal IchmaxValue { get; set; }

    public decimal CcwminValue { get; set; }

    public decimal CcwstdValue { get; set; }

    public decimal CcwmaxValue { get; set; }

    public decimal IcwminValue { get; set; }

    public decimal IcwstdValue { get; set; }

    public decimal IcwmaxValue { get; set; }

    public int Bend { get; set; }

    public int IsTemporary { get; set; }

    public int IsShieldedRing { get; set; }

    public DateOnly ActiveDate { get; set; }

    public DateOnly CloseDate { get; set; }

    public string Remark { get; set; } = null!;

    public int Status { get; set; }

    public long CreateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public long LastUpdateUserId { get; set; }

    public DateTime LastUpdateDate { get; set; }

    public decimal LeftTension { get; set; }
}
