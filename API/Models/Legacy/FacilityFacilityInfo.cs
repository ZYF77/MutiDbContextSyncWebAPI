using System;
using System.Collections.Generic;

namespace API.Models.Legacy;

public partial class FacilityFacilityInfo
{
    public long Id { get; set; }

    /// <summary>
    /// 设备编号
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// 设备名称
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// 制造厂商
    /// </summary>
    public string Manufacturer { get; set; } = null!;

    /// <summary>
    /// 制造国
    /// </summary>
    public string CountryManufacturer { get; set; } = null!;

    /// <summary>
    /// 设备型号
    /// </summary>
    public string Model { get; set; } = null!;

    /// <summary>
    /// 折旧年限
    /// </summary>
    public string PeriodDepreciation { get; set; } = null!;

    /// <summary>
    /// 原值
    /// </summary>
    public decimal OriginalValue { get; set; }

    /// <summary>
    /// 出厂日期
    /// </summary>
    public DateTime DateProduction { get; set; }

    /// <summary>
    /// 出厂编号
    /// </summary>
    public string FactoryNumber { get; set; } = null!;

    /// <summary>
    /// 设备分类
    /// </summary>
    public long ClassId { get; set; }

    /// <summary>
    /// 使用状态
    /// </summary>
    public int UseStatus { get; set; }

    /// <summary>
    /// 数量
    /// </summary>
    public decimal Quantity { get; set; }

    /// <summary>
    /// 单位
    /// </summary>
    public long UnitId { get; set; }

    /// <summary>
    /// 重量
    /// </summary>
    public string Weight { get; set; } = null!;

    /// <summary>
    /// 尺寸
    /// </summary>
    public string Size { get; set; } = null!;

    /// <summary>
    /// 电压
    /// </summary>
    public string Voltage { get; set; } = null!;

    /// <summary>
    /// 说明
    /// </summary>
    public string Describe { get; set; } = null!;

    /// <summary>
    /// 设备图纸
    /// </summary>
    public string Drawings { get; set; } = null!;

    /// <summary>
    /// 加工范围
    /// </summary>
    public string MachineRange { get; set; } = null!;

    /// <summary>
    /// 大修日期
    /// </summary>
    public DateTime OverhaulDate { get; set; }

    /// <summary>
    /// 运行状态
    /// </summary>
    public int RunStatus { get; set; }

    /// <summary>
    /// 购买日期
    /// </summary>
    public DateTime BuyDate { get; set; }

    /// <summary>
    /// 购买性质
    /// </summary>
    public string PurchaseNature { get; set; } = null!;

    /// <summary>
    /// 使用日期
    /// </summary>
    public DateTime UseDate { get; set; }

    /// <summary>
    /// 设备增值价值
    /// </summary>
    public string ValueAdded { get; set; } = null!;

    /// <summary>
    /// 设备增值描述
    /// </summary>
    public string ValueAddedDescription { get; set; } = null!;

    /// <summary>
    /// 增值日期
    /// </summary>
    public DateTime ValueAddedDate { get; set; }

    /// <summary>
    /// 评估值
    /// </summary>
    public decimal EvaluationValue { get; set; }

    /// <summary>
    /// 台账更新日期
    /// </summary>
    public DateTime UpdateDate { get; set; }

    /// <summary>
    /// 设备最后维护时间
    /// </summary>
    public DateTime LastMaintenanceDate { get; set; }

    /// <summary>
    /// 资产编号
    /// </summary>
    public string AssetNumber { get; set; } = null!;

    /// <summary>
    /// 放置区域
    /// </summary>
    public string DropArea { get; set; } = null!;

    /// <summary>
    /// 评估值
    /// </summary>
    public string Project { get; set; } = null!;

    /// <summary>
    /// 设备描述
    /// </summary>
    public string DeviceDescription { get; set; } = null!;

    public string Remark { get; set; } = null!;

    /// <summary>
    /// 部门
    /// </summary>
    public long DeptId { get; set; }

    /// <summary>
    /// 日保养日期
    /// </summary>
    public DateOnly SunDate { get; set; }

    /// <summary>
    /// 日保养周期
    /// </summary>
    public int SunCycle { get; set; }

    /// <summary>
    /// 日保养模板
    /// </summary>
    public long SunTemplateId { get; set; }

    /// <summary>
    /// 周保养日期
    /// </summary>
    public DateOnly WeekDate { get; set; }

    /// <summary>
    /// 周保养周期
    /// </summary>
    public int WeekCycle { get; set; }

    /// <summary>
    /// 周保养模板
    /// </summary>
    public long WeekTemplateId { get; set; }

    /// <summary>
    /// 月保养日期
    /// </summary>
    public DateOnly MonthDate { get; set; }

    /// <summary>
    /// 月保养周期
    /// </summary>
    public int MonthCycle { get; set; }

    /// <summary>
    /// 月保养模板
    /// </summary>
    public long MonthTemplateId { get; set; }

    /// <summary>
    /// 季保养日期
    /// </summary>
    public DateOnly QuarterlyDate { get; set; }

    /// <summary>
    /// 季保养周期
    /// </summary>
    public int QuarterlyCycle { get; set; }

    /// <summary>
    /// 季保养模板
    /// </summary>
    public long QuarterlyTemplateId { get; set; }

    /// <summary>
    /// 半年保养日期
    /// </summary>
    public DateOnly HalfYearDate { get; set; }

    /// <summary>
    /// 半年保养周期
    /// </summary>
    public int HalfYearCycle { get; set; }

    /// <summary>
    /// 半年保养模板
    /// </summary>
    public long HalfYearTemplateId { get; set; }

    /// <summary>
    /// 年保养日期
    /// </summary>
    public DateOnly YearDate { get; set; }

    /// <summary>
    /// 年保养周期
    /// </summary>
    public int YearCycle { get; set; }

    /// <summary>
    /// 年保养模板
    /// </summary>
    public long YearTemplateId { get; set; }

    /// <summary>
    /// 设备类型
    /// </summary>
    public string Type { get; set; } = null!;

    /// <summary>
    /// 保养等级
    /// </summary>
    public string Grade { get; set; } = null!;

    /// <summary>
    /// 设定拉力值
    /// </summary>
    public decimal TensileValue { get; set; }

    /// <summary>
    /// 领用人
    /// </summary>
    public string Recipient { get; set; } = null!;

    /// <summary>
    /// 领用日期
    /// </summary>
    public DateOnly CollectionDate { get; set; }

    /// <summary>
    /// 验证日期
    /// </summary>
    public DateOnly VerificationDate { get; set; }

    /// <summary>
    /// 验证周期
    /// </summary>
    public int VerificationCycle { get; set; }

    /// <summary>
    /// 验证模板
    /// </summary>
    public long ValidateTemplateId { get; set; }

    /// <summary>
    /// 密封
    /// </summary>
    public string Seal { get; set; } = null!;

    public long ResourceId { get; set; }

    /// <summary>
    /// 检验模板
    /// </summary>
    public long InspectionTemplateId { get; set; }

    /// <summary>
    /// 使用状态
    /// </summary>
    public int Status { get; set; }

    public long CreateUserId { get; set; }

    public DateTime CreateDate { get; set; }

    public long LastUpdateUserId { get; set; }

    public DateTime LastUpdateDate { get; set; }
}
