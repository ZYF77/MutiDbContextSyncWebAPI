using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

/// <summary>
/// 客户档案
/// </summary>
public partial class BasicCustomer
{
    /// <summary>
    /// ID
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 客户编码
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 客户名称
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 客户简称
    /// </summary>
    public string ShortName { get; set; } = null!;

    /// <summary>
    /// 地址
    /// </summary>
    public string Address { get; set; } = null!;

    /// <summary>
    /// 联系人
    /// </summary>
    public string Contacts { get; set; } = null!;

    /// <summary>
    /// 手机号码
    /// </summary>
    public string Phone { get; set; } = null!;

    /// <summary>
    /// 传真
    /// </summary>
    public string Fax { get; set; } = null!;

    /// <summary>
    /// 邮箱
    /// </summary>
    public string Email { get; set; } = null!;

    /// <summary>
    /// 税收代码
    /// </summary>
    public string TaxCode { get; set; } = null!;

    /// <summary>
    /// 发票地址
    /// </summary>
    public string InvoiceAddress { get; set; } = null!;

    /// <summary>
    /// 银行
    /// </summary>
    public string Bank { get; set; } = null!;

    /// <summary>
    /// 银行账户
    /// </summary>
    public string BankAccount { get; set; } = null!;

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
    /// ERPID
    /// </summary>
    public long Erpid { get; set; }
}
