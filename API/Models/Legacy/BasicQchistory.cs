using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicQchistory
{
    public long Id { get; set; }

    public long PlanId { get; set; }

    /// <summary>
    /// 检验类型
    /// </summary>
    public int InspectionType { get; set; }

    public string InspectionUser { get; set; } = null!;

    public DateTime InspectionDate { get; set; }

    /// <summary>
    /// 左端工序
    /// </summary>
    public bool ProcessLeft { get; set; }

    /// <summary>
    /// 模具Id
    /// </summary>
    public long MouldLeft { get; set; }

    /// <summary>
    /// 压接高度(左)
    /// </summary>
    public decimal CrimpHeightLeft { get; set; }

    /// <summary>
    /// 压接宽度
    /// </summary>
    public decimal CrimpWidthLeft { get; set; }

    /// <summary>
    /// 包胶高度
    /// </summary>
    public decimal GlueHeightLeft { get; set; }

    /// <summary>
    /// 包胶宽度
    /// </summary>
    public decimal GlueWidthLeftLeft { get; set; }

    /// <summary>
    /// 剥头长度
    /// </summary>
    public decimal PeelHeadLengthLeft { get; set; }

    /// <summary>
    /// 左端拉力
    /// </summary>
    public decimal LeftTension1 { get; set; }

    /// <summary>
    /// 右端工序
    /// </summary>
    public bool ProcessRight { get; set; }

    /// <summary>
    /// 模具Id
    /// </summary>
    public long MouldRight { get; set; }

    /// <summary>
    /// 压接高度(右)
    /// </summary>
    public decimal CrimpHeightRight { get; set; }

    /// <summary>
    /// 压接宽度
    /// </summary>
    public decimal CrimpWidthRight { get; set; }

    /// <summary>
    /// 包胶高度
    /// </summary>
    public decimal GlueHeightRight { get; set; }

    /// <summary>
    /// 包胶宽度
    /// </summary>
    public decimal GlueWidthLeftRight { get; set; }

    /// <summary>
    /// 剥头长度
    /// </summary>
    public decimal PeelHeadLengthRight { get; set; }

    /// <summary>
    /// 左端拉力
    /// </summary>
    public decimal LeftTension2 { get; set; }

    /// <summary>
    /// 切割长度
    /// </summary>
    public decimal CuttingLength { get; set; }

    /// <summary>
    /// 电线外径
    /// </summary>
    public decimal WireDiameter { get; set; }

    /// <summary>
    /// 线芯股数
    /// </summary>
    public decimal WireCoreNumber { get; set; }
}
