using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class SysDept
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public string CustomCode { get; set; } = null!;

    public string Description { get; set; } = null!;

    public long ManagerId { get; set; }

    public long ParentId { get; set; }

    public int OrderId { get; set; }

    public string DeptType { get; set; } = null!;

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; } = null!;

    public int Status { get; set; }

    public long CreateUserId { get; set; }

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
    /// 部门审批终止点
    /// </summary>
    public int ApprovalFlag { get; set; }

    /// <summary>
    /// erpid
    /// </summary>
    public long Erpid { get; set; }
}
