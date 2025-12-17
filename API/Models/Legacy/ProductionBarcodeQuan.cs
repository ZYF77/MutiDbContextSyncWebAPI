using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class ProductionBarcodeQuan
{
    /// <summary>
    /// ID
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 条码
    /// </summary>
    public string Hbarcode { get; set; } = null!;

    /// <summary>
    /// 物料ID
    /// </summary>
    public long HmaterialId { get; set; }

    /// <summary>
    /// 区域ID
    /// </summary>
    public long HbillId { get; set; }

    /// <summary>
    /// 库位ID
    /// </summary>
    public long? HtaskBillSubId { get; set; }

    public long HprocId { get; set; }
}
