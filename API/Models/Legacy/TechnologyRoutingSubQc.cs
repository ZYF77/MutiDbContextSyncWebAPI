using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class TechnologyRoutingSubQc
{
    public long Id { get; set; }

    /// <summary>
    /// 序号
    /// </summary>
    public int HsubNo { get; set; }

    /// <summary>
    /// 工序子表ID
    /// </summary>
    public long HroutingSubId { get; set; }

    public long Hacquisitionid { get; set; }

    /// <summary>
    /// 检测类型
    /// </summary>
    public int HtestType { get; set; }

    /// <summary>
    /// 大于等于
    /// </summary>
    public decimal Hmin { get; set; }

    /// <summary>
    /// 小于等于
    /// </summary>
    public decimal Hmax { get; set; }

    /// <summary>
    /// 检测描述
    /// </summary>
    public string Hcondition { get; set; } = null!;

    /// <summary>
    /// 备注
    /// </summary>
    public string Hremark { get; set; } = null!;

    public int Htype { get; set; }

    public decimal HstdValue { get; set; }

    public string PictureKey { get; set; } = null!;

    public string Unit { get; set; } = null!;
}
