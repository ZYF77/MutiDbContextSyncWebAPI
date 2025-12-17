using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class TempSynchronizeMaterial
{
    public string Mtrid { get; set; } = null!;

    public string Mtrname { get; set; } = null!;

    public string? Mtrtypename { get; set; }

    public string? Mtrclassid { get; set; }

    public string? Colorid { get; set; }

    public double? Minstock { get; set; }

    public string? Mtrattribute { get; set; }

    public int? Aheaddays { get; set; }

    public string? Buyordye { get; set; }

    public string? Whiteorhued { get; set; }

    public string? Factoryid { get; set; }

    public string? Vendercolorid { get; set; }

    public string? Colorname { get; set; }

    public string? Twistdegree { get; set; }

    public DateTime? Inputdate { get; set; }

    public string? Useclass { get; set; }

    public string? Dyemode { get; set; }

    public string? Qiangdu { get; set; }

    public string? Fshu { get; set; }

    public string? Fente { get; set; }

    public string? Chengfenpeibi { get; set; }

    public string? Remark { get; set; }

    public string? Oldmtrname { get; set; }

    public string? Mtrsort { get; set; }

    public short? Mixcolornum { get; set; }

    public string? Fibrelength { get; set; }

    public string? Brightness { get; set; }

    public string? Spinart { get; set; }

    public string? Dnum { get; set; }

    public string? Colorsort { get; set; }

    public string? Spinmtrname { get; set; }

    public string? Oldmtrid { get; set; }
}
