using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class BasicEmployee
{
    /// <summary>
    /// 主键
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 人员编码
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 人员名称
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 入职日期
    /// </summary>
    public DateOnly EnterDate { get; set; }

    /// <summary>
    /// 技能
    /// </summary>
    public string Skills { get; set; } = null!;

    /// <summary>
    /// 头像路径
    /// </summary>
    public string PhotoPath { get; set; } = null!;

    /// <summary>
    /// 工作中心ID
    /// </summary>
    public long WorkCenterId { get; set; }

    /// <summary>
    /// 性别
    /// </summary>
    public int Sex { get; set; }

    /// <summary>
    /// 部门
    /// </summary>
    public long DeptId { get; set; }

    public DateTime LeaveDate { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; } = null!;

    /// <summary>
    /// 停用标记(0启用,1停用)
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

    /// <summary>
    /// erpid
    /// </summary>
    public long ErpId { get; set; }
}
