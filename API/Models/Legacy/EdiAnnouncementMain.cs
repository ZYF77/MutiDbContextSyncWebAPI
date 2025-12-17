using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

/// <summary>
/// 公告主表
/// </summary>
public partial class EdiAnnouncementMain
{
    /// <summary>
    /// ID
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 单据编码
    /// </summary>
    public string BillCode { get; set; } = null!;

    /// <summary>
    /// 单据类型ID
    /// </summary>
    public long BillTypeId { get; set; }

    /// <summary>
    /// 单据日期
    /// </summary>
    public DateOnly BillDate { get; set; }

    /// <summary>
    /// 公告标题
    /// </summary>
    public string Title { get; set; } = null!;

    /// <summary>
    /// 公告信息
    /// </summary>
    public string Notice { get; set; } = null!;

    /// <summary>
    /// 公告图片
    /// </summary>
    public string Picture { get; set; } = null!;

    /// <summary>
    /// 公告附件
    /// </summary>
    public string Appendix { get; set; } = null!;

    /// <summary>
    /// 状态
    /// </summary>
    public int Status { get; set; }

    /// <summary>
    /// 创建人ID
    /// </summary>
    public long CreateUserId { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreateDate { get; set; }

    /// <summary>
    /// 最后修改人ID
    /// </summary>
    public long LastUpdateUserId { get; set; }

    /// <summary>
    /// 最后修改时间
    /// </summary>
    public DateTime LastUpdateDate { get; set; }
}
