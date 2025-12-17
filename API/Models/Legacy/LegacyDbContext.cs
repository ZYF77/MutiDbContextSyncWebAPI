using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace API.Models.Legacy;

public partial class LegacyDbContext : DbContext
{
    public LegacyDbContext()
    {
    }

    public LegacyDbContext(DbContextOptions<LegacyDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ArPendingApproval> ArPendingApprovals { get; set; }

    public virtual DbSet<AsrsTaskMain> AsrsTaskMains { get; set; }

    public virtual DbSet<AsrsTaskSub> AsrsTaskSubs { get; set; }

    public virtual DbSet<BasicAcquisition> BasicAcquisitions { get; set; }

    public virtual DbSet<BasicAddress> BasicAddresses { get; set; }

    public virtual DbSet<BasicAttachment> BasicAttachments { get; set; }

    public virtual DbSet<BasicAttachmentRelation> BasicAttachmentRelations { get; set; }

    public virtual DbSet<BasicBarcodeInformation> BasicBarcodeInformations { get; set; }

    public virtual DbSet<BasicBarcodeRuleMain> BasicBarcodeRuleMains { get; set; }

    public virtual DbSet<BasicBarcodeRuleOdatum> BasicBarcodeRuleOdata { get; set; }

    public virtual DbSet<BasicBarcodeRuleSub> BasicBarcodeRuleSubs { get; set; }

    public virtual DbSet<BasicBillType> BasicBillTypes { get; set; }

    public virtual DbSet<BasicBillTypeClassify> BasicBillTypeClassifies { get; set; }

    public virtual DbSet<BasicBillTypeExportCol> BasicBillTypeExportCols { get; set; }

    public virtual DbSet<BasicBillTypeFlowTemp> BasicBillTypeFlowTemps { get; set; }

    public virtual DbSet<BasicBillTypeImportCol> BasicBillTypeImportCols { get; set; }

    public virtual DbSet<BasicBillTypePrintTemplate> BasicBillTypePrintTemplates { get; set; }

    public virtual DbSet<BasicBillTypeWareHouse> BasicBillTypeWareHouses { get; set; }

    public virtual DbSet<BasicCalendar> BasicCalendars { get; set; }

    public virtual DbSet<BasicChallengeMain> BasicChallengeMains { get; set; }

    public virtual DbSet<BasicChallengeSub> BasicChallengeSubs { get; set; }

    public virtual DbSet<BasicChangeBarcode> BasicChangeBarcodes { get; set; }

    public virtual DbSet<BasicClass> BasicClasses { get; set; }

    public virtual DbSet<BasicClassMain> BasicClassMains { get; set; }

    public virtual DbSet<BasicClassRest> BasicClassRests { get; set; }

    public virtual DbSet<BasicClassSub> BasicClassSubs { get; set; }

    public virtual DbSet<BasicCustomer> BasicCustomers { get; set; }

    public virtual DbSet<BasicCustomerCode> BasicCustomerCodes { get; set; }

    public virtual DbSet<BasicCuttingCurrency> BasicCuttingCurrencies { get; set; }

    public virtual DbSet<BasicCuttingParaLen> BasicCuttingParaLens { get; set; }

    public virtual DbSet<BasicDayReport> BasicDayReports { get; set; }

    public virtual DbSet<BasicDayReportZz> BasicDayReportZzs { get; set; }

    public virtual DbSet<BasicDefect> BasicDefects { get; set; }

    public virtual DbSet<BasicDepartment> BasicDepartments { get; set; }

    public virtual DbSet<BasicDeptPara> BasicDeptParas { get; set; }

    public virtual DbSet<BasicDriverPriority> BasicDriverPriorities { get; set; }

    public virtual DbSet<BasicEmployee> BasicEmployees { get; set; }

    public virtual DbSet<BasicEntity> BasicEntities { get; set; }

    public virtual DbSet<BasicEquipment> BasicEquipments { get; set; }

    public virtual DbSet<BasicFacilityRepairMain> BasicFacilityRepairMains { get; set; }

    public virtual DbSet<BasicFuseMain> BasicFuseMains { get; set; }

    public virtual DbSet<BasicFuseSub> BasicFuseSubs { get; set; }

    public virtual DbSet<BasicInspectionItem> BasicInspectionItems { get; set; }

    public virtual DbSet<BasicInspectionMain> BasicInspectionMains { get; set; }

    public virtual DbSet<BasicInspectionResult> BasicInspectionResults { get; set; }

    public virtual DbSet<BasicInspectionSub> BasicInspectionSubs { get; set; }

    public virtual DbSet<BasicInvSort> BasicInvSorts { get; set; }

    public virtual DbSet<BasicLineStockSetting> BasicLineStockSettings { get; set; }

    public virtual DbSet<BasicLowStockSetting> BasicLowStockSettings { get; set; }

    public virtual DbSet<BasicMaterial> BasicMaterials { get; set; }

    public virtual DbSet<BasicMaterialAttached> BasicMaterialAttacheds { get; set; }

    public virtual DbSet<BasicMaterialBillTypeClassify> BasicMaterialBillTypeClassifies { get; set; }

    public virtual DbSet<BasicMaterialCustomer> BasicMaterialCustomers { get; set; }

    public virtual DbSet<BasicMaterialCustomerMain> BasicMaterialCustomerMains { get; set; }

    public virtual DbSet<BasicMaterialCustomerSub> BasicMaterialCustomerSubs { get; set; }

    public virtual DbSet<BasicMaterialPrintTemplate> BasicMaterialPrintTemplates { get; set; }

    public virtual DbSet<BasicMaterialProject> BasicMaterialProjects { get; set; }

    public virtual DbSet<BasicMaterialQctemplate> BasicMaterialQctemplates { get; set; }

    public virtual DbSet<BasicMaterialSupplier> BasicMaterialSuppliers { get; set; }

    public virtual DbSet<BasicMaterialSupplierMain> BasicMaterialSupplierMains { get; set; }

    public virtual DbSet<BasicMaterialSupplierOut> BasicMaterialSupplierOuts { get; set; }

    public virtual DbSet<BasicMaterialSupplierSub> BasicMaterialSupplierSubs { get; set; }

    public virtual DbSet<BasicMaterialType> BasicMaterialTypes { get; set; }

    public virtual DbSet<BasicMaterialUser> BasicMaterialUsers { get; set; }

    public virtual DbSet<BasicMaterialWare> BasicMaterialWares { get; set; }

    public virtual DbSet<BasicMaterialWareHouseInventory> BasicMaterialWareHouseInventories { get; set; }

    public virtual DbSet<BasicMaxnum> BasicMaxnums { get; set; }

    public virtual DbSet<BasicMoldUse> BasicMoldUses { get; set; }

    public virtual DbSet<BasicNewEmployee> BasicNewEmployees { get; set; }

    public virtual DbSet<BasicOtherTpye> BasicOtherTpyes { get; set; }

    public virtual DbSet<BasicParameterMain> BasicParameterMains { get; set; }

    public virtual DbSet<BasicParameterSub> BasicParameterSubs { get; set; }

    public virtual DbSet<BasicPlanWorkingHoursLineLength> BasicPlanWorkingHoursLineLengths { get; set; }

    public virtual DbSet<BasicPlanWorkingHoursNumber> BasicPlanWorkingHoursNumbers { get; set; }

    public virtual DbSet<BasicPlanWorkingHoursWireDiameter> BasicPlanWorkingHoursWireDiameters { get; set; }

    public virtual DbSet<BasicPlc> BasicPlcs { get; set; }

    public virtual DbSet<BasicPlcsub> BasicPlcsubs { get; set; }

    public virtual DbSet<BasicPosition> BasicPositions { get; set; }

    public virtual DbSet<BasicPositioning> BasicPositionings { get; set; }

    public virtual DbSet<BasicProcess> BasicProcesses { get; set; }

    public virtual DbSet<BasicProcessAction> BasicProcessActions { get; set; }

    public virtual DbSet<BasicProductIdTrolley> BasicProductIdTrolleys { get; set; }

    public virtual DbSet<BasicProductionRhythm> BasicProductionRhythms { get; set; }

    public virtual DbSet<BasicProductionTemplateMain> BasicProductionTemplateMains { get; set; }

    public virtual DbSet<BasicProductionTemplateSub> BasicProductionTemplateSubs { get; set; }

    public virtual DbSet<BasicProject> BasicProjects { get; set; }

    public virtual DbSet<BasicProportion> BasicProportions { get; set; }

    public virtual DbSet<BasicPublic> BasicPublics { get; set; }

    public virtual DbSet<BasicQchistory> BasicQchistories { get; set; }

    public virtual DbSet<BasicQcsetting> BasicQcsettings { get; set; }

    public virtual DbSet<BasicReason> BasicReasons { get; set; }

    public virtual DbSet<BasicReasonType> BasicReasonTypes { get; set; }

    public virtual DbSet<BasicReasonZz> BasicReasonZzs { get; set; }

    public virtual DbSet<BasicReplacePositionNumber> BasicReplacePositionNumbers { get; set; }

    public virtual DbSet<BasicResource> BasicResources { get; set; }

    public virtual DbSet<BasicResourceDown> BasicResourceDowns { get; set; }

    public virtual DbSet<BasicResourceGroup> BasicResourceGroups { get; set; }

    public virtual DbSet<BasicResourceHourQty> BasicResourceHourQties { get; set; }

    public virtual DbSet<BasicResourcePara> BasicResourceParas { get; set; }

    public virtual DbSet<BasicResourceParaSub> BasicResourceParaSubs { get; set; }

    public virtual DbSet<BasicResourceStatus> BasicResourceStatuses { get; set; }

    public virtual DbSet<BasicResourceStatusZz> BasicResourceStatusZzs { get; set; }

    public virtual DbSet<BasicResourceSub> BasicResourceSubs { get; set; }

    public virtual DbSet<BasicResourceType> BasicResourceTypes { get; set; }

    public virtual DbSet<BasicResourceTypeChangeTime> BasicResourceTypeChangeTimes { get; set; }

    public virtual DbSet<BasicResourceTypeWorkTime> BasicResourceTypeWorkTimes { get; set; }

    public virtual DbSet<BasicSerialNo> BasicSerialNos { get; set; }

    public virtual DbSet<BasicShutdownreason> BasicShutdownreasons { get; set; }

    public virtual DbSet<BasicSimilarMaterialType> BasicSimilarMaterialTypes { get; set; }

    public virtual DbSet<BasicSupplier> BasicSuppliers { get; set; }

    public virtual DbSet<BasicSupplierAddress> BasicSupplierAddresses { get; set; }

    public virtual DbSet<BasicSupplierForwarderMain> BasicSupplierForwarderMains { get; set; }

    public virtual DbSet<BasicSupplierForwarderSub> BasicSupplierForwarderSubs { get; set; }

    public virtual DbSet<BasicSupplierWareHouse> BasicSupplierWareHouses { get; set; }

    public virtual DbSet<BasicSystemParaMain> BasicSystemParaMains { get; set; }

    public virtual DbSet<BasicSystemParaSub> BasicSystemParaSubs { get; set; }

    public virtual DbSet<BasicTeamMain> BasicTeamMains { get; set; }

    public virtual DbSet<BasicTeamSub> BasicTeamSubs { get; set; }

    public virtual DbSet<BasicTestHistory> BasicTestHistories { get; set; }

    public virtual DbSet<BasicTheTemplateMain> BasicTheTemplateMains { get; set; }

    public virtual DbSet<BasicTheTemplateSub> BasicTheTemplateSubs { get; set; }

    public virtual DbSet<BasicTransfer> BasicTransfers { get; set; }

    public virtual DbSet<BasicUnit> BasicUnits { get; set; }

    public virtual DbSet<BasicVProcessAction> BasicVProcessActions { get; set; }

    public virtual DbSet<BasicVProcessMaterialArea> BasicVProcessMaterialAreas { get; set; }

    public virtual DbSet<BasicVResourceParam> BasicVResourceParams { get; set; }

    public virtual DbSet<BasicWareArea> BasicWareAreas { get; set; }

    public virtual DbSet<BasicWareAreaType> BasicWareAreaTypes { get; set; }

    public virtual DbSet<BasicWareHouse> BasicWareHouses { get; set; }

    public virtual DbSet<BasicWareHouseErp> BasicWareHouseErps { get; set; }

    public virtual DbSet<BasicWareHouseType> BasicWareHouseTypes { get; set; }

    public virtual DbSet<BasicWeldGroup> BasicWeldGroups { get; set; }

    public virtual DbSet<BasicWeldInformation> BasicWeldInformations { get; set; }

    public virtual DbSet<BasicWhMasterDatum> BasicWhMasterData { get; set; }

    public virtual DbSet<BasicWharea> BasicWhareas { get; set; }

    public virtual DbSet<BasicWhchangeRoute> BasicWhchangeRoutes { get; set; }

    public virtual DbSet<BasicWhuser> BasicWhusers { get; set; }

    public virtual DbSet<BasicWirePara> BasicWireParas { get; set; }

    public virtual DbSet<BasicWorkCenter> BasicWorkCenters { get; set; }

    public virtual DbSet<BasicWorkCenterHour> BasicWorkCenterHours { get; set; }

    public virtual DbSet<BasicWorkCenterUser> BasicWorkCenterUsers { get; set; }

    public virtual DbSet<Bu> Bus { get; set; }

    public virtual DbSet<ClockInTime> ClockInTimes { get; set; }

    public virtual DbSet<ClockShift> ClockShifts { get; set; }

    public virtual DbSet<CursorBarcodeInfo> CursorBarcodeInfos { get; set; }

    public virtual DbSet<CustomerCodeImport> CustomerCodeImports { get; set; }

    public virtual DbSet<DatabaseChange> DatabaseChanges { get; set; }

    public virtual DbSet<DeadlockTest> DeadlockTests { get; set; }

    public virtual DbSet<EdiAnnouncementMain> EdiAnnouncementMains { get; set; }

    public virtual DbSet<EdiAnnouncementSub> EdiAnnouncementSubs { get; set; }

    public virtual DbSet<EdiDeliverGoodsMain> EdiDeliverGoodsMains { get; set; }

    public virtual DbSet<EdiDeliverGoodsSub> EdiDeliverGoodsSubs { get; set; }

    public virtual DbSet<EdiDeliverGoodsSubActual> EdiDeliverGoodsSubActuals { get; set; }

    public virtual DbSet<EdiDeliveryPlan> EdiDeliveryPlans { get; set; }

    public virtual DbSet<EdiForecastInformation> EdiForecastInformations { get; set; }

    public virtual DbSet<EdiForecastSchedule> EdiForecastSchedules { get; set; }

    public virtual DbSet<EdiReturnGoodsMain> EdiReturnGoodsMains { get; set; }

    public virtual DbSet<EdiReturnGoodsSub> EdiReturnGoodsSubs { get; set; }

    public virtual DbSet<EdiReturnGoodsSubActual> EdiReturnGoodsSubActuals { get; set; }

    public virtual DbSet<EdiSettlementMain> EdiSettlementMains { get; set; }

    public virtual DbSet<EdiSettlementSub> EdiSettlementSubs { get; set; }

    public virtual DbSet<EventCategory> EventCategories { get; set; }

    public virtual DbSet<FacilityFacilityInfo> FacilityFacilityInfos { get; set; }

    public virtual DbSet<FacilityFacilityInfoType> FacilityFacilityInfoTypes { get; set; }

    public virtual DbSet<GyCzygl> GyCzygls { get; set; }

    public virtual DbSet<GyVDate> GyVDates { get; set; }

    public virtual DbSet<GyVMaterial> GyVMaterials { get; set; }

    public virtual DbSet<GyVMaterialCut> GyVMaterialCuts { get; set; }

    public virtual DbSet<GyVMaterialWeld> GyVMaterialWelds { get; set; }

    public virtual DbSet<GyVResource> GyVResources { get; set; }

    public virtual DbSet<GyVResourceStatus> GyVResourceStatuses { get; set; }

    public virtual DbSet<Id> Ids { get; set; }

    public virtual DbSet<ImportInherBill> ImportInherBills { get; set; }

    public virtual DbSet<InspectionTemplateMain> InspectionTemplateMains { get; set; }

    public virtual DbSet<InspectionTemplateSub> InspectionTemplateSubs { get; set; }

    public virtual DbSet<InterfaceVHrwcscreateTask> InterfaceVHrwcscreateTasks { get; set; }

    public virtual DbSet<InterfaceVHrwcscreateTask0> InterfaceVHrwcscreateTask0s { get; set; }

    public virtual DbSet<InterfaceVHrwcscreateTask2> InterfaceVHrwcscreateTask2s { get; set; }

    public virtual DbSet<InterfaceVProductionMain> InterfaceVProductionMains { get; set; }

    public virtual DbSet<InterfaceVPurchaseMain> InterfaceVPurchaseMains { get; set; }

    public virtual DbSet<InterfaceVPurchaseOrderMain> InterfaceVPurchaseOrderMains { get; set; }

    public virtual DbSet<InterfaceVPurchaseOrderSub> InterfaceVPurchaseOrderSubs { get; set; }

    public virtual DbSet<InterfaceVPurchaseSub> InterfaceVPurchaseSubs { get; set; }

    public virtual DbSet<InterfaceVRcsrecord> InterfaceVRcsrecords { get; set; }

    public virtual DbSet<InterfaceVRcsremovelocation> InterfaceVRcsremovelocations { get; set; }

    public virtual DbSet<InterfaceVSaleErp> InterfaceVSaleErps { get; set; }

    public virtual DbSet<InterfaceVSaleErpSub> InterfaceVSaleErpSubs { get; set; }

    public virtual DbSet<InterfaceVSaleMe> InterfaceVSaleMes { get; set; }

    public virtual DbSet<InterfaceVSaleMessub> InterfaceVSaleMessubs { get; set; }

    public virtual DbSet<InterfaceVToQmssub> InterfaceVToQmssubs { get; set; }

    public virtual DbSet<InterfaceVTransferOrderMain> InterfaceVTransferOrderMains { get; set; }

    public virtual DbSet<InterfaceVTransferOrderSub> InterfaceVTransferOrderSubs { get; set; }

    public virtual DbSet<InterfaceVWcseditPriority> InterfaceVWcseditPriorities { get; set; }

    public virtual DbSet<InterfaceVWcsrecord> InterfaceVWcsrecords { get; set; }

    public virtual DbSet<InterfaceVWcsremove> InterfaceVWcsremoves { get; set; }

    public virtual DbSet<InterfaceVWcsremoveTask> InterfaceVWcsremoveTasks { get; set; }

    public virtual DbSet<InterfaceVWwpurchaseMain> InterfaceVWwpurchaseMains { get; set; }

    public virtual DbSet<InterfaceVWwpurchaseSub> InterfaceVWwpurchaseSubs { get; set; }

    public virtual DbSet<InterfaceVZaFaMain> InterfaceVZaFaMains { get; set; }

    public virtual DbSet<InterfaceVZaFaSub> InterfaceVZaFaSubs { get; set; }

    public virtual DbSet<InterfaceVZaShouMain> InterfaceVZaShouMains { get; set; }

    public virtual DbSet<InterfaceVZaShouSub> InterfaceVZaShouSubs { get; set; }

    public virtual DbSet<IqcInspection> IqcInspections { get; set; }

    public virtual DbSet<LayBoard> LayBoards { get; set; }

    public virtual DbSet<LayCategory> LayCategories { get; set; }

    public virtual DbSet<LayReport> LayReports { get; set; }

    public virtual DbSet<LayReportSub> LayReportSubs { get; set; }

    public virtual DbSet<LayReportSubControl> LayReportSubControls { get; set; }

    public virtual DbSet<LdYtmplan> LdYtmplans { get; set; }

    public virtual DbSet<Linshi> Linshis { get; set; }

    public virtual DbSet<MaterialAttribute> MaterialAttributes { get; set; }

    public virtual DbSet<Mes2erpSync> Mes2erpSyncs { get; set; }

    public virtual DbSet<MoldMaintenanceMain> MoldMaintenanceMains { get; set; }

    public virtual DbSet<MoldMaintenanceSub> MoldMaintenanceSubs { get; set; }

    public virtual DbSet<MoldMoldBlade> MoldMoldBlades { get; set; }

    public virtual DbSet<MoldMoldInfo> MoldMoldInfos { get; set; }

    public virtual DbSet<PProductionBarCodeTraceBack> PProductionBarCodeTraceBacks { get; set; }

    public virtual DbSet<ParameterQualityCrimp> ParameterQualityCrimps { get; set; }

    public virtual DbSet<ProductionApsVersion> ProductionApsVersions { get; set; }

    public virtual DbSet<ProductionBadReason> ProductionBadReasons { get; set; }

    public virtual DbSet<ProductionBarCodeBzmain> ProductionBarCodeBzmains { get; set; }

    public virtual DbSet<ProductionBarCodeBzsub> ProductionBarCodeBzsubs { get; set; }

    public virtual DbSet<ProductionBarCodeTraceBack> ProductionBarCodeTraceBacks { get; set; }

    public virtual DbSet<ProductionBarcodeInfo> ProductionBarcodeInfos { get; set; }

    public virtual DbSet<ProductionBarcodeIntreface> ProductionBarcodeIntrefaces { get; set; }

    public virtual DbSet<ProductionBarcodeQuan> ProductionBarcodeQuans { get; set; }

    public virtual DbSet<ProductionBarcodeTransfer> ProductionBarcodeTransfers { get; set; }

    public virtual DbSet<ProductionCapacity> ProductionCapacities { get; set; }

    public virtual DbSet<ProductionCapacityDetailed> ProductionCapacityDetaileds { get; set; }

    public virtual DbSet<ProductionCapacityPara> ProductionCapacityParas { get; set; }

    public virtual DbSet<ProductionCapacityRateRecord> ProductionCapacityRateRecords { get; set; }

    public virtual DbSet<ProductionCapacityVersion> ProductionCapacityVersions { get; set; }

    public virtual DbSet<ProductionChallengeParameterRecordSub> ProductionChallengeParameterRecordSubs { get; set; }

    public virtual DbSet<ProductionChallengeRecordMain> ProductionChallengeRecordMains { get; set; }

    public virtual DbSet<ProductionChallengeRecordSub> ProductionChallengeRecordSubs { get; set; }

    public virtual DbSet<ProductionChangeRecord> ProductionChangeRecords { get; set; }

    public virtual DbSet<ProductionDayReport> ProductionDayReports { get; set; }

    public virtual DbSet<ProductionDemand> ProductionDemands { get; set; }

    public virtual DbSet<ProductionHourProduction> ProductionHourProductions { get; set; }

    public virtual DbSet<ProductionMaterialMain> ProductionMaterialMains { get; set; }

    public virtual DbSet<ProductionMaterialSub> ProductionMaterialSubs { get; set; }

    public virtual DbSet<ProductionParamValue> ProductionParamValues { get; set; }

    public virtual DbSet<ProductionParameterMain> ProductionParameterMains { get; set; }

    public virtual DbSet<ProductionParameterRecordMain> ProductionParameterRecordMains { get; set; }

    public virtual DbSet<ProductionParameterRecordSub> ProductionParameterRecordSubs { get; set; }

    public virtual DbSet<ProductionParameterSub> ProductionParameterSubs { get; set; }

    public virtual DbSet<ProductionPlan> ProductionPlans { get; set; }

    public virtual DbSet<ProductionProductionInfo> ProductionProductionInfos { get; set; }

    public virtual DbSet<ProductionQchistoryMain> ProductionQchistoryMains { get; set; }

    public virtual DbSet<ProductionQchistorySub> ProductionQchistorySubs { get; set; }

    public virtual DbSet<ProductionReplaceKey> ProductionReplaceKeys { get; set; }

    public virtual DbSet<ProductionReplaceKeySub> ProductionReplaceKeySubs { get; set; }

    public virtual DbSet<ProductionResourceDown> ProductionResourceDowns { get; set; }

    public virtual DbSet<ProductionResourceMaterial> ProductionResourceMaterials { get; set; }

    public virtual DbSet<ProductionResourcewait> ProductionResourcewaits { get; set; }

    public virtual DbSet<ProductionStandardTime> ProductionStandardTimes { get; set; }

    public virtual DbSet<ProductionTaskBill> ProductionTaskBills { get; set; }

    public virtual DbSet<ProductionTaskBillSub> ProductionTaskBillSubs { get; set; }

    public virtual DbSet<ProductionTaskBillSubMaterial> ProductionTaskBillSubMaterials { get; set; }

    public virtual DbSet<ProductionTaskBillSubQc> ProductionTaskBillSubQcs { get; set; }

    public virtual DbSet<ProductionTeamRecordMain> ProductionTeamRecordMains { get; set; }

    public virtual DbSet<ProductionTeamRecordSub> ProductionTeamRecordSubs { get; set; }

    public virtual DbSet<ProductionTongguolv> ProductionTongguolvs { get; set; }

    public virtual DbSet<QcInspection> QcInspections { get; set; }

    public virtual DbSet<QcInspectionActual> QcInspectionActuals { get; set; }

    public virtual DbSet<QcInspectionSheetMain> QcInspectionSheetMains { get; set; }

    public virtual DbSet<QcInspectionSheetSub> QcInspectionSheetSubs { get; set; }

    public virtual DbSet<QcTemplateMain> QcTemplateMains { get; set; }

    public virtual DbSet<QcTemplateSub> QcTemplateSubs { get; set; }

    public virtual DbSet<ReportChangeMaterial> ReportChangeMaterials { get; set; }

    public virtual DbSet<RtRouting> RtRoutings { get; set; }

    public virtual DbSet<RtVBom> RtVBoms { get; set; }

    public virtual DbSet<SbVTemplateList> SbVTemplateLists { get; set; }

    public virtual DbSet<ScBarCodeInfo> ScBarCodeInfos { get; set; }

    public virtual DbSet<ScBarCodeInfoZz> ScBarCodeInfoZzs { get; set; }

    public virtual DbSet<ScBarCodeQuan> ScBarCodeQuans { get; set; }

    public virtual DbSet<ScBarCodeQuanZz> ScBarCodeQuanZzs { get; set; }

    public virtual DbSet<ScBarCodeTransfer> ScBarCodeTransfers { get; set; }

    public virtual DbSet<ScBarCodeTransferZz> ScBarCodeTransferZzs { get; set; }

    public virtual DbSet<ScBarcodeBz> ScBarcodeBzs { get; set; }

    public virtual DbSet<ScControlInBillMain> ScControlInBillMains { get; set; }

    public virtual DbSet<ScControlInBillSub> ScControlInBillSubs { get; set; }

    public virtual DbSet<ScControlWhy> ScControlWhies { get; set; }

    public virtual DbSet<ScControlinBillDetail> ScControlinBillDetails { get; set; }

    public virtual DbSet<ScCountRecordHjx> ScCountRecordHjxes { get; set; }

    public virtual DbSet<ScMoldTransfer> ScMoldTransfers { get; set; }

    public virtual DbSet<ScParaSetting> ScParaSettings { get; set; }

    public virtual DbSet<ScPlanBillBarCodeJh> ScPlanBillBarCodeJhs { get; set; }

    public virtual DbSet<ScQchistoryZz> ScQchistoryZzs { get; set; }

    public virtual DbSet<ScResourceRecordHjx> ScResourceRecordHjxes { get; set; }

    public virtual DbSet<ScRontingInfoJh> ScRontingInfoJhs { get; set; }

    public virtual DbSet<ScVBarcodebzList> ScVBarcodebzLists { get; set; }

    public virtual DbSet<ScVTechnologyRoutingInfo> ScVTechnologyRoutingInfos { get; set; }

    public virtual DbSet<ScVWeldGroup> ScVWeldGroups { get; set; }

    public virtual DbSet<Subactualtemp> Subactualtemps { get; set; }

    public virtual DbSet<SynConfig> SynConfigs { get; set; }

    public virtual DbSet<SyncAnDeng> SyncAnDengs { get; set; }

    public virtual DbSet<SyncHmwcsrecord> SyncHmwcsrecords { get; set; }

    public virtual DbSet<SyncRcsrecord> SyncRcsrecords { get; set; }

    public virtual DbSet<SyncRecord> SyncRecords { get; set; }

    public virtual DbSet<SyncResourceErr> SyncResourceErrs { get; set; }

    public virtual DbSet<SysApplication> SysApplications { get; set; }

    public virtual DbSet<SysBillOperationRecord> SysBillOperationRecords { get; set; }

    public virtual DbSet<SysDept> SysDepts { get; set; }

    public virtual DbSet<SysDictionary> SysDictionaries { get; set; }

    public virtual DbSet<SysEntity> SysEntities { get; set; }

    public virtual DbSet<SysFeedingInfo> SysFeedingInfos { get; set; }

    public virtual DbSet<SysFilter> SysFilters { get; set; }

    public virtual DbSet<SysFlowManagement> SysFlowManagements { get; set; }

    public virtual DbSet<SysLog> SysLogs { get; set; }

    public virtual DbSet<SysMesAuthority> SysMesAuthorities { get; set; }

    public virtual DbSet<SysMessage> SysMessages { get; set; }

    public virtual DbSet<SysModule> SysModules { get; set; }

    public virtual DbSet<SysModuleButton> SysModuleButtons { get; set; }

    public virtual DbSet<SysOperation> SysOperations { get; set; }

    public virtual DbSet<SysOperationFlow> SysOperationFlows { get; set; }

    public virtual DbSet<SysParam> SysParams { get; set; }

    public virtual DbSet<SysPeriod> SysPeriods { get; set; }

    public virtual DbSet<SysPosition> SysPositions { get; set; }

    public virtual DbSet<SysRelation> SysRelations { get; set; }

    public virtual DbSet<SysRole> SysRoles { get; set; }

    public virtual DbSet<SysTableMain> SysTableMains { get; set; }

    public virtual DbSet<SysTableSub> SysTableSubs { get; set; }

    public virtual DbSet<SysUser> SysUsers { get; set; }

    public virtual DbSet<SysUserFaceFeature> SysUserFaceFeatures { get; set; }

    public virtual DbSet<Sysdiagram> Sysdiagrams { get; set; }

    public virtual DbSet<SystemWebApiSetting> SystemWebApiSettings { get; set; }

    public virtual DbSet<TechnologyBom> TechnologyBoms { get; set; }

    public virtual DbSet<TechnologyProcess> TechnologyProcesses { get; set; }

    public virtual DbSet<TechnologyProcessFlowMain> TechnologyProcessFlowMains { get; set; }

    public virtual DbSet<TechnologyProcessFlowMainZz> TechnologyProcessFlowMainZzs { get; set; }

    public virtual DbSet<TechnologyProcessFlowSub> TechnologyProcessFlowSubs { get; set; }

    public virtual DbSet<TechnologyProcessFlowSubZz> TechnologyProcessFlowSubZzs { get; set; }

    public virtual DbSet<TechnologyRouting> TechnologyRoutings { get; set; }

    public virtual DbSet<TechnologyRoutingInfo> TechnologyRoutingInfos { get; set; }

    public virtual DbSet<TechnologyRoutingInfoZz> TechnologyRoutingInfoZzs { get; set; }

    public virtual DbSet<TechnologyRoutingLv> TechnologyRoutingLvs { get; set; }

    public virtual DbSet<TechnologyRoutingRemark> TechnologyRoutingRemarks { get; set; }

    public virtual DbSet<TechnologyRoutingSub> TechnologyRoutingSubs { get; set; }

    public virtual DbSet<TechnologyRoutingSubMaterial> TechnologyRoutingSubMaterials { get; set; }

    public virtual DbSet<TechnologyRoutingSubQc> TechnologyRoutingSubQcs { get; set; }

    public virtual DbSet<Temp> Temps { get; set; }

    public virtual DbSet<TempImportCgdd> TempImportCgdds { get; set; }

    public virtual DbSet<TempSynchronizeCgdd> TempSynchronizeCgdds { get; set; }

    public virtual DbSet<TempSynchronizeDepartment> TempSynchronizeDepartments { get; set; }

    public virtual DbSet<TempSynchronizeMaterial> TempSynchronizeMaterials { get; set; }

    public virtual DbSet<TempSynchronizeMtrvender> TempSynchronizeMtrvenders { get; set; }

    public virtual DbSet<TempSynchronizePrdOrdermtrneed> TempSynchronizePrdOrdermtrneeds { get; set; }

    public virtual DbSet<TempSynchronizePrdOrderproduceinfo> TempSynchronizePrdOrderproduceinfos { get; set; }

    public virtual DbSet<TempSynchronizePrdOutprdleadmtr> TempSynchronizePrdOutprdleadmtrs { get; set; }

    public virtual DbSet<TempSynchronizePrdOutprdsh> TempSynchronizePrdOutprdshes { get; set; }

    public virtual DbSet<TempSynchronizePrdTaskleadmtr> TempSynchronizePrdTaskleadmtrs { get; set; }

    public virtual DbSet<TempSynchronizePrdWarpleadmtr> TempSynchronizePrdWarpleadmtrs { get; set; }

    public virtual DbSet<TempSynchronizePrdWarpplan> TempSynchronizePrdWarpplans { get; set; }

    public virtual DbSet<TempSynchronizePrdWeavingplan> TempSynchronizePrdWeavingplans { get; set; }

    public virtual DbSet<TempSynchronizePrdWeavingtask> TempSynchronizePrdWeavingtasks { get; set; }

    public virtual DbSet<TempSynchronizeSupplier> TempSynchronizeSuppliers { get; set; }

    public virtual DbSet<TempTpnew> TempTpnews { get; set; }

    public virtual DbSet<VBarcodeInventory> VBarcodeInventories { get; set; }

    public virtual DbSet<VBasicChallengeMain> VBasicChallengeMains { get; set; }

    public virtual DbSet<VBasicChallengeSub> VBasicChallengeSubs { get; set; }

    public virtual DbSet<VBasicClass> VBasicClasses { get; set; }

    public virtual DbSet<VBasicParametersub> VBasicParametersubs { get; set; }

    public virtual DbSet<VBasicProductionTemplateSub> VBasicProductionTemplateSubs { get; set; }

    public virtual DbSet<VBasicTeamMain> VBasicTeamMains { get; set; }

    public virtual DbSet<VBasicTeamSub> VBasicTeamSubs { get; set; }

    public virtual DbSet<VHmwcssaleOut> VHmwcssaleOuts { get; set; }

    public virtual DbSet<VMaterialInventory> VMaterialInventories { get; set; }

    public virtual DbSet<VMaterialProject> VMaterialProjects { get; set; }

    public virtual DbSet<VProductionBarcodeInfo> VProductionBarcodeInfos { get; set; }

    public virtual DbSet<VProductionBarcodeInfo2> VProductionBarcodeInfo2s { get; set; }

    public virtual DbSet<VProductionBarcodePack> VProductionBarcodePacks { get; set; }

    public virtual DbSet<VProductionGood> VProductionGoods { get; set; }

    public virtual DbSet<VProductionOfflineRate> VProductionOfflineRates { get; set; }

    public virtual DbSet<VProductionTaskBill> VProductionTaskBills { get; set; }

    public virtual DbSet<VProductionTaskBillSub> VProductionTaskBillSubs { get; set; }

    public virtual DbSet<VProductionTeamRecordSubEmployee> VProductionTeamRecordSubEmployees { get; set; }

    public virtual DbSet<VTaskCancel> VTaskCancels { get; set; }

    public virtual DbSet<VTaskInbound> VTaskInbounds { get; set; }

    public virtual DbSet<VTaskOutbound> VTaskOutbounds { get; set; }

    public virtual DbSet<VTaskSearch> VTaskSearches { get; set; }

    public virtual DbSet<VTechnologyRoutingSub> VTechnologyRoutingSubs { get; set; }

    public virtual DbSet<VWmsSaleSubActual> VWmsSaleSubActuals { get; set; }

    public virtual DbSet<WarehouseShelfConfig> WarehouseShelfConfigs { get; set; }

    public virtual DbSet<WfBillTypeReplaceUser> WfBillTypeReplaceUsers { get; set; }

    public virtual DbSet<WfFlowInstance> WfFlowInstances { get; set; }

    public virtual DbSet<WfFlowInstanceHistory> WfFlowInstanceHistories { get; set; }

    public virtual DbSet<WfFlowInstanceStep> WfFlowInstanceSteps { get; set; }

    public virtual DbSet<WfFlowInstanceStepTo> WfFlowInstanceStepTos { get; set; }

    public virtual DbSet<WfFlowTemp> WfFlowTemps { get; set; }

    public virtual DbSet<WfFlowTempStep> WfFlowTempSteps { get; set; }

    public virtual DbSet<WfFlowTempStepTo> WfFlowTempStepTos { get; set; }

    public virtual DbSet<WfFlowType> WfFlowTypes { get; set; }

    public virtual DbSet<WfForm> WfForms { get; set; }

    public virtual DbSet<WfForm1> WfForms1 { get; set; }

    public virtual DbSet<WfFormTemp> WfFormTemps { get; set; }

    public virtual DbSet<WfFormTempButton> WfFormTempButtons { get; set; }

    public virtual DbSet<WfFormTempField> WfFormTempFields { get; set; }

    public virtual DbSet<WmsBarCodeDiscernDetail> WmsBarCodeDiscernDetails { get; set; }

    public virtual DbSet<WmsBarCodeGroupSupportMain> WmsBarCodeGroupSupportMains { get; set; }

    public virtual DbSet<WmsBarCodeGroupSupportSub> WmsBarCodeGroupSupportSubs { get; set; }

    public virtual DbSet<WmsBarCodeInfoCp> WmsBarCodeInfoCps { get; set; }

    public virtual DbSet<WmsBarCodeMergeMain> WmsBarCodeMergeMains { get; set; }

    public virtual DbSet<WmsBarCodeMergeSub> WmsBarCodeMergeSubs { get; set; }

    public virtual DbSet<WmsBarcodeInfo> WmsBarcodeInfos { get; set; }

    public virtual DbSet<WmsBarcodeQuan> WmsBarcodeQuans { get; set; }

    public virtual DbSet<WmsBarcodeTransfer> WmsBarcodeTransfers { get; set; }

    public virtual DbSet<WmsBarcodecombineMain> WmsBarcodecombineMains { get; set; }

    public virtual DbSet<WmsBarcodesplitMain> WmsBarcodesplitMains { get; set; }

    public virtual DbSet<WmsBarcodesplitSub> WmsBarcodesplitSubs { get; set; }

    public virtual DbSet<WmsBillBarCodeCreateRecord> WmsBillBarCodeCreateRecords { get; set; }

    public virtual DbSet<WmsCircularPackaging> WmsCircularPackagings { get; set; }

    public virtual DbSet<WmsDefectRegistrationInterface> WmsDefectRegistrationInterfaces { get; set; }

    public virtual DbSet<WmsDisassembleInMain> WmsDisassembleInMains { get; set; }

    public virtual DbSet<WmsDisassembleInSub> WmsDisassembleInSubs { get; set; }

    public virtual DbSet<WmsDisassembleMain> WmsDisassembleMains { get; set; }

    public virtual DbSet<WmsDisassembleSub> WmsDisassembleSubs { get; set; }

    public virtual DbSet<WmsDisassembleSubActual> WmsDisassembleSubActuals { get; set; }

    public virtual DbSet<WmsErpPurchaseMain> WmsErpPurchaseMains { get; set; }

    public virtual DbSet<WmsErpPurchaseSub> WmsErpPurchaseSubs { get; set; }

    public virtual DbSet<WmsInventoryBarcode> WmsInventoryBarcodes { get; set; }

    public virtual DbSet<WmsInventoryMain> WmsInventoryMains { get; set; }

    public virtual DbSet<WmsInventoryMaterial> WmsInventoryMaterials { get; set; }

    public virtual DbSet<WmsInventorySub> WmsInventorySubs { get; set; }

    public virtual DbSet<WmsInventorySubActual> WmsInventorySubActuals { get; set; }

    public virtual DbSet<WmsInventoryWareArea> WmsInventoryWareAreas { get; set; }

    public virtual DbSet<WmsJobhmwcsout> WmsJobhmwcsouts { get; set; }

    public virtual DbSet<WmsLineCutting> WmsLineCuttings { get; set; }

    public virtual DbSet<WmsLineCuttingSub> WmsLineCuttingSubs { get; set; }

    public virtual DbSet<WmsLineReturnMain> WmsLineReturnMains { get; set; }

    public virtual DbSet<WmsLineReturnSub> WmsLineReturnSubs { get; set; }

    public virtual DbSet<WmsLineReturnSubActual> WmsLineReturnSubActuals { get; set; }

    public virtual DbSet<WmsManualMaterialReturnMain> WmsManualMaterialReturnMains { get; set; }

    public virtual DbSet<WmsManualMaterialReturnSub> WmsManualMaterialReturnSubs { get; set; }

    public virtual DbSet<WmsManualMaterialReturnSubActual> WmsManualMaterialReturnSubActuals { get; set; }

    public virtual DbSet<WmsMesintoPurchase> WmsMesintoPurchases { get; set; }

    public virtual DbSet<WmsMoveMain> WmsMoveMains { get; set; }

    public virtual DbSet<WmsMoveSub> WmsMoveSubs { get; set; }

    public virtual DbSet<WmsNoBarcodeTransfer> WmsNoBarcodeTransfers { get; set; }

    public virtual DbSet<WmsNonBarcodeInfo> WmsNonBarcodeInfos { get; set; }

    public virtual DbSet<WmsOrderDetail> WmsOrderDetails { get; set; }

    public virtual DbSet<WmsOtherMain> WmsOtherMains { get; set; }

    public virtual DbSet<WmsOtherSub> WmsOtherSubs { get; set; }

    public virtual DbSet<WmsOtherSubActual> WmsOtherSubActuals { get; set; }

    public virtual DbSet<WmsPickMain> WmsPickMains { get; set; }

    public virtual DbSet<WmsPickSub> WmsPickSubs { get; set; }

    public virtual DbSet<WmsPickingMain> WmsPickingMains { get; set; }

    public virtual DbSet<WmsPickingSub> WmsPickingSubs { get; set; }

    public virtual DbSet<WmsPickingSubActual> WmsPickingSubActuals { get; set; }

    public virtual DbSet<WmsProcessPlanBillMesWeld> WmsProcessPlanBillMesWelds { get; set; }

    public virtual DbSet<WmsProductionMain> WmsProductionMains { get; set; }

    public virtual DbSet<WmsProductionOrderMain> WmsProductionOrderMains { get; set; }

    public virtual DbSet<WmsProductionOrderSub> WmsProductionOrderSubs { get; set; }

    public virtual DbSet<WmsProductionPpbomMain> WmsProductionPpbomMains { get; set; }

    public virtual DbSet<WmsProductionPpbomSub> WmsProductionPpbomSubs { get; set; }

    public virtual DbSet<WmsProductionSub> WmsProductionSubs { get; set; }

    public virtual DbSet<WmsProductionSubActual> WmsProductionSubActuals { get; set; }

    public virtual DbSet<WmsPurchaseMain> WmsPurchaseMains { get; set; }

    public virtual DbSet<WmsPurchaseOrderMain> WmsPurchaseOrderMains { get; set; }

    public virtual DbSet<WmsPurchaseOrderSub> WmsPurchaseOrderSubs { get; set; }

    public virtual DbSet<WmsPurchaseSub> WmsPurchaseSubs { get; set; }

    public virtual DbSet<WmsPurchaseSubActual> WmsPurchaseSubActuals { get; set; }

    public virtual DbSet<WmsQmstoWmsmain> WmsQmstoWmsmains { get; set; }

    public virtual DbSet<WmsQmstoWmssub> WmsQmstoWmssubs { get; set; }

    public virtual DbSet<WmsQueryDateNo> WmsQueryDateNos { get; set; }

    public virtual DbSet<WmsQueryStnWlinfo> WmsQueryStnWlinfos { get; set; }

    public virtual DbSet<WmsRollMarkingInformation> WmsRollMarkingInformations { get; set; }

    public virtual DbSet<WmsSaleMain> WmsSaleMains { get; set; }

    public virtual DbSet<WmsSaleOrderMain> WmsSaleOrderMains { get; set; }

    public virtual DbSet<WmsSaleOrderSub> WmsSaleOrderSubs { get; set; }

    public virtual DbSet<WmsSaleSub> WmsSaleSubs { get; set; }

    public virtual DbSet<WmsSaleSubActual> WmsSaleSubActuals { get; set; }

    public virtual DbSet<WmsSaleTransferMain> WmsSaleTransferMains { get; set; }

    public virtual DbSet<WmsSaleTransferSub> WmsSaleTransferSubs { get; set; }

    public virtual DbSet<WmsSaleTransferSubActual> WmsSaleTransferSubActuals { get; set; }

    public virtual DbSet<WmsSparePartsInOutMain> WmsSparePartsInOutMains { get; set; }

    public virtual DbSet<WmsSparePartsInOutSub> WmsSparePartsInOutSubs { get; set; }

    public virtual DbSet<WmsSpecifySynchronization> WmsSpecifySynchronizations { get; set; }

    public virtual DbSet<WmsTransferOrderMain> WmsTransferOrderMains { get; set; }

    public virtual DbSet<WmsTransferOrderResult> WmsTransferOrderResults { get; set; }

    public virtual DbSet<WmsTransferOrderSub> WmsTransferOrderSubs { get; set; }

    public virtual DbSet<WmsTransferOrderSubActual> WmsTransferOrderSubActuals { get; set; }

    public virtual DbSet<WmsTransferOrderSubActualLkbarCode> WmsTransferOrderSubActualLkbarCodes { get; set; }

    public virtual DbSet<WmsTransferOtherBillOutBound> WmsTransferOtherBillOutBounds { get; set; }

    public virtual DbSet<WmsU9buckleMain> WmsU9buckleMains { get; set; }

    public virtual DbSet<WmsU9buckleSub> WmsU9buckleSubs { get; set; }

    public virtual DbSet<WmsU9buckleSubActual> WmsU9buckleSubActuals { get; set; }

    public virtual DbSet<XtUserLoginHistory> XtUserLoginHistories { get; set; }

    public virtual DbSet<ZkcardInterface> ZkcardInterfaces { get; set; }

//     protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
// #warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
//         => optionsBuilder.UseSqlServer("Server=192.168.100.244;Database=WAES_ATS_TEST;User Id=sa;Password=!@#123qwe;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ArPendingApproval>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("AR_PendingApproval");

            entity.Property(e => e.BillCode)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_AR_PendingApproval_BillCode");
            entity.Property(e => e.BillDate)
                .HasDefaultValueSql("(getdate())", "DF_AR_PendingApproval_BillDate")
                .HasColumnType("datetime");
            entity.Property(e => e.KeyValue)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_AR_PendingApproval_KeyValue");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_AR_PendingApproval_Remark");
        });

        modelBuilder.Entity<AsrsTaskMain>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ASRS_Tas__3214EC076FEF0FFB");

            entity.ToTable("ASRS_TaskMain");

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.BeginPoint)
                .HasMaxLength(50)
                .HasDefaultValue("")
                .HasComment("起始位置");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())")
                .HasComment("创建时间")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.EndPoint)
                .HasMaxLength(50)
                .HasDefaultValue("")
                .HasComment("结束位置");
            entity.Property(e => e.LastUpdateDate)
                .HasDefaultValueSql("(getdate())")
                .HasComment("最后修改时间")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Operator)
                .HasMaxLength(50)
                .HasDefaultValue("")
                .HasComment("操作员");
            entity.Property(e => e.Remark)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_ASRS_TaskMain_Remark");
            entity.Property(e => e.Result)
                .HasMaxLength(50)
                .HasDefaultValue("")
                .HasComment("执行结果(1.正常完成,2.手动完成,3.取消执行,4.未启动,5.执行中,6.出错)");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
            entity.Property(e => e.TaskId)
                .HasMaxLength(50)
                .HasDefaultValue("")
                .HasComment("任务Id");
            entity.Property(e => e.TaskType)
                .HasMaxLength(50)
                .HasComment("任务类型");
            entity.Property(e => e.TpbarCode)
                .HasMaxLength(50)
                .HasDefaultValue("")
                .HasComment("托盘码")
                .HasColumnName("TPBarCode");
            entity.Property(e => e.WareHouseCode)
                .HasMaxLength(50)
                .HasDefaultValue("")
                .HasComment("仓库编码");
        });

        modelBuilder.Entity<AsrsTaskSub>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ASRS_Tas__3214EC071F921A2C");

            entity.ToTable("ASRS_TaskSub");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BarCode)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasComment("条码");
            entity.Property(e => e.BarCodeBind)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasComment("条码");
            entity.Property(e => e.BatchNum)
                .HasMaxLength(50)
                .HasDefaultValue("")
                .HasComment("批次");
            entity.Property(e => e.BillId).HasComment("单据ID");
            entity.Property(e => e.BillSubId).HasComment("单据明细Id");
            entity.Property(e => e.BillTypeId).HasComment("单据类型");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())")
                .HasComment("创建时间")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.CustomerId).HasComment("客户");
            entity.Property(e => e.Flag).HasComment("是否托盘条码");
            entity.Property(e => e.LastUpdateDate)
                .HasDefaultValueSql("(getdate())")
                .HasComment("最后修改时间")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Level).HasComment("优先号");
            entity.Property(e => e.MaterialCodeBind)
                .HasMaxLength(300)
                .HasDefaultValue("")
                .HasComment("物料Id");
            entity.Property(e => e.MaterialId).HasComment("物料Id");
            entity.Property(e => e.MinPackage)
                .HasComment("包装量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Qcstatus).HasColumnName("QCStatus");
            entity.Property(e => e.Quantity)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.QuantityBind)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("")
                .HasComment("备注");
            entity.Property(e => e.Stage)
                .HasMaxLength(150)
                .HasDefaultValue("")
                .HasColumnName("stage");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.SupplierId).HasComment("供应商ID");
            entity.Property(e => e.Template)
                .HasMaxLength(150)
                .HasDefaultValue("")
                .HasComment("打印模板");
            entity.Property(e => e.TpbarCode)
                .HasMaxLength(500)
                .HasDefaultValue("")
                .HasColumnName("TPBarCode");
            entity.Property(e => e.ValidityDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.WorkCenterId).HasComment("产线");
        });

        modelBuilder.Entity<BasicAcquisition>(entity =>
        {
            entity.ToTable("Basic_Acquisition");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.Name).HasMaxLength(150);
            entity.Property(e => e.Remark).HasMaxLength(150);
        });

        modelBuilder.Entity<BasicAddress>(entity =>
        {
            entity.ToTable("Basic_Address", tb => tb.HasComment("地址信息"));

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.Address)
                .HasMaxLength(150)
                .HasComment("地址信息")
                .HasDefaultValue("", "DF_Basic_Address_Address");
            entity.Property(e => e.ContactInfo)
                .HasMaxLength(150)
                .HasComment("联系方式")
                .HasDefaultValue("", "DF_Basic_Address_ContactInfo");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_Address_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.Crossing)
                .HasMaxLength(150)
                .HasComment("卸货道口")
                .HasDefaultValue("", "DF_Basic_Address_Crossing");
            entity.Property(e => e.EmployeeId).HasComment("联系人");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_Address_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Place)
                .HasMaxLength(150)
                .HasComment("卸货")
                .HasDefaultValue("", "DF_Basic_Address_Place");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_Address_Remark");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
        });

        modelBuilder.Entity<BasicAttachment>(entity =>
        {
            entity.ToTable("Basic_Attachment");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ContentType)
                .HasMaxLength(150)
                .HasDefaultValue("");
            entity.Property(e => e.Description)
                .HasMaxLength(500)
                .HasDefaultValue("");
            entity.Property(e => e.FileFullpath)
                .HasMaxLength(500)
                .HasDefaultValue("");
            entity.Property(e => e.FileName)
                .HasMaxLength(150)
                .HasDefaultValue("");
            entity.Property(e => e.RelativeUrl)
                .HasMaxLength(500)
                .HasDefaultValue("");
            entity.Property(e => e.Url)
                .HasMaxLength(500)
                .HasDefaultValue("");
            entity.Property(e => e.Version)
                .HasMaxLength(50)
                .HasDefaultValue("");
        });

        modelBuilder.Entity<BasicAttachmentRelation>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Basic_AttachmentRelation");

            entity.Property(e => e.Description)
                .HasMaxLength(500)
                .HasDefaultValue("");
            entity.Property(e => e.TableName)
                .HasMaxLength(50)
                .HasDefaultValue("");
            entity.Property(e => e.TypeName)
                .HasMaxLength(50)
                .HasDefaultValue("");
            entity.Property(e => e.Version)
                .HasMaxLength(50)
                .HasDefaultValue("");
        });

        modelBuilder.Entity<BasicBarcodeInformation>(entity =>
        {
            entity.ToTable("Basic_Barcode_Information");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Barcode)
                .HasMaxLength(50)
                .HasComment("条码编号")
                .HasDefaultValue("", "DF_Basic_Barcode_Information_Barcode");
            entity.Property(e => e.BarcodeType)
                .HasMaxLength(50)
                .HasComment("条码类型")
                .HasDefaultValue("", "DF_Basic_Barcode_Information_Barcode_Type")
                .HasColumnName("Barcode_Type");
            entity.Property(e => e.Batch)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasComment("条码批次")
                .HasDefaultValue("", "DF_Basic_Barcode_Information_Batch");
            entity.Property(e => e.EntityId).HasComment("工厂");
            entity.Property(e => e.Flag)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasComment("是否寄售(X是寄售，空是非寄售)")
                .HasDefaultValue("", "DF_Basic_Barcode_Information_Flag");
            entity.Property(e => e.Quantity)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasComment("条码数量")
                .HasDefaultValue("", "DF_Basic_Barcode_Information_Quantity");
            entity.Property(e => e.Status)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasComment("条码状态(G 状态条码允许退料，退料完成之后状态变成H；H状态允许发料，下架，移库等业务操作；其他状态不允许货物移动)")
                .HasDefaultValue("", "DF_Basic_Barcode_Information_Status");
            entity.Property(e => e.Unit)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasComment("单位")
                .HasDefaultValue("", "DF_Basic_Barcode_Information_UNIT")
                .HasColumnName("UNIT");
            entity.Property(e => e.WhLabel)
                .HasMaxLength(50)
                .HasComment("库位标签(仓库号,仓储类型,仓位三个字段在接口中作为一个字段，值拼接在一起显示)")
                .HasDefaultValue("", "DF_Basic_Barcode_Information_WH_Label")
                .HasColumnName("WH_Label");
        });

        modelBuilder.Entity<BasicBarcodeRuleMain>(entity =>
        {
            entity.ToTable("Basic_BarcodeRuleMain", tb => tb.HasComment("条码规则主表"));

            entity.Property(e => e.BillTypeId)
                .HasComment("单据类型Id")
                .HasDefaultValueSql("('')", "DF_Basic_BarcodeRuleMain_BillTypeId");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("规则编码")
                .HasDefaultValue("", "DF_Basic_BarcodeRuleMain_Code");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_BarcodeRuleMain_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_BarcodeRuleMain_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasComment("规则名称")
                .HasDefaultValue("", "DF_Basic_BarcodeRuleMain_Name");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_BarcodeRuleMain_Remark");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
        });

        modelBuilder.Entity<BasicBarcodeRuleOdatum>(entity =>
        {
            entity.ToTable("Basic_BarcodeRuleOData");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Ofield)
                .HasMaxLength(50)
                .HasColumnName("OField");
            entity.Property(e => e.OfieldDesc)
                .HasMaxLength(50)
                .HasColumnName("OFieldDesc");
            entity.Property(e => e.Otable)
                .HasMaxLength(50)
                .HasColumnName("OTable");
            entity.Property(e => e.OtableDesc)
                .HasMaxLength(50)
                .HasColumnName("OTableDesc");
        });

        modelBuilder.Entity<BasicBarcodeRuleSub>(entity =>
        {
            entity.ToTable("Basic_BarcodeRuleSub", tb => tb.HasComment("条码规则子表"));

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasComment("Id");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_BarcodeRuleSub_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.FieldName).HasComment("顺序");
            entity.Property(e => e.FieldType).HasComment("字段类型");
            entity.Property(e => e.Formate)
                .HasMaxLength(50)
                .HasComment("日期时间格式化");
            entity.Property(e => e.FromField)
                .HasMaxLength(50)
                .HasComment("OData字段");
            entity.Property(e => e.FromTable)
                .HasMaxLength(50)
                .HasComment("OData表");
            entity.Property(e => e.IfserialNumber)
                .HasComment("是否参与流水")
                .HasColumnName("IFSerialNumber");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_BarcodeRuleSub_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Length).HasComment("长度");
            entity.Property(e => e.MainId).HasComment("条码规则主表ID");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_BarcodeRuleSub_Remark");
            entity.Property(e => e.Status).HasComment("单据状态");
        });

        modelBuilder.Entity<BasicBillType>(entity =>
        {
            entity.ToTable("Basic_BillType", tb => tb.HasComment("单据类型表"));

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("单据编码")
                .HasDefaultValue("", "DF_Basic_BillType_Code");
            entity.Property(e => e.CodeLen).HasComment("流水号长度");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_BillType_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.DateType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValue("yyyyMMdd", "DF_Basic_BillType_DateType");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_BillType_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasComment("单据名称")
                .HasDefaultValue("", "DF_Basic_BillType_Name");
            entity.Property(e => e.Profix)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasComment("内容")
                .HasDefaultValue("", "DF_Basic_BillType_Profix");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_BillType_Remark");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
        });

        modelBuilder.Entity<BasicBillTypeClassify>(entity =>
        {
            entity.ToTable("Basic_BillTypeClassify", tb => tb.HasComment("阶段类型表"));

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BillTypeId).HasComment("单据类型Id");
            entity.Property(e => e.CheckPacking).HasComment("是否装箱");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("类型编码")
                .HasDefaultValue("", "DF_Basic_BillTypeClassify_Code");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_BillTypeClassify_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_BillTypeClassify_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .HasComment("类型名称")
                .HasDefaultValue("", "DF_Basic_BillTypeClassify_Name");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_BillTypeClassify_Remark");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
        });

        modelBuilder.Entity<BasicBillTypeExportCol>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Basic_BillTypeExportCol");

            entity.Property(e => e.BillTypeId).HasComment("单据类型");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_BillTypeExportCol_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.Field)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("模板编码")
                .HasDefaultValue("", "DF_Table_1_Code");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_BillTypeExportCol_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasComment("模板名称")
                .HasDefaultValue("", "DF_Basic_BillTypeExportCol_Name");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_BillTypeExportCol_Remark");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
        });

        modelBuilder.Entity<BasicBillTypeFlowTemp>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Basic_BillTypeFlowTemp");

            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())", "DF_Basic_BillTypeFlowTemp_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateDate)
                .HasDefaultValueSql("(getdate())", "DF_Basic_BillTypeFlowTemp_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_BillTypeFlowTemp_Remark");
        });

        modelBuilder.Entity<BasicBillTypeImportCol>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Basic_BillTypeImportCol");

            entity.Property(e => e.BillTypeId).HasComment("单据类型");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_BillTypeImportCol_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.DataType)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("数据类型");
            entity.Property(e => e.Field)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("模板编码")
                .HasDefaultValue("", "DF_Basic_BillTypeImportCol_Field");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_BillTypeImportCol_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Length).HasComment("长度");
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasComment("模板名称")
                .HasDefaultValue("", "DF_Basic_BillTypeImportCol_Name");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_BillTypeImportCol_Remark");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
        });

        modelBuilder.Entity<BasicBillTypePrintTemplate>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Basic_BillTypePrintTemplate");

            entity.Property(e => e.BillTypeClassifyId).HasComment("单据类型");
            entity.Property(e => e.BillTypeId).HasComment("单据类型");
            entity.Property(e => e.Code)
                .HasMaxLength(200)
                .HasComment("模板编码")
                .HasDefaultValue("", "DF_Basic_BillTypePrintTemplate_Code");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_BillTypePrintTemplate_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.DataRowCount).HasDefaultValue(1, "DF_Basic_BillTypePrintTemplate_DataRowCount");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_BillTypePrintTemplate_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .HasComment("模板名称")
                .HasDefaultValue("", "DF_Basic_BillTypePrintTemplate_Name");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_BillTypePrintTemplate_Remark");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
            entity.Property(e => e.Template)
                .HasMaxLength(150)
                .HasComment("打印模板")
                .HasDefaultValue("", "DF_Basic_BillTypePrintTemplate_Template");
        });

        modelBuilder.Entity<BasicBillTypeWareHouse>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Basic_BillTypeWareHouse");

            entity.Property(e => e.BillTypeClassifyId).HasComment("类型ID");
            entity.Property(e => e.BillTypeId).HasComment("单据类型");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())", "DF_Basic_BillTypeWareHouse_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateDate)
                .HasDefaultValueSql("(getdate())", "DF_Basic_BillTypeWareHouse_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_BillTypeWareHouse_Remark");
            entity.Property(e => e.WareHouseId).HasComment("仓库ID");
        });

        modelBuilder.Entity<BasicCalendar>(entity =>
        {
            entity.ToTable("Basic_Calendar");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreateDate).HasComment("创建时间");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.DeptId).HasComment("部门id");
            entity.Property(e => e.LastUpdateDate).HasComment("最后修改时间");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人");
            entity.Property(e => e.Remark)
                .HasMaxLength(255)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_Calendar_Remark");
            entity.Property(e => e.SignDate).HasComment("日期");
            entity.Property(e => e.SignType).HasComment("0:工作日1:休息日");
            entity.Property(e => e.Status).HasComment("启用标识");
        });

        modelBuilder.Entity<BasicChallengeMain>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Basic_ChallengeMain");

            entity.Property(e => e.BarCode)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_ChallengeMain_BarCode");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())", "DF_Basic_ChallengeMain_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasColumnName("CreateUserID");
            entity.Property(e => e.HworkCenterId).HasColumnName("HWorkCenterID");
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.MaterialId).HasColumnName("MaterialID");
            entity.Property(e => e.ProcId).HasColumnName("ProcID");
            entity.Property(e => e.Qualified).HasComment("是否合格（0：合格，1：不合格");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_ChallengeMain_Remark");
            entity.Property(e => e.Status).HasComment("是否启用（0：启用，1：禁用");
        });

        modelBuilder.Entity<BasicChallengeSub>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Basic_ChallengeSub");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.MainId).HasColumnName("MainID");
            entity.Property(e => e.MaxValue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.MinValue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_ChallengeSub_Remark");
            entity.Property(e => e.Resourceid).HasDefaultValue(0L, "DF_Basic_ChallengeSub_Resourceid");
            entity.Property(e => e.StdValue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Type).HasComment("是否合格（0：合格，1：不合格");
        });

        modelBuilder.Entity<BasicChangeBarcode>(entity =>
        {
            entity.HasKey(e => e.Id).HasFillFactor(85);

            entity.ToTable("Basic_ChangeBarcode");

            entity.Property(e => e.BarCode)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Czybm).HasMaxLength(50);
            entity.Property(e => e.DateTime)
                .HasDefaultValueSql("(getdate())", "DF__Sc_Replac__HDat")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<BasicClass>(entity =>
        {
            entity.ToTable("Basic_Class");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasComment("主键Id");
            entity.Property(e => e.Begintime)
                .HasComment("上班时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_Class_Begintime");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("班次编码")
                .HasDefaultValue("", "DF_Basic_Class_Code");
            entity.Property(e => e.Endtime)
                .HasComment("下班时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_Class_Endtime");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("班次名称")
                .HasDefaultValue("", "DF_Basic_Class_Name");
            entity.Property(e => e.Remark)
                .HasMaxLength(255)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_Class_Remark");
            entity.Property(e => e.Status)
                .HasComment("启用标识")
                .HasDefaultValue(0, "DF_Basic_Class_Status");
        });

        modelBuilder.Entity<BasicClassMain>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Basic_ClassMain");

            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("班制编码");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.Id).HasComment("主键Id");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("班制描述");
            entity.Property(e => e.Remark)
                .HasMaxLength(255)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_ClassMain_Remark");
            entity.Property(e => e.Status).HasComment("启用标识");
        });

        modelBuilder.Entity<BasicClassRest>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Basic_ClassRest");

            entity.Property(e => e.BeginTime).HasDefaultValueSql("('')", "DF_Basic_ClassRest_BeginTime");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.EndTime).HasDefaultValueSql("('')", "DF_Basic_ClassRest_EndTime");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人");
            entity.Property(e => e.Remark)
                .HasMaxLength(255)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_ClassRest_Remark");
            entity.Property(e => e.Status).HasComment("启用标识");
        });

        modelBuilder.Entity<BasicClassSub>(entity =>
        {
            entity.ToTable("Basic_ClassSub");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasComment("主键Id");
            entity.Property(e => e.AdvOnworkMins).HasComment("上班提前分钟数");
            entity.Property(e => e.Begintime)
                .HasMaxLength(50)
                .HasComment("上班时间");
            entity.Property(e => e.ClassNo).HasComment("班次顺序");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("班次编码");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.DelayOffworkMins).HasComment("下班延迟分钟数");
            entity.Property(e => e.Endtime)
                .HasMaxLength(50)
                .HasComment("下班时间");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人");
            entity.Property(e => e.MainId).HasComment("主表ID");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("班次名称");
            entity.Property(e => e.OffworkMins).HasComment("休息分钟数");
            entity.Property(e => e.OnworkMins).HasComment("上班分钟数");
            entity.Property(e => e.Remark)
                .HasMaxLength(255)
                .HasComment("备注");
            entity.Property(e => e.Status).HasComment("启用标识");
        });

        modelBuilder.Entity<BasicCustomer>(entity =>
        {
            entity.ToTable("Basic_Customer", tb => tb.HasComment("客户档案"));

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.Address)
                .HasMaxLength(255)
                .HasComment("地址")
                .HasDefaultValue("", "DF_Basic_Customer_Address");
            entity.Property(e => e.Bank)
                .HasMaxLength(100)
                .HasComment("银行")
                .HasDefaultValue("", "DF_Basic_Customer_Bank");
            entity.Property(e => e.BankAccount)
                .HasMaxLength(100)
                .HasComment("银行账户")
                .HasDefaultValue("", "DF_Basic_Customer_BankAccount");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("客户编码")
                .HasDefaultValue("", "DF_Basic_Customer_Code");
            entity.Property(e => e.Contacts)
                .HasMaxLength(50)
                .HasComment("联系人")
                .HasDefaultValue("", "DF_Basic_Customer_Contacts");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_Customer_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .HasComment("邮箱")
                .HasDefaultValue("", "DF_Basic_Customer_Email");
            entity.Property(e => e.Erpid)
                .HasComment("ERPID")
                .HasColumnName("ERPid");
            entity.Property(e => e.Fax)
                .HasMaxLength(50)
                .HasComment("传真")
                .HasDefaultValue("", "DF_Basic_Customer_Fax");
            entity.Property(e => e.InvoiceAddress)
                .HasMaxLength(100)
                .HasComment("发票地址")
                .HasDefaultValue("", "DF_Basic_Customer_InvoiceAddress");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_Customer_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("客户名称")
                .HasDefaultValue("", "DF_Basic_Customer_Name");
            entity.Property(e => e.Phone)
                .HasMaxLength(50)
                .HasComment("手机号码")
                .HasDefaultValue("", "DF_Basic_Customer_Phone");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_Customer_Remark");
            entity.Property(e => e.ShortName)
                .HasMaxLength(100)
                .HasComment("客户简称")
                .HasDefaultValue("", "DF_Basic_Customer_ShortName");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
            entity.Property(e => e.TaxCode)
                .HasMaxLength(100)
                .HasComment("税收代码")
                .HasDefaultValue("", "DF_Basic_Customer_TaxCode");
        });

        modelBuilder.Entity<BasicCustomerCode>(entity =>
        {
            entity.ToTable("Basic_CustomerCode");

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_CustomerCode_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.CustomerC)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_CustomerCode_Version1");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_CustomerCode_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_CustomerCode_Remark");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
            entity.Property(e => e.Version)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Table_1_BillCode_1");
        });

        modelBuilder.Entity<BasicCuttingCurrency>(entity =>
        {
            entity.ToTable("Basic_Cutting_Currency");

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_Cutting_Currency_CreateDate");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_Cutting_Currency_LastUpdateDate");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.MaterialId).HasComment("物料ID");
            entity.Property(e => e.MaxValue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.MinValue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ProcessId).HasComment("工序ID");
            entity.Property(e => e.Project)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Basic_Cutting_Currency_Project");
            entity.Property(e => e.Status).HasComment("单据状态");
            entity.Property(e => e.StdValue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Value).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<BasicCuttingParaLen>(entity =>
        {
            entity.ToTable("Basic_Cutting_Para_Len");

            entity.Property(e => e.Diameter).HasMaxLength(50);
            entity.Property(e => e.Value).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Value2).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.WireType).HasMaxLength(50);
        });

        modelBuilder.Entity<BasicDayReport>(entity =>
        {
            entity.HasKey(e => e.HinterId)
                .HasName("PK_Sc_DayReport")
                .HasFillFactor(85);

            entity.ToTable("Basic_DayReport");

            entity.Property(e => e.HinterId).HasColumnName("HInterID");
            entity.Property(e => e.HclassMainId).HasColumnName("HClassMainID");
            entity.Property(e => e.HclassSubId).HasColumnName("HClassSubID");
            entity.Property(e => e.Hdate)
                .HasColumnType("datetime")
                .HasColumnName("HDate");
            entity.Property(e => e.HdateTime)
                .HasDefaultValueSql("(getdate())", "DF_Sc_DayReport_HDateTime")
                .HasColumnType("datetime")
                .HasColumnName("HDateTime");
            entity.Property(e => e.Hmaker)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HMaker");
            entity.Property(e => e.HresourceId).HasColumnName("HResourceID");
            entity.Property(e => e.Hstaffs).HasColumnName("HStaffs");
            entity.Property(e => e.HstaffsAc).HasColumnName("HStaffs_Ac");
            entity.Property(e => e.Hstatus).HasColumnName("HStatus");
        });

        modelBuilder.Entity<BasicDayReportZz>(entity =>
        {
            entity.HasKey(e => e.HinterId);

            entity.ToTable("Basic_DayReport_Zz");

            entity.Property(e => e.HinterId).HasColumnName("HInterID");
            entity.Property(e => e.HbadRecord).HasColumnName("HBadRecord");
            entity.Property(e => e.HclassMainId).HasColumnName("HClassMainID");
            entity.Property(e => e.HclassSubId).HasColumnName("HClassSubID");
            entity.Property(e => e.Hdate)
                .HasColumnType("datetime")
                .HasColumnName("HDate");
            entity.Property(e => e.HdateTime)
                .HasDefaultValueSql("(getdate())", "DF_Basic_DayReport_Zz_HDateTime")
                .HasColumnType("datetime")
                .HasColumnName("HDateTime");
            entity.Property(e => e.Hmaker)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HMaker");
            entity.Property(e => e.Hnew).HasColumnName("hnew");
            entity.Property(e => e.Hovertime).HasColumnName("hovertime");
            entity.Property(e => e.Hovertimedate)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("hovertimedate");
            entity.Property(e => e.HqualifiedRecord).HasColumnName("HQualifiedRecord");
            entity.Property(e => e.HresourceId).HasColumnName("HResourceID");
            entity.Property(e => e.Hstaffs).HasColumnName("HStaffs");
            entity.Property(e => e.HstaffsAc).HasColumnName("HStaffs_Ac");
            entity.Property(e => e.Hstatus).HasColumnName("HStatus");
            entity.Property(e => e.Hsupport).HasColumnName("HSupport");
            entity.Property(e => e.HsupportOvertime).HasColumnName("HSupportOvertime");
            entity.Property(e => e.HsupportOvertimeDate)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HSupportOvertimeDate");
            entity.Property(e => e.HsupportSource)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("HSupportSource");
        });

        modelBuilder.Entity<BasicDefect>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Basic_Defect");

            entity.Property(e => e.Code).HasMaxLength(150);
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.Describe).HasMaxLength(150);
            entity.Property(e => e.LastUpdateDate).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(150);
            entity.Property(e => e.Remark).HasMaxLength(150);
        });

        modelBuilder.Entity<BasicDepartment>(entity =>
        {
            entity.HasKey(e => e.HitemId);

            entity.ToTable("Basic_Department");

            entity.HasIndex(e => e.Hnumber, "IX_Basic_Department").IsUnique();

            entity.HasIndex(e => e.Hname, "IX_Basic_Department_1").IsUnique();

            entity.Property(e => e.HitemId).HasColumnName("HItemID");
            entity.Property(e => e.HendFlag).HasColumnName("HEndFlag");
            entity.Property(e => e.Hlevel).HasColumnName("HLevel");
            entity.Property(e => e.Hname)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("HName");
            entity.Property(e => e.Hnumber)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("HNumber");
            entity.Property(e => e.HparentId).HasColumnName("HParentID");
            entity.Property(e => e.Hprincipal)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("HPrincipal");
            entity.Property(e => e.Hremark)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("HRemark");
            entity.Property(e => e.HstopFlag).HasColumnName("HStopFlag");
            entity.Property(e => e.Htelephone)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("HTelephone");

            entity.HasOne(d => d.Hparent).WithMany(p => p.InverseHparent)
                .HasForeignKey(d => d.HparentId)
                .HasConstraintName("FK_Basic_Department_Basic_Department");
        });

        modelBuilder.Entity<BasicDeptPara>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Basic_DeptPara");

            entity.Property(e => e.ClassId).HasComment("班制");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.DeptId).HasComment("部门");
            entity.Property(e => e.Id).HasComment("主键Id");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人");
            entity.Property(e => e.Remark)
                .HasMaxLength(255)
                .HasComment("备注");
            entity.Property(e => e.Status).HasComment("启用标识");
        });

        modelBuilder.Entity<BasicDriverPriority>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Basic_DriverPriority");
        });

        modelBuilder.Entity<BasicEmployee>(entity =>
        {
            entity.ToTable("Basic_Employee");

            entity.HasIndex(e => e.Code, "IX_Basic_Employee").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasComment("主键");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("人员编码")
                .HasDefaultValue("", "DF_Basic_Employee_Code");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_Employee_CreateDate");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.DeptId).HasComment("部门");
            entity.Property(e => e.EnterDate)
                .HasComment("入职日期")
                .HasDefaultValueSql("(getdate())", "DF_Basic_Employee_EnterDate");
            entity.Property(e => e.ErpId).HasComment("erpid");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_Employee_LastUpdateDate");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.LeaveDate)
                .HasDefaultValue(new DateTime(2050, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "DF__Basic_Emp__Leave__6209BAEA")
                .HasColumnType("datetime");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("人员名称")
                .HasDefaultValue("", "DF_Basic_Employee_Name");
            entity.Property(e => e.PhotoPath)
                .HasMaxLength(200)
                .HasComment("头像路径")
                .HasDefaultValue("", "DF_Basic_Employee_PhotoPath");
            entity.Property(e => e.Remark)
                .HasMaxLength(500)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_Employee_Remark");
            entity.Property(e => e.Sex).HasComment("性别");
            entity.Property(e => e.Skills)
                .HasMaxLength(1500)
                .HasComment("技能")
                .HasDefaultValue("", "DF_Basic_Employee_Skills");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
            entity.Property(e => e.WorkCenterId)
                .HasComment("工作中心ID")
                .HasColumnName("WorkCenterID");
        });

        modelBuilder.Entity<BasicEntity>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Basic_Entity");

            entity.Property(e => e.Code)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Description)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<BasicEquipment>(entity =>
        {
            entity.ToTable("Basic_Equipment", tb => tb.HasComment("计量单位"));

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("单位编码")
                .HasDefaultValue("", "DF_Basic_Equipment_Code");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_Equipment_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_Equipment_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("单位名称")
                .HasDefaultValue("", "DF_Basic_Equipment_Name");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_Equipment_Remark");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
        });

        modelBuilder.Entity<BasicFacilityRepairMain>(entity =>
        {
            entity.HasKey(e => e.HinterId);

            entity.ToTable("Basic_FacilityRepairMain");

            entity.Property(e => e.HinterId).HasColumnName("HInterID");
            entity.Property(e => e.Happoint)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HAppoint");
            entity.Property(e => e.HappointDate)
                .HasColumnType("datetime")
                .HasColumnName("HAppointDate");
            entity.Property(e => e.HbillDate)
                .HasColumnType("datetime")
                .HasColumnName("HBillDate");
            entity.Property(e => e.HbillNo)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("HBillNO");
            entity.Property(e => e.HfacilityId).HasColumnName("HFacilityID");
            entity.Property(e => e.Hmaker)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HMaker");
            entity.Property(e => e.HmakerDate)
                .HasColumnType("datetime")
                .HasColumnName("HMakerDate");
            entity.Property(e => e.HoperatorConfirm)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HOperatorConfirm");
            entity.Property(e => e.HoperatorConfirmDate)
                .HasColumnType("datetime")
                .HasColumnName("HOperatorConfirmDate");
            entity.Property(e => e.HqualityConfirm)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HQualityConfirm");
            entity.Property(e => e.HqualityConfirmDate)
                .HasColumnType("datetime")
                .HasColumnName("HQualityConfirmDate");
            entity.Property(e => e.Hreason)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("HReason");
            entity.Property(e => e.Hremark)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("HRemark");
            entity.Property(e => e.Hrepair)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HRepair");
            entity.Property(e => e.HrepairDate)
                .HasColumnType("datetime")
                .HasColumnName("HRepairDate");
            entity.Property(e => e.Hstatus).HasColumnName("HStatus");
        });

        modelBuilder.Entity<BasicFuseMain>(entity =>
        {
            entity.HasKey(e => e.Id).HasFillFactor(85);

            entity.ToTable("Basic_FuseMain");

            entity.Property(e => e.BillCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Basic_FuseMain_BillCode");
            entity.Property(e => e.Date)
                .HasDefaultValueSql("(getdate())", "DF_Basic_FuseMain_Date")
                .HasColumnType("datetime");
            entity.Property(e => e.Maker)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Basic_FuseMain_Maker");
            entity.Property(e => e.TypeQc).HasColumnName("TypeQC");
        });

        modelBuilder.Entity<BasicFuseSub>(entity =>
        {
            entity.HasKey(e => e.Id).HasFillFactor(85);

            entity.ToTable("Basic_FuseSub");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.MaxValue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.MinValue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Project)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Basic_FuseSub_Project");
            entity.Property(e => e.StdValue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TestValue)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Basic_FuseSub_TestValue");
            entity.Property(e => e.Value)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValueSql("((0))", "DF_Basic_FuseSub_Value");
        });

        modelBuilder.Entity<BasicInspectionItem>(entity =>
        {
            entity.ToTable("Basic_InspectionItem");

            entity.Property(e => e.Content)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_InspectionItem_Content");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_InspectionItem_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.DataType)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_InspectionItem_DataType");
            entity.Property(e => e.FacilityType)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_InspectionItem_FacilityType");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_InspectionItem_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Methods)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_InspectionItem_Methods");
            entity.Property(e => e.Qty).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Qty1).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_InspectionItem_Remark");
            entity.Property(e => e.Standard)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_InspectionItem_Standard");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
        });

        modelBuilder.Entity<BasicInspectionMain>(entity =>
        {
            entity.HasKey(e => e.HbillNo);

            entity.ToTable("Basic_InspectionMain");

            entity.Property(e => e.HbillNo)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("HBillNO");
            entity.Property(e => e.HbillDate)
                .HasColumnType("datetime")
                .HasColumnName("HBillDate");
            entity.Property(e => e.HfacilityId).HasColumnName("HFacilityID");
            entity.Property(e => e.HinterId)
                .ValueGeneratedOnAdd()
                .HasColumnName("HInterID");
            entity.Property(e => e.Hmaker)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HMaker");
            entity.Property(e => e.HmakerDate)
                .HasColumnType("datetime")
                .HasColumnName("HMakerDate");
            entity.Property(e => e.Hremark)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("HRemark");
        });

        modelBuilder.Entity<BasicInspectionResult>(entity =>
        {
            entity.HasKey(e => new { e.HinterId, e.HsubId }).HasFillFactor(85);

            entity.ToTable("Basic_InspectionResults");

            entity.Property(e => e.HinterId).HasColumnName("HInterID");
            entity.Property(e => e.HsubId).HasColumnName("HSubID");
            entity.Property(e => e.CheckDate)
                .HasDefaultValueSql("(getdate())", "DF_Basic_InspectionResults_CheckDate")
                .HasColumnType("datetime");
            entity.Property(e => e.Checker)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Basic_InspectionResults_Checker");
            entity.Property(e => e.CloseDate)
                .HasDefaultValueSql("(getdate())", "DF_Basic_InspectionResults_CloseDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CloseMan)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Basic_InspectionResults_CloseMan");
            entity.Property(e => e.Hbit).HasColumnName("HBit");
            entity.Property(e => e.Hdate)
                .HasDefaultValueSql("(getdate())", "DF_Basic_InspectionResults_HDate")
                .HasColumnType("datetime")
                .HasColumnName("HDate");
            entity.Property(e => e.HfacilityId).HasColumnName("HFacilityID");
            entity.Property(e => e.HinspectionItemId).HasColumnName("HInspectionItemID");
            entity.Property(e => e.Hrecord)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Basic_InspectionResults_HRecord")
                .HasColumnName("HRecord");
            entity.Property(e => e.Hresult)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Basic_InspectionResults_HResult")
                .HasColumnName("HResult");
            entity.Property(e => e.HtheTemplateMainId).HasColumnName("HTheTemplateMainID");
            entity.Property(e => e.HtheTemplateSubId).HasColumnName("HTheTemplateSubID");
            entity.Property(e => e.Maker)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Basic_InspectionResults_Maker");
        });

        modelBuilder.Entity<BasicInspectionSub>(entity =>
        {
            entity.HasKey(e => e.HinterId);

            entity.ToTable("Basic_InspectionSub");

            entity.Property(e => e.HinterId).HasColumnName("HInterID");
            entity.Property(e => e.HinspectionItemId).HasColumnName("HInspectionItemID");
            entity.Property(e => e.HmainId).HasColumnName("HMainID");
            entity.Property(e => e.Hqty)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HQty");
            entity.Property(e => e.Hremark)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("HRemark");
            entity.Property(e => e.HtheTemplateMainId).HasColumnName("HTheTemplateMainID");
            entity.Property(e => e.HtheTemplateSubId).HasColumnName("HTheTemplateSubID");
        });

        modelBuilder.Entity<BasicInvSort>(entity =>
        {
            entity.HasKey(e => e.HitemId);

            entity.ToTable("Basic_InvSort");

            entity.HasIndex(e => e.Hnumber, "IX_Basic_InvSort").IsUnique();

            entity.HasIndex(e => e.Hname, "IX_Basic_InvSort_1").IsUnique();

            entity.Property(e => e.HitemId).HasColumnName("HItemID");
            entity.Property(e => e.HendFlag).HasColumnName("HEndFlag");
            entity.Property(e => e.Hlevel).HasColumnName("HLevel");
            entity.Property(e => e.Hname)
                .HasMaxLength(30)
                .HasColumnName("HName");
            entity.Property(e => e.Hnumber)
                .HasMaxLength(20)
                .HasColumnName("HNumber");
            entity.Property(e => e.HparentId).HasColumnName("HParentID");
            entity.Property(e => e.Hremark)
                .HasMaxLength(1)
                .HasColumnName("HRemark");
            entity.Property(e => e.HstopFlag).HasColumnName("HStopFlag");
        });

        modelBuilder.Entity<BasicLineStockSetting>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Basic_LineStockSetting");

            entity.Property(e => e.AlterQty).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.EntityId).HasComment("工厂");
            entity.Property(e => e.Id).HasComment("主键");
            entity.Property(e => e.MaterialId)
                .HasMaxLength(50)
                .HasComment("料号");
            entity.Property(e => e.MaxQty)
                .HasComment("最大库存")
                .HasColumnType("decimal(18, 2)");
            entity.Property(e => e.MinQty)
                .HasComment("最小库存")
                .HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Whid)
                .HasMaxLength(50)
                .HasComment("仓库代码")
                .HasColumnName("WHId");
        });

        modelBuilder.Entity<BasicLowStockSetting>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Basic_LowStockSetting");

            entity.Property(e => e.SmallQty).HasColumnName("SmallQTY");
            entity.Property(e => e.Whid).HasColumnName("WHId");
        });

        modelBuilder.Entity<BasicMaterial>(entity =>
        {
            entity.ToTable("Basic_Material", tb => tb.HasComment("物料档案"));

            entity.HasIndex(e => e.Code, "UQ_Material_Code").IsUnique();

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.AuxUnitId).HasComment("辅助单位ID");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("物料编码")
                .HasDefaultValue("", "DF_Basic_Material_Code");
            entity.Property(e => e.ComponentsId).HasColumnName("ComponentsID");
            entity.Property(e => e.CostPrice).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_Material_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.CustomerId)
                .HasDefaultValue(0L)
                .HasComment("客户Id");
            entity.Property(e => e.DrawingNo)
                .HasMaxLength(150)
                .HasComment("图号")
                .HasDefaultValue("", "DF_Basic_Material_DrawingNo");
            entity.Property(e => e.EntrustFlag).HasComment("是否委外生产(0否,1是)");
            entity.Property(e => e.Erpid)
                .HasComment("ERPid")
                .HasColumnName("ERPid");
            entity.Property(e => e.HcurName).HasColumnName("HCurName");
            entity.Property(e => e.HcusName)
                .HasMaxLength(150)
                .HasColumnName("HCusName");
            entity.Property(e => e.HinvsortId).HasColumnName("HInvsortID");
            entity.Property(e => e.HitemType)
                .HasMaxLength(20)
                .HasColumnName("HItemType");
            entity.Property(e => e.HstopFlag).HasColumnName("HStopFlag");
            entity.Property(e => e.Hwhposition)
                .HasMaxLength(150)
                .HasColumnName("HWHPosition");
            entity.Property(e => e.Iqcflag)
                .HasComment("是否来料检验(0否,1是)")
                .HasColumnName("IQCFlag");
            entity.Property(e => e.LastProDate).HasColumnType("datetime");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_Material_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.LearPcr).HasColumnName("LearPCR");
            entity.Property(e => e.MaterialTypeId).HasComment("物料分类ID");
            entity.Property(e => e.MaxPrice).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.MaxSafeStock)
                .HasComment("最高安全库存")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.MinPackage)
                .HasComment("最小包装量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.MinPrice).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.MinSafeStock)
                .HasComment("最低安全库存")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Model)
                .HasMaxLength(150)
                .HasComment("型号")
                .HasDefaultValue("", "DF_Basic_Material_Model");
            entity.Property(e => e.Moq).HasColumnName("MOQ");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasComment("物料名称")
                .HasDefaultValue("", "DF_Basic_Material_Name");
            entity.Property(e => e.ProductionFlag).HasComment("是否生产(0否,1是)");
            entity.Property(e => e.ProductionType)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_Material_ProductionType");
            entity.Property(e => e.PurchaseFlag).HasComment("是否外购(0否,1是)");
            entity.Property(e => e.QadUpload).HasColumnName("QAD_Upload");
            entity.Property(e => e.Qty2Kg)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("Qty2KG");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_Material_Remark");
            entity.Property(e => e.Remark1)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_Material_Remark1_1");
            entity.Property(e => e.Remark2)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_Material_Remark2_1");
            entity.Property(e => e.Remark3)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_Material_Remark3_1");
            entity.Property(e => e.Remark4)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_Material_Remark31");
            entity.Property(e => e.SafeStock).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.SalePrice).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.SizeHeight)
                .HasComment("高")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.SizeLength)
                .HasComment("长")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.SizeWidth)
                .HasComment("宽")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Smcpcr).HasColumnName("SMCPCR");
            entity.Property(e => e.Specs)
                .HasMaxLength(150)
                .HasComment("规格")
                .HasDefaultValue("", "DF_Basic_Material_Specs");
            entity.Property(e => e.SplitFlag).HasComment("是否条码拆分(0否,1是)");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
            entity.Property(e => e.StopDateTime).HasColumnType("datetime");
            entity.Property(e => e.SyncFlag).HasComment("是否ERP同步(0否,1是)");
            entity.Property(e => e.TemplateMainId).HasComment("检验模板Id");
            entity.Property(e => e.UnitId).HasComment("单位ID");
            entity.Property(e => e.UnitRelation)
                .HasComment("主副换算")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Validity).HasComment("有效期");
            entity.Property(e => e.Version)
                .HasMaxLength(150)
                .HasComment("版本")
                .HasDefaultValueSql("((0))", "DF_Basic_Material_Version");
            entity.Property(e => e.VersionId1).HasColumnName("VersionID1");
        });

        modelBuilder.Entity<BasicMaterialAttached>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Basic_Ma__3214EC07E6DD980A");

            entity.ToTable("Basic_MaterialAttached", tb => tb.HasComment("物料附加表"));

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Ck)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF__Basic_Materi__CK__67A0090F")
                .HasColumnName("CK");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF__Basic_Mat__Creat__721D9782")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.Describe)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF__Basic_Mat__Descr__6C64BE2C");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF__Basic_Mat__LastU__7405DFF4")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Marea).HasColumnName("MArea");
            entity.Property(e => e.MaxUnpacking).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.MinUnpacking).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.PackType)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF__Basic_Mat__PackT__6A7C75BA");
            entity.Property(e => e.PackageQty).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF__Basic_Mat__Remar__6F412AD7");
            entity.Property(e => e.Remind)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF__Basic_Mat__Remin__64C39C64");
            entity.Property(e => e.SinglePackWeight)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF__Basic_Mat__Singl__6B7099F3");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
        });

        modelBuilder.Entity<BasicMaterialBillTypeClassify>(entity =>
        {
            entity.ToTable("Basic_MaterialBillTypeClassify", tb => tb.HasComment("采购订单物料是否自动释放"));

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.BillTypeClassifyId).HasComment("订单类型");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_MaterialBillTypeClassify_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_MaterialBillTypeClassify_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.MaterialId).HasComment("物料ID");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
        });

        modelBuilder.Entity<BasicMaterialCustomer>(entity =>
        {
            entity.ToTable("Basic_MaterialCustomer", tb => tb.HasComment("物料关联对应客户"));

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.BarcodeRuleId).HasComment("条码规则");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_MaterialCustomer_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.CustomerCode)
                .HasMaxLength(150)
                .HasComment("客户物料编码")
                .HasDefaultValue("", "DF_Basic_MaterialCustomer_CustomerCode");
            entity.Property(e => e.CustomerId).HasComment("客户ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_MaterialCustomer_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.MaterialId).HasComment("物料ID");
            entity.Property(e => e.MinPackage)
                .HasComment("最小包装")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
            entity.Property(e => e.Template)
                .HasMaxLength(150)
                .HasComment("打印模板")
                .HasDefaultValue("", "DF_Basic_MaterialCustomer_Template");
        });

        modelBuilder.Entity<BasicMaterialCustomerMain>(entity =>
        {
            entity.ToTable("Basic_MaterialCustomerMain");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BillTypeId).HasDefaultValueSql("('')", "DF_Basic_MaterialCustomerMain_BillTypeId");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_MaterialCustomerMain_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.CustomerId).HasComment("客户ID");
            entity.Property(e => e.CustomerMaterialCode)
                .HasMaxLength(150)
                .HasComment("供应商物料编码")
                .HasDefaultValue("", "DF_Basic_MaterialCustomerMain_CustomerMaterialCode");
            entity.Property(e => e.DeliveryCycle).HasComment("配送周期");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后更新时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_MaterialCustomerMain_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后更新人");
            entity.Property(e => e.MaterialId).HasComment("物料ID");
            entity.Property(e => e.Mfg)
                .HasMaxLength(150)
                .HasComment("生产原厂")
                .HasDefaultValue("", "DF_Basic_MaterialCustomerMain_MFG")
                .HasColumnName("MFG");
            entity.Property(e => e.Msd)
                .HasMaxLength(150)
                .HasComment("湿敏等级")
                .HasDefaultValue("", "DF_Basic_MaterialCustomerMain_MSD")
                .HasColumnName("MSD");
            entity.Property(e => e.PackAppendix)
                .HasComment("包装附件")
                .HasDefaultValue("", "DF_Basic_MaterialCustomerMain_PackAppendix");
            entity.Property(e => e.Status).HasComment("状态");
        });

        modelBuilder.Entity<BasicMaterialCustomerSub>(entity =>
        {
            entity.ToTable("Basic_MaterialCustomerSub");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BarcodeRuleId).HasComment("条码规则");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_MaterialCustomerSub_CreateDate");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.Explain)
                .HasMaxLength(150)
                .HasComment("说明")
                .HasDefaultValue("", "DF_Basic_MaterialCustomerSub_Explain_1");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后更新时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_MaterialCustomerSub_LastUpdateDate");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后更新人");
            entity.Property(e => e.Level).HasComment("层级");
            entity.Property(e => e.MainId).HasComment("主表ID");
            entity.Property(e => e.MinPackage)
                .HasComment("最小包装")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.PackInfo)
                .HasMaxLength(150)
                .HasComment("包装方式")
                .HasDefaultValue("", "DF_Basic_MaterialCustomerSub_PackInfo");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_MaterialCustomerSub_Explain");
            entity.Property(e => e.SizeHeight)
                .HasComment("高")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.SizeLength)
                .HasComment("长")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.SizeWidth)
                .HasComment("宽")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.StockUpFlag).HasDefaultValue(1, "DF_Basic_MaterialCustomerSub_StockUpFlag");
            entity.Property(e => e.Template)
                .HasMaxLength(150)
                .HasComment("标签类型")
                .HasDefaultValue("", "DF_Basic_MaterialCustomerSub_Template");
            entity.Property(e => e.UnitId).HasComment("单位");
        });

        modelBuilder.Entity<BasicMaterialPrintTemplate>(entity =>
        {
            entity.ToTable("Basic_MaterialPrintTemplate", tb => tb.HasComment("物料关联打印模板"));

            entity.HasIndex(e => e.MaterialId, "UQ_MaterialPrintTemplate_MaterialId").IsUnique();

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_MaterialPrintTemplate_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.Explain)
                .HasMaxLength(150)
                .HasComment("说明")
                .HasDefaultValue("", "DF_Basic_MaterialPrintTemplate_Explain");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_MaterialPrintTemplate_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Level).HasComment("优先号");
            entity.Property(e => e.MaterialId).HasComment("物料ID");
            entity.Property(e => e.MinPackage)
                .HasComment("标准数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
            entity.Property(e => e.StockUpFlag).HasDefaultValue(1, "DF_Basic_MaterialPrintTemplate_StockUpFlag");
            entity.Property(e => e.Template)
                .HasMaxLength(150)
                .HasComment("打印模板")
                .HasDefaultValue("", "DF_Basic_MaterialPrintTemplate_Template");
            entity.Property(e => e.UnitId).HasComment("单位ID");
        });

        modelBuilder.Entity<BasicMaterialProject>(entity =>
        {
            entity.ToTable("Basic_MaterialProject", tb => tb.HasComment("物料关联对应项目"));

            entity.HasIndex(e => new { e.MaterialId, e.ProjectId }, "NonClusteredIndex-20230221-210113").IsUnique();

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_MaterialProject_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_MaterialProject_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.MaterialId).HasComment("物料ID");
            entity.Property(e => e.ProjectId).HasComment("项目id");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
        });

        modelBuilder.Entity<BasicMaterialQctemplate>(entity =>
        {
            entity.ToTable("Basic_MaterialQCTemplate");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_MaterialQCTemplate_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后更新时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_MaterialQCTemplate_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后更新人ID");
            entity.Property(e => e.MaterialId).HasComment("物料ID");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_MaterialQCTemplate_Remark");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.TemplateId).HasComment("模板ID");
            entity.Property(e => e.Type)
                .HasMaxLength(150)
                .HasComment("类型（0 来料检验模板）")
                .HasDefaultValue("", "DF_Basic_MaterialQCTemplate_Type");
        });

        modelBuilder.Entity<BasicMaterialSupplier>(entity =>
        {
            entity.ToTable("Basic_MaterialSupplier", tb => tb.HasComment("物料关联对应供应商"));

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_MaterialSupplier_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.DeliveryCycle).HasComment("配送周期");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_MaterialSupplier_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.MaterialId).HasComment("物料ID");
            entity.Property(e => e.PackAppendix)
                .HasComment("包装附件")
                .HasDefaultValue("", "DF_Basic_MaterialSupplier_PackAppendix");
            entity.Property(e => e.PackInfo)
                .HasMaxLength(150)
                .HasComment("包装信息")
                .HasDefaultValue("", "DF_Basic_MaterialSupplier_PackInfo");
            entity.Property(e => e.SizeHeight)
                .HasComment("高")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.SizeLength)
                .HasComment("长")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.SizeWidth)
                .HasComment("宽")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
            entity.Property(e => e.SupplierId).HasComment("供应商ID");
            entity.Property(e => e.SupplierMaterialCode)
                .HasMaxLength(150)
                .HasComment("供应商物料代码")
                .HasDefaultValue("", "DF_Basic_MaterialSupplier_SupplierMaterialCode");
        });

        modelBuilder.Entity<BasicMaterialSupplierMain>(entity =>
        {
            entity.ToTable("Basic_MaterialSupplierMain");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BillTypeId).HasDefaultValueSql("('')", "DF_Basic_MaterialSupplierMain_BillTypeId");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_MaterialSupplierMain_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.DeliveryCycle).HasComment("配送周期");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后更新时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_MaterialSupplierMain_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后更新人");
            entity.Property(e => e.MaterialId).HasComment("物料ID");
            entity.Property(e => e.Mfg)
                .HasMaxLength(150)
                .HasComment("生产原厂")
                .HasDefaultValue("", "DF_Basic_MaterialSupplierMain_MFG")
                .HasColumnName("MFG");
            entity.Property(e => e.Msd)
                .HasMaxLength(150)
                .HasComment("湿敏等级")
                .HasDefaultValue("", "DF_Basic_MaterialSupplierMain_MSD")
                .HasColumnName("MSD");
            entity.Property(e => e.PackAppendix)
                .HasComment("包装附件")
                .HasDefaultValue("", "DF_Basic_MaterialSupplierMain_PackAppendix");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.SupplierId).HasComment("供应商ID");
            entity.Property(e => e.SupplierMaterialCode)
                .HasMaxLength(150)
                .HasComment("供应商物料编码")
                .HasDefaultValue("", "DF_Basic_MaterialSupplierMain_SupplierMaterialCode");
        });

        modelBuilder.Entity<BasicMaterialSupplierOut>(entity =>
        {
            entity.ToTable("Basic_MaterialSupplierOut");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Code)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_MaterialSupplierOut_Code");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())", "DF_Basic_MaterialSupplierOut_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateDate)
                .HasDefaultValueSql("(getdate())", "DF_Basic_MaterialSupplierOut_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_MaterialSupplierOut_Remark");
            entity.Property(e => e.Supplier)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_MaterialSupplierOut_Supplier");
        });

        modelBuilder.Entity<BasicMaterialSupplierSub>(entity =>
        {
            entity.ToTable("Basic_MaterialSupplierSub");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BarcodeRuleId).HasComment("条码规则");
            entity.Property(e => e.BoxWeight)
                .HasComment("箱重")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_MaterialSupplierSub_CreateDate");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.Explain)
                .HasMaxLength(150)
                .HasComment("说明")
                .HasDefaultValue("", "DF_Basic_MaterialSupplierSub_Explain_1");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后更新时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_MaterialSupplierSub_LastUpdateDate");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后更新人");
            entity.Property(e => e.Level).HasComment("层级");
            entity.Property(e => e.MainId).HasComment("主表ID");
            entity.Property(e => e.MinPackage)
                .HasComment("最小包装")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.PackInfo)
                .HasMaxLength(150)
                .HasComment("包装方式")
                .HasDefaultValue("", "DF_Basic_MaterialSupplierSub_PackInfo");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_MaterialSupplierSub_Explain");
            entity.Property(e => e.SizeHeight)
                .HasComment("高")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.SizeLength)
                .HasComment("长")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.SizeWidth)
                .HasComment("宽")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.StockUpFlag).HasDefaultValue(1, "DF_Basic_MaterialSupplierSub_StockUpFlag");
            entity.Property(e => e.SupportWeight)
                .HasComment("拖重")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Template)
                .HasMaxLength(150)
                .HasComment("标签类型")
                .HasDefaultValue("", "DF_Basic_MaterialSupplierSub_Template");
            entity.Property(e => e.UnitId).HasComment("单位");
        });

        modelBuilder.Entity<BasicMaterialType>(entity =>
        {
            entity.ToTable("Basic_MaterialType", tb => tb.HasComment("物料分类档案"));

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("分类编码")
                .HasDefaultValue("", "DF_Basic_MaterialType_Code");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_MaterialType_CreateDate");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_MaterialType_LastUpdateDate");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("分类名称")
                .HasDefaultValue("", "DF_Basic_MaterialType_Name");
            entity.Property(e => e.ParentId).HasComment("上级Id");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_MaterialType_Remark");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
        });

        modelBuilder.Entity<BasicMaterialUser>(entity =>
        {
            entity.ToTable("Basic_MaterialUser", tb => tb.HasComment("物料关联对应仓库"));

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_MaterialUser_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_MaterialUser_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.MaterialId).HasComment("物料ID");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
            entity.Property(e => e.UserId).HasComment("用户ID");
        });

        modelBuilder.Entity<BasicMaterialWare>(entity =>
        {
            entity.ToTable("Basic_MaterialWare", tb => tb.HasComment("物料关联对应仓库"));

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_MaterialWare_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_MaterialWare_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.MaterialId).HasComment("物料ID");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
            entity.Property(e => e.WareAreaId).HasComment("库位ID");
            entity.Property(e => e.WareHouseId).HasComment("仓库ID");
        });

        modelBuilder.Entity<BasicMaterialWareHouseInventory>(entity =>
        {
            entity.ToTable("Basic_MaterialWareHouseInventory");

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_MaterialWareHouseInventory_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_MaterialWareHouseInventory_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(150)
                .HasComment("物料ID")
                .HasDefaultValue("", "DF_Table_1_EmployeeId");
            entity.Property(e => e.MaximumInventory)
                .HasComment("最大库存")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.MinimumInventory)
                .HasComment("最下库存")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_MaterialWareHouseInventory_Remark");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
            entity.Property(e => e.WareHouseId).HasComment("仓库ID");
        });

        modelBuilder.Entity<BasicMaxnum>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Basic_Maxnum");

            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_Maxnum_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.KeyContent).HasMaxLength(100);
        });

        modelBuilder.Entity<BasicMoldUse>(entity =>
        {
            entity.ToTable("Basic_MoldUSE");

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_MoldUSE_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_MoldUSE_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.LowerDieQty).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.MoldId).HasComment("ID");
            entity.Property(e => e.PlanId).HasComment("ID");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_MoldUSE_Remark");
            entity.Property(e => e.ResourceId).HasComment("ID");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
            entity.Property(e => e.UpperMoldQty).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.UseQty).HasColumnType("decimal(18, 6)");
        });

        modelBuilder.Entity<BasicNewEmployee>(entity =>
        {
            entity.ToTable("Basic_NewEmployee");

            entity.Property(e => e.Coefficient).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.End).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Start).HasColumnType("decimal(18, 6)");
        });

        modelBuilder.Entity<BasicOtherTpye>(entity =>
        {
            entity.ToTable("Basic_OtherTpye", tb => tb.HasComment("事务档案"));

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasComment("ID");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("事务编码")
                .HasDefaultValue("", "DF_Basic_OtherTpye_Code");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_OtherTpye_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_OtherTpye_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("事务名称")
                .HasDefaultValue("", "DF_Basic_OtherTpye_Name");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_OtherTpye_Remark");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
        });

        modelBuilder.Entity<BasicParameterMain>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Basic_ParameterMain");

            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())", "DF_Basic_ParameterMain_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasDefaultValue(0L, "DF_Basic_ParameterMain_CreateUserID")
                .HasColumnName("CreateUserID");
            entity.Property(e => e.HworkCenterId)
                .HasDefaultValue(0L, "DF_Basic_ParameterMain_HWorkCenterID")
                .HasColumnName("HWorkCenterID");
            entity.Property(e => e.Id)
                .HasDefaultValue(0L, "DF_Basic_ParameterMain_ID")
                .HasColumnName("ID");
            entity.Property(e => e.MaterialId)
                .HasDefaultValue(0L, "DF_Basic_ParameterMain_MaterialID")
                .HasColumnName("MaterialID");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_ParameterMain_Remark");
            entity.Property(e => e.Status)
                .HasComment("是否启用（0：启用，1：禁用")
                .HasDefaultValue(0, "DF_Basic_ParameterMain_Status");
        });

        modelBuilder.Entity<BasicParameterSub>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Basic_ParameterSub");

            entity.Property(e => e.AcquisitionId).HasDefaultValue(0L, "DF_Basic_ParameterSub_AcquisitionId");
            entity.Property(e => e.Id)
                .HasDefaultValue(0L, "DF_Basic_ParameterSub_ID")
                .HasColumnName("ID");
            entity.Property(e => e.MainId)
                .HasDefaultValue(0L, "DF_Basic_ParameterSub_MainID")
                .HasColumnName("MainID");
            entity.Property(e => e.MaxValue)
                .HasDefaultValue(0m, "DF_Basic_ParameterSub_MaxValue")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.MinValue)
                .HasDefaultValue(0m, "DF_Basic_ParameterSub_MinValue")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.ProcId)
                .HasDefaultValue(0L, "DF_Basic_ParameterSub_ProcID")
                .HasColumnName("ProcID");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_ParameterSub_Remark");
            entity.Property(e => e.Resourceid).HasDefaultValue(0L, "DF_Basic_ParameterSub_Resourceid");
            entity.Property(e => e.StdValue)
                .HasDefaultValue(0m, "DF_Basic_ParameterSub_StdValue")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Type)
                .HasComment("类型（0：数值，1：是否）")
                .HasDefaultValue(0, "DF_Basic_ParameterSub_Type");
        });

        modelBuilder.Entity<BasicPlanWorkingHoursLineLength>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Production_JHPlanWorkingHoursSub");

            entity.ToTable("Basic_PlanWorkingHoursLineLength");

            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())", "DF_Production_JHPlanWorkingHoursSub_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateDate)
                .HasDefaultValueSql("(getdate())", "DF_Production_JHPlanWorkingHoursSub_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LineLengthMax)
                .HasComment("根数")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.LineLengthMin)
                .HasComment("根数")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Production_JHPlanWorkingHoursSub_Remark");
            entity.Property(e => e.WorkingHours)
                .HasComment("工时")
                .HasColumnType("decimal(18, 6)");
        });

        modelBuilder.Entity<BasicPlanWorkingHoursNumber>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Production_SYPlanWorkingHoursCGSub");

            entity.ToTable("Basic_PlanWorkingHoursNumber");

            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())", "DF_Production_SYPlanWorkingHoursCGSub_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateDate)
                .HasDefaultValueSql("(getdate())", "DF_Production_SYPlanWorkingHoursCGSub_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.PiercingTime).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Production_SYPlanWorkingHoursCGSub_Remark");
            entity.Property(e => e.WorkingHours).HasColumnType("decimal(18, 6)");
        });

        modelBuilder.Entity<BasicPlanWorkingHoursWireDiameter>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Production_SYPlanWorkingHoursRSSub");

            entity.ToTable("Basic_PlanWorkingHoursWireDiameter");

            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())", "DF_Production_SYPlanWorkingHoursRSSub_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateDate)
                .HasDefaultValueSql("(getdate())", "DF_Production_SYPlanWorkingHoursRSSub_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LineDiameterRangeMax)
                .HasComment("线径范围")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.LineDiameterRangeMin)
                .HasComment("线径范围")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Production_SYPlanWorkingHoursRSSub_Remark");
            entity.Property(e => e.WorkingHours)
                .HasComment("工时")
                .HasColumnType("decimal(18, 6)");
        });

        modelBuilder.Entity<BasicPlc>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Basic_Plc");

            entity.Property(e => e.Code)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_Plc_code")
                .HasColumnName("code");
            entity.Property(e => e.ConnectDate)
                .HasDefaultValueSql("(getdate())", "DF_Basic_Plc_ConnectDate")
                .HasColumnType("datetime");
            entity.Property(e => e.Hkey)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_Plc_Hkey");
            entity.Property(e => e.Hstartkey)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_Plc_HStartkey")
                .HasColumnName("HStartkey");
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_Plc_name")
                .HasColumnName("name");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_Plc_Remark");
            entity.Property(e => e.Type).HasColumnName("type");
            entity.Property(e => e.WorkCenterId).HasColumnName("WorkCenterID");
        });

        modelBuilder.Entity<BasicPlcsub>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Basic_Plcsub");

            entity.Property(e => e.AcquisitionId).HasColumnName("AcquisitionID");
            entity.Property(e => e.Hkey)
                .HasMaxLength(150)
                .HasColumnName("HKEY");
            entity.Property(e => e.HlastUpdateDate)
                .HasDefaultValueSql("(getdate())", "DF_Basic_Plcsub_HLastUpdateDate")
                .HasColumnType("datetime")
                .HasColumnName("HLastUpdateDate");
            entity.Property(e => e.Hvalue)
                .HasMaxLength(150)
                .HasDefaultValueSql("((0))", "DF_Basic_Plcsub_HValue")
                .HasColumnName("HValue");
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.MainId).HasColumnName("MainID");
        });

        modelBuilder.Entity<BasicPosition>(entity =>
        {
            entity.ToTable("Basic_Position");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("单据编码")
                .HasDefaultValue("", "DF_Basic_Position_Code");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_Position_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_Position_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .HasComment("单据名称")
                .HasDefaultValue("", "DF_Basic_Position_Name");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_Position_Remark");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
        });

        modelBuilder.Entity<BasicPositioning>(entity =>
        {
            entity.ToTable("Basic_Positioning");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.MaterialId).HasComment("物料号");
            entity.Property(e => e.ProductMaterialId).HasComment("成品物料号");
            entity.Property(e => e.Whid)
                .HasComment("仓库ID")
                .HasColumnName("WHId");
            entity.Property(e => e.WhlocationId)
                .HasComment("库位ID")
                .HasColumnName("WHLocationId");
        });

        modelBuilder.Entity<BasicProcess>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Basic_Process");

            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("工序编码")
                .HasDefaultValue("", "DF_Basic_Process_Code");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_Process_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_Process_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("工序名称")
                .HasDefaultValue("", "DF_Basic_Process_Name");
            entity.Property(e => e.Remark)
                .HasMaxLength(500)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_Process_Remark");
            entity.Property(e => e.Status).HasComment("停用标识");
        });

        modelBuilder.Entity<BasicProcessAction>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Basic_ProcessAction");

            entity.Property(e => e.ActionCode)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Basic_ProcessAction_ActionCode");
            entity.Property(e => e.ActionName)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Basic_ProcessAction_ActionName");
        });

        modelBuilder.Entity<BasicProductIdTrolley>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_APP_ProductID_Trolley");

            entity.ToTable("Basic_ProductID_Trolley");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.HourQty)
                .HasMaxLength(50)
                .HasComment("每小时需求数量")
                .HasColumnName("Hour_QTY");
            entity.Property(e => e.ProductId)
                .HasComment("产品料号")
                .HasColumnName("ProductID");
            entity.Property(e => e.Specs).HasComment("台车规格");
        });

        modelBuilder.Entity<BasicProductionRhythm>(entity =>
        {
            entity.ToTable("Basic_ProductionRhythm");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasComment("主键");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasColumnType("datetime");
            entity.Property(e => e.EntityId).HasComment("工厂");
            entity.Property(e => e.HourYield)
                .HasComment("每小时产出")
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Hour_Yield");
            entity.Property(e => e.LineId)
                .HasComment("产线名")
                .HasColumnName("LineID");
            entity.Property(e => e.ProductId)
                .HasMaxLength(50)
                .HasComment("产品料号")
                .HasColumnName("ProductID");
            entity.Property(e => e.UserId)
                .HasMaxLength(20)
                .HasComment("创建人员")
                .HasColumnName("UserID");
        });

        modelBuilder.Entity<BasicProductionTemplateMain>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Basic_ProductionTemplateMain");

            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())", "DF_Basic_ProductionTemplateMain_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasDefaultValue(0L, "DF_Basic_ProductionTemplateMain_CreateUserID")
                .HasColumnName("CreateUserID");
            entity.Property(e => e.Earlywarning).HasDefaultValue(0, "DF_Basic_ProductionTemplateMain_Earlywarning");
            entity.Property(e => e.Id)
                .HasDefaultValue(0L, "DF_Basic_ProductionTemplateMain_ID")
                .HasColumnName("ID");
            entity.Property(e => e.Interval).HasDefaultValue(0, "DF_Basic_ProductionTemplateMain_Interval");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_ProductionTemplateMain_Remark");
            entity.Property(e => e.Status).HasDefaultValue(0, "DF_Basic_ProductionTemplateMain_Status");
            entity.Property(e => e.WorkCenterId)
                .HasDefaultValue(0L, "DF_Basic_ProductionTemplateMain_WorkCenterID")
                .HasColumnName("WorkCenterID");
        });

        modelBuilder.Entity<BasicProductionTemplateSub>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Basic_ProductionTemplateSub");

            entity.Property(e => e.AcquisitionId).HasDefaultValue(0L, "DF_Basic_ProductionTemplateSub_AcquisitionId");
            entity.Property(e => e.Id)
                .HasDefaultValue(0L, "DF_Basic_ProductionTemplateSub_ID")
                .HasColumnName("ID");
            entity.Property(e => e.MainId)
                .HasDefaultValue(0L, "DF_Basic_ProductionTemplateSub_MainID")
                .HasColumnName("MainID");
            entity.Property(e => e.MaxValue)
                .HasDefaultValue(0m, "DF_Basic_ProductionTemplateSub_MaxValue")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.MinValue)
                .HasDefaultValue(0m, "DF_Basic_ProductionTemplateSub_MinValue")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.ProcId)
                .HasDefaultValue(0L, "DF_Basic_ProductionTemplateSub_ProcID")
                .HasColumnName("ProcID");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_ProductionTemplateSub_Remark");
            entity.Property(e => e.StdValue)
                .HasDefaultValue(0m, "DF_Basic_ProductionTemplateSub_StdValue")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Type).HasDefaultValue(0, "DF_Basic_ProductionTemplateSub_Type");
        });

        modelBuilder.Entity<BasicProject>(entity =>
        {
            entity.ToTable("Basic_Project");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("项目编码")
                .HasDefaultValue("", "DF_Basic_Project_Code");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_Project_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_Project_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasComment("项目名称")
                .HasDefaultValue("", "DF_Basic_Project_Name");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_Project_Remark");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
        });

        modelBuilder.Entity<BasicProportion>(entity =>
        {
            entity.ToTable("Basic_Proportion");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Proportion).HasComment("配送周期尾数比例");
            entity.Property(e => e.Type)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasComment("物料类型");
        });

        modelBuilder.Entity<BasicPublic>(entity =>
        {
            entity.HasKey(e => e.HitemId);

            entity.ToTable("Basic_Public");

            entity.Property(e => e.HitemId).HasColumnName("HItemID");
            entity.Property(e => e.Hcontent)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("HContent");
            entity.Property(e => e.Hstatus).HasColumnName("HStatus");
            entity.Property(e => e.Htype)
                .HasComment("1是支援来源")
                .HasColumnName("HType");
        });

        modelBuilder.Entity<BasicQchistory>(entity =>
        {
            entity.HasKey(e => e.Id)
                .HasName("PK_Sc_CuttingQCHistory")
                .HasFillFactor(85);

            entity.ToTable("Basic_QCHistory");

            entity.Property(e => e.CrimpHeightLeft)
                .HasComment("压接高度(左)")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.CrimpHeightRight)
                .HasComment("压接高度(右)")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.CrimpWidthLeft)
                .HasComment("压接宽度")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.CrimpWidthRight)
                .HasComment("压接宽度")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.CuttingLength)
                .HasComment("切割长度")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.GlueHeightLeft)
                .HasComment("包胶高度")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.GlueHeightRight)
                .HasComment("包胶高度")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.GlueWidthLeftLeft)
                .HasComment("包胶宽度")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.GlueWidthLeftRight)
                .HasComment("包胶宽度")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.InspectionDate).HasColumnType("datetime");
            entity.Property(e => e.InspectionType).HasComment("检验类型");
            entity.Property(e => e.InspectionUser)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.LeftTension1)
                .HasComment("左端拉力")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.LeftTension2)
                .HasComment("左端拉力")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.MouldLeft).HasComment("模具Id");
            entity.Property(e => e.MouldRight).HasComment("模具Id");
            entity.Property(e => e.PeelHeadLengthLeft)
                .HasComment("剥头长度")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.PeelHeadLengthRight)
                .HasComment("剥头长度")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.ProcessLeft).HasComment("左端工序");
            entity.Property(e => e.ProcessRight).HasComment("右端工序");
            entity.Property(e => e.WireCoreNumber)
                .HasComment("线芯股数")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.WireDiameter)
                .HasComment("电线外径")
                .HasColumnType("decimal(18, 6)");
        });

        modelBuilder.Entity<BasicQcsetting>(entity =>
        {
            entity.HasKey(e => e.HinterId);

            entity.ToTable("Basic_QCSettings");

            entity.Property(e => e.HinterId).HasColumnName("HInterID");
            entity.Property(e => e.Hqcnumber).HasColumnName("HQCNumber");
            entity.Property(e => e.Hqty).HasColumnName("HQty");
        });

        modelBuilder.Entity<BasicReason>(entity =>
        {
            entity.ToTable("Basic_Reason", tb => tb.HasComment("原因表"));

            entity.Property(e => e.Id).HasComment("原因ID");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasDefaultValue("")
                .HasComment("原因编码");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())")
                .HasComment("创建日期");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasDefaultValueSql("(getdate())")
                .HasComment("最后修改日期");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasDefaultValue("")
                .HasComment("原因名称");
            entity.Property(e => e.ParentId).HasComment("父件ID");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("")
                .HasComment("备注");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
            entity.Property(e => e.TypeId).HasComment("原因类型ID");
        });

        modelBuilder.Entity<BasicReasonType>(entity =>
        {
            entity.ToTable("Basic_ReasonType", tb => tb.HasComment("原因类型表"));

            entity.Property(e => e.Id).HasComment("原因类型ID");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasDefaultValue("")
                .HasComment("原因类型编码");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())")
                .HasComment("创建日期");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasDefaultValueSql("(getdate())")
                .HasComment("最后修改日期");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasDefaultValue("")
                .HasComment("原因类型名称");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("")
                .HasComment("备注");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
        });

        modelBuilder.Entity<BasicReasonZz>(entity =>
        {
            entity.ToTable("Basic_Reason_ZZ");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Code)
                .HasMaxLength(150)
                .HasComment("编码")
                .HasDefaultValue("", "DF_Basic_Reason_ZZ_Code");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_Reason_ZZ_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_Reason_ZZ_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasComment("名称")
                .HasDefaultValue("", "DF_Basic_Reason_ZZ_Name");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_Reason_ZZ_Remark");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
            entity.Property(e => e.Type)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Table_1_Type_1");
        });

        modelBuilder.Entity<BasicReplacePositionNumber>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Basic_ReplacePositionNumber");

            entity.Property(e => e.HinterId)
                .ValueGeneratedOnAdd()
                .HasColumnName("HInterID");
            entity.Property(e => e.HpositionId).HasColumnName("HPositionID");
            entity.Property(e => e.Hremark)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HRemark");
            entity.Property(e => e.HreplaceAfterNumber)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HReplaceAfterNumber");
            entity.Property(e => e.HreplaceFrontNumber)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HReplaceFrontNumber");
        });

        modelBuilder.Entity<BasicResource>(entity =>
        {
            entity.ToTable("Basic_Resource");

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.Code)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_Resource_Code");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_Resource_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.Explain)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Basic_Resource_HExplain");
            entity.Property(e => e.KomaxPara)
                .HasDefaultValue("", "DF_Basic_Resource_KOMAX_Para")
                .HasColumnName("KOMAX_Para");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_Resource_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_Resource_Name");
            entity.Property(e => e.Operator)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_Resource_HOperator");
            entity.Property(e => e.Proportion).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_Resource_Remark");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
            entity.Property(e => e.Stopflag).HasComment("停用标识");
            entity.Property(e => e.WorkTimes).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<BasicResourceDown>(entity =>
        {
            entity.HasKey(e => e.HinterId).HasFillFactor(85);

            entity.ToTable("Basic_ResourceDown");

            entity.Property(e => e.HinterId).HasColumnName("HInterID");
            entity.Property(e => e.HcheckNums).HasColumnName("HCheckNums");
            entity.Property(e => e.HdownMaker)
                .HasMaxLength(20)
                .HasColumnName("HDownMaker");
            entity.Property(e => e.HdownTime)
                .HasColumnType("datetime")
                .HasColumnName("HDownTime");
            entity.Property(e => e.Himpact).HasColumnName("HImpact");
            entity.Property(e => e.HreasonId).HasColumnName("HReasonID");
            entity.Property(e => e.HresourceId).HasColumnName("HResourceID");
            entity.Property(e => e.HrestoreMaker)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("HRestoreMaker");
            entity.Property(e => e.HrestoreTime)
                .HasColumnType("datetime")
                .HasColumnName("HRestoreTime");
            entity.Property(e => e.Hstate)
                .HasComment("0停机1开机")
                .HasColumnName("HState");

            entity.HasOne(d => d.Hresource).WithMany(p => p.BasicResourceDowns)
                .HasForeignKey(d => d.HresourceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Basic_ResourceDown_Basic_Resource");
        });

        modelBuilder.Entity<BasicResourceGroup>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Basic_ResourceGroup");

            entity.Property(e => e.GroupCode)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Basic_ResourceGroup_GroupCode");
            entity.Property(e => e.GroupName).HasMaxLength(50);
            entity.Property(e => e.InterfaceTime)
                .HasDefaultValueSql("(getdate())", "DF_Basic_ResourceGroup_InterfaceTime")
                .HasColumnType("datetime");
            entity.Property(e => e.SJson)
                .HasDefaultValue("", "DF_Basic_ResourceGroup_sJson")
                .HasColumnName("sJson");
            entity.Property(e => e.SResult)
                .HasDefaultValue("", "DF_Basic_ResourceGroup_sResult")
                .HasColumnName("sResult");
            entity.Property(e => e.StationName)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Basic_ResourceGroup_StationName");
            entity.Property(e => e.StationNumber)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Basic_ResourceGroup_StationNumber");
            entity.Property(e => e.Status).HasColumnName("status");
        });

        modelBuilder.Entity<BasicResourceHourQty>(entity =>
        {
            entity.ToTable("Basic_ResourceHourQty");

            entity.Property(e => e.ClassDate)
                .HasDefaultValueSql("(getdate())", "DF_Basic_ResourceHourQty_ClassDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CoefficientQty).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Czybm)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Basic_ResourceHourQty_Czybm");
            entity.Property(e => e.Date)
                .HasDefaultValueSql("(getdate())", "DF_Basic_ResourceHourQty_Date")
                .HasColumnType("datetime");
            entity.Property(e => e.Herpbomid)
                .HasDefaultValue(0, "DF_Basic_ResourceHourQty_HERPBOMID")
                .HasColumnName("HERPBOMID");
            entity.Property(e => e.Reason)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Basic_ResourceHourQty_Reason");
            entity.Property(e => e.StandardHours).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.UnitQty).HasColumnType("decimal(18, 6)");
        });

        modelBuilder.Entity<BasicResourcePara>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Basic_ResourcePara");

            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.FalgAirBag).HasComment("气囊线");
            entity.Property(e => e.FalgMerge).HasComment("合并压接");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人");
            entity.Property(e => e.MaxWire)
                .HasComment("最大线径")
                .HasColumnType("decimal(18, 4)");
            entity.Property(e => e.MaxWireLen)
                .HasComment("线长最大值")
                .HasColumnType("decimal(18, 4)");
            entity.Property(e => e.MaxWireTol)
                .HasComment("线径公差最大值")
                .HasColumnType("decimal(18, 4)");
            entity.Property(e => e.MinWire)
                .HasComment("最小线径")
                .HasColumnType("decimal(18, 4)");
            entity.Property(e => e.MinWireLen)
                .HasComment("线长最小值")
                .HasColumnType("decimal(18, 4)");
            entity.Property(e => e.MinWireTol)
                .HasComment("线径公差最小值")
                .HasColumnType("decimal(18, 4)");
            entity.Property(e => e.Press).HasComment("压接机个数");
            entity.Property(e => e.Remark)
                .HasMaxLength(255)
                .HasComment("备注");
            entity.Property(e => e.ResourceId).HasComment("生产资源");
            entity.Property(e => e.SealRail).HasComment("塞轨个数");
            entity.Property(e => e.Status).HasComment("启用标识");
        });

        modelBuilder.Entity<BasicResourceParaSub>(entity =>
        {
            entity.ToTable("Basic_ResourceParaSub");

            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.Field)
                .HasMaxLength(50)
                .HasComment("字段");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人");
            entity.Property(e => e.MaterialType).HasComment("物料类型");
            entity.Property(e => e.Operator)
                .HasMaxLength(50)
                .HasComment("运算符");
            entity.Property(e => e.Remark)
                .HasMaxLength(255)
                .HasComment("备注");
            entity.Property(e => e.Status).HasComment("启用标识");
            entity.Property(e => e.Value)
                .HasMaxLength(50)
                .HasComment("值");
        });

        modelBuilder.Entity<BasicResourceStatus>(entity =>
        {
            entity.HasKey(e => e.ResourceId);

            entity.ToTable("Basic_ResourceStatus");
            entity.Property(e => e.Id).UseIdentityColumn();
            entity.Property(e => e.ResourceId).ValueGeneratedNever(); 

            entity.Property(e => e.DownStartTime)
                .HasDefaultValueSql("(getdate())", "DF_Basic_ResourceStatus_DownStartTime")
                .HasColumnType("datetime");
            entity.Property(e => e.DownUpdateTime)
                .HasDefaultValueSql("(getdate())", "DF_Basic_ResourceStatus_DownUpdateTime")
                .HasColumnType("datetime");
            entity.Property(e => e.HeatShrinkTubeBarCode1)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Basic_ResourceStatus_HeatShrinkTubeBarCode1");
            entity.Property(e => e.HeatShrinkTubeBarCode2)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Basic_ResourceStatus_HeatShrinkTubeBarCode2");
            entity.Property(e => e.HeatShrinkTubeId1).HasDefaultValue(0L, "DF_Basic_ResourceStatus_HeatShrinkTubeId1");
            entity.Property(e => e.HeatShrinkTubeId2).HasDefaultValue(0L, "DF_Basic_ResourceStatus_HeatShrinkTubeId2");
            entity.Property(e => e.HlastUpdateQtyHeatShrinkTube1)
                .HasDefaultValue(0, "DF_Basic_ResourceStatus_HLastUpdateQty_HeatShrinkTube1")
                .HasColumnName("HLastUpdateQty_HeatShrinkTube1");
            entity.Property(e => e.HlastUpdateQtyHeatShrinkTube2)
                .HasDefaultValue(0, "DF_Basic_ResourceStatus_HLastUpdateQty_HeatShrinkTube2")
                .HasColumnName("HLastUpdateQty_HeatShrinkTube2");
            entity.Property(e => e.HlastUpdateQtyMould1)
                .HasDefaultValue(0, "DF_Basic_ResourceStatus_HLastUpdateQty_HeatShrinkTube11")
                .HasColumnName("HLastUpdateQty_Mould1");
            entity.Property(e => e.HlastUpdateQtyMould2)
                .HasDefaultValue(0, "DF_Basic_ResourceStatus_HLastUpdateQty_HeatShrinkTube21")
                .HasColumnName("HLastUpdateQty_Mould2");
            entity.Property(e => e.HlastUpdateQtySeal1)
                .HasDefaultValue(0, "DF_Basic_ResourceStatus_HLastUpdateQty_Seal1")
                .HasColumnName("HLastUpdateQty_Seal1");
            entity.Property(e => e.HlastUpdateQtySeal2)
                .HasDefaultValue(0, "DF_Basic_ResourceStatus_HLastUpdateQty_Seal2")
                .HasColumnName("HLastUpdateQty_Seal2");
            entity.Property(e => e.HlastUpdateQtyTerminal1)
                .HasDefaultValue(0, "DF_Basic_ResourceStatus_HLastUpdateQty_Terminal1")
                .HasColumnName("HLastUpdateQty_Terminal1");
            entity.Property(e => e.HlastUpdateQtyTerminal2)
                .HasDefaultValue(0, "DF_Basic_ResourceStatus_HLastUpdateQty_Terminal2")
                .HasColumnName("HLastUpdateQty_Terminal2");
            entity.Property(e => e.HlastUpdateQtyWire)
                .HasDefaultValue(0, "DF_Basic_ResourceStatus_HLastUpdateQty_Wire")
                .HasColumnName("HLastUpdateQty_Wire");
            entity.Property(e => e.HlastUpdateTimeHeatShrinkTube1)
                .HasDefaultValueSql("(getdate())", "DF_Basic_ResourceStatus_HLastUpdateTime_HeatShrinkTube1")
                .HasColumnType("datetime")
                .HasColumnName("HLastUpdateTime_HeatShrinkTube1");
            entity.Property(e => e.HlastUpdateTimeHeatShrinkTube2)
                .HasDefaultValueSql("(getdate())", "DF_Basic_ResourceStatus_HLastUpdateTime_HeatShrinkTube2")
                .HasColumnType("datetime")
                .HasColumnName("HLastUpdateTime_HeatShrinkTube2");
            entity.Property(e => e.HlastUpdateTimeMould1)
                .HasDefaultValueSql("(getdate())", "DF_Basic_ResourceStatus_HLastUpdateTime_HeatShrinkTube11")
                .HasColumnType("datetime")
                .HasColumnName("HLastUpdateTime_Mould1");
            entity.Property(e => e.HlastUpdateTimeMould2)
                .HasDefaultValueSql("(getdate())", "DF_Basic_ResourceStatus_HLastUpdateTime_HeatShrinkTube21")
                .HasColumnType("datetime")
                .HasColumnName("HLastUpdateTime_Mould2");
            entity.Property(e => e.HlastUpdateTimeSeal1)
                .HasDefaultValueSql("(getdate())", "DF_Basic_ResourceStatus_HLastUpdateTime_Seal1")
                .HasColumnType("datetime")
                .HasColumnName("HLastUpdateTime_Seal1");
            entity.Property(e => e.HlastUpdateTimeSeal2)
                .HasDefaultValueSql("(getdate())", "DF_Basic_ResourceStatus_HLastUpdateTime_Seal2")
                .HasColumnType("datetime")
                .HasColumnName("HLastUpdateTime_Seal2");
            entity.Property(e => e.HlastUpdateTimeTerminal1)
                .HasDefaultValueSql("(getdate())", "DF_Basic_ResourceStatus_HLastUpdateTime_Terminal1")
                .HasColumnType("datetime")
                .HasColumnName("HLastUpdateTime_Terminal1");
            entity.Property(e => e.HlastUpdateTimeTerminal2)
                .HasDefaultValueSql("(getdate())", "DF_Basic_ResourceStatus_HLastUpdateTime_Terminal2")
                .HasColumnType("datetime")
                .HasColumnName("HLastUpdateTime_Terminal2");
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.LastUpdateTimeWire)
                .HasDefaultValueSql("(getdate())", "DF_Basic_ResourceStatus_LastUpdateTime_Wire")
                .HasColumnType("datetime")
                .HasColumnName("LastUpdateTime_Wire");
            entity.Property(e => e.MouldBarCode1)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Basic_ResourceStatus_MouldBarCode1");
            entity.Property(e => e.MouldBarCode2)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Basic_ResourceStatus_MouldBarCode2");
            entity.Property(e => e.MouldId1).HasDefaultValue(0L, "DF_Basic_ResourceStatus_MouldId1");
            entity.Property(e => e.MouldId2).HasDefaultValue(0L, "DF_Basic_ResourceStatus_MouldId2");
            entity.Property(e => e.Operator)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Basic_ResourceStatus_Operator");
            entity.Property(e => e.PlanId).HasDefaultValue(0L, "DF_Basic_ResourceStatus_PlanId");
            entity.Property(e => e.Qty).HasDefaultValue(0, "DF_Basic_ResourceStatus_Qty");
            entity.Property(e => e.RunMark).HasDefaultValue(0, "DF_Basic_ResourceStatus_RunMark");
            entity.Property(e => e.SealBarCode1)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Basic_ResourceStatus_SealBarCode1");
            entity.Property(e => e.SealBarCode2)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Basic_ResourceStatus_SealBarCode2");
            entity.Property(e => e.SealId1).HasDefaultValue(0L, "DF_Basic_ResourceStatus_SealId1");
            entity.Property(e => e.SealId2).HasDefaultValue(0L, "DF_Basic_ResourceStatus_SealId2");
            entity.Property(e => e.TerminalBarCode1)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Basic_ResourceStatus_TerminalBarCode1");
            entity.Property(e => e.TerminalBarCode2)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Basic_ResourceStatus_TerminalBarCode2");
            entity.Property(e => e.TerminalId1).HasDefaultValue(0L, "DF_Basic_ResourceStatus_TerminalId1");
            entity.Property(e => e.TerminalId2).HasDefaultValue(0L, "DF_Basic_ResourceStatus_TerminalId2");
            entity.Property(e => e.WireBarCode)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Basic_ResourceStatus_WireBarCode");
            entity.Property(e => e.WireId).HasDefaultValue(0L, "DF_Basic_ResourceStatus_WireId");
        });

        modelBuilder.Entity<BasicResourceStatusZz>(entity =>
        {
            entity.HasKey(e => e.HresourceId).HasName("PK_Gy_ResourceStatus_Zz");

            entity.ToTable("Basic_ResourceStatus_Zz");

            entity.Property(e => e.HresourceId)
                .ValueGeneratedNever()
                .HasColumnName("HResourceID");
            entity.Property(e => e.HclassMainId).HasColumnName("HClassMainID");
            entity.Property(e => e.HclassSubId).HasColumnName("HClassSubID");
            entity.Property(e => e.Hdate).HasColumnName("HDate");
            entity.Property(e => e.HinterId)
                .ValueGeneratedOnAdd()
                .HasColumnName("HInterID");
            entity.Property(e => e.Hstatus).HasColumnName("HStatus");
        });

        modelBuilder.Entity<BasicResourceSub>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Basic_ResourceSub");

            entity.Property(e => e.Hkey)
                .HasMaxLength(150)
                .HasColumnName("HKey");
            entity.Property(e => e.HlastUpdateDate)
                .HasDefaultValueSql("(getdate())", "DF_Basic_ResourceSub_HLastUpdateDate")
                .HasColumnType("datetime")
                .HasColumnName("HLastUpdateDate");
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ParamValue)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_ResourceSub_ParamValue");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_ResourceSub_Remark");
            entity.Property(e => e.Type).HasDefaultValue(0, "DF_Basic_ResourceSub_Type");
        });

        modelBuilder.Entity<BasicResourceType>(entity =>
        {
            entity.ToTable("Basic_ResourceType");

            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Basic_ResourceType_Code");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())", "DF_Basic_ResourceType_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateDate)
                .HasDefaultValueSql("(getdate())", "DF_Basic_ResourceType_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Basic_ResourceType_Name");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_ResourceType_Remark");
        });

        modelBuilder.Entity<BasicResourceTypeChangeTime>(entity =>
        {
            entity.ToTable("Basic_ResourceTypeChangeTime");

            entity.Property(e => e.ChangeName)
                .HasMaxLength(150)
                .HasDefaultValueSql("((0))", "DF_Basic_ResourceTypeChangeTime_ChangeName");
            entity.Property(e => e.ChangeTime).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())", "DF_Basic_ResourceTypeChangeTime_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateDate)
                .HasDefaultValueSql("(getdate())", "DF_Basic_ResourceTypeChangeTime_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_ResourceTypeChangeTime_Remark");
        });

        modelBuilder.Entity<BasicResourceTypeWorkTime>(entity =>
        {
            entity.ToTable("Basic_ResourceTypeWorkTime");

            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())", "DF_Basic_ResourceTypeWorkTime_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CuttingTime)
                .HasComment("开线工时")
                .HasColumnType("decimal(18, 3)");
            entity.Property(e => e.LastUpdateDate)
                .HasDefaultValueSql("(getdate())", "DF_Basic_ResourceTypeWorkTime_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.ManualTime)
                .HasComment("单压工时")
                .HasColumnType("decimal(18, 3)");
            entity.Property(e => e.ManualsTime)
                .HasComment("双压工时")
                .HasColumnType("decimal(18, 3)");
            entity.Property(e => e.MaxWireLen).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.MinWireLen).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_ResourceTypeWorkTime_Remark");
            entity.Property(e => e.SealManualTime)
                .HasComment("单压单塞工时")
                .HasColumnType("decimal(18, 3)");
            entity.Property(e => e.SealTime)
                .HasComment("单塞工时")
                .HasColumnType("decimal(18, 3)");
            entity.Property(e => e.SealsTime)
                .HasComment("双塞工时")
                .HasColumnType("decimal(18, 3)");
        });

        modelBuilder.Entity<BasicSerialNo>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Basic_SerialNo");

            entity.Property(e => e.BillName).HasMaxLength(100);
            entity.Property(e => e.BillType).HasMaxLength(100);
            entity.Property(e => e.SerialCode).HasMaxLength(50);
            entity.Property(e => e.SerialPrefix).HasMaxLength(50);
        });

        modelBuilder.Entity<BasicShutdownreason>(entity =>
        {
            entity.ToTable("Basic_Shutdownreason");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Information)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_Shutdownreason_Information");
        });

        modelBuilder.Entity<BasicSimilarMaterialType>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Basic_SimilarMaterialType");

            entity.Property(e => e.Code)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasComment("物料类型编码");
            entity.Property(e => e.EntityId).HasComment("工厂");
            entity.Property(e => e.Id).HasComment("主键");
            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("物料类型")
                .HasDefaultValueSql("((0))", "DF_Basic_SimilarMaterialType_Type");
            entity.Property(e => e.TypeQty).HasComment("种类限制数");
        });

        modelBuilder.Entity<BasicSupplier>(entity =>
        {
            entity.ToTable("Basic_Supplier", tb => tb.HasComment("供应商档案"));

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("供应商编码")
                .HasDefaultValue("", "DF_Basic_Supplier_Code");
            entity.Property(e => e.Contacts)
                .HasMaxLength(50)
                .HasComment("联系人")
                .HasDefaultValue("", "DF_Basic_Supplier_Contacts");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_Supplier_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .HasComment("邮箱")
                .HasDefaultValue("", "DF_Basic_Supplier_Email");
            entity.Property(e => e.Erpid)
                .HasComment("ERPid")
                .HasColumnName("ERPid");
            entity.Property(e => e.Fax)
                .HasMaxLength(50)
                .HasComment("传真")
                .HasDefaultValue("", "DF_Basic_Supplier_Fax");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_Supplier_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("供应商名称")
                .HasDefaultValue("", "DF_Basic_Supplier_Name");
            entity.Property(e => e.Phone)
                .HasMaxLength(50)
                .HasComment("手机号码")
                .HasDefaultValue("", "DF_Basic_Supplier_Phone");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_Supplier_Remark");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
        });

        modelBuilder.Entity<BasicSupplierAddress>(entity =>
        {
            entity.ToTable("Basic_SupplierAddress", tb => tb.HasComment("供应商地址信息"));

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.Address)
                .HasMaxLength(150)
                .HasComment("地址")
                .HasDefaultValue("", "DF_Basic_SupplierAddress_Address");
            entity.Property(e => e.Contacts)
                .HasMaxLength(150)
                .HasComment("联系方式")
                .HasDefaultValue("", "DF_Basic_SupplierAddress_Contacts");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_SupplierAddress_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_SupplierAddress_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_SupplierAddress_Remark");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
            entity.Property(e => e.SupplierId).HasComment("供应商ID");
        });

        modelBuilder.Entity<BasicSupplierForwarderMain>(entity =>
        {
            entity.ToTable("Basic_SupplierForwarderMain");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BillTypeId).HasDefaultValueSql("('')", "DF_Basic_SupplierForwarderMain_BillTypeId");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_SupplierForwarderMain_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后更新时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_SupplierForwarderMain_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后更新人");
            entity.Property(e => e.MaterialId).HasComment("物料ID");
            entity.Property(e => e.Remark)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Basic_SupplierForwarderMain_Remark");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.SupplierId).HasComment("供应商ID");
        });

        modelBuilder.Entity<BasicSupplierForwarderSub>(entity =>
        {
            entity.ToTable("Basic_SupplierForwarderSub");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_SupplierForwarderSub_CreateDate");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后更新时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_SupplierForwarderSub_LastUpdateDate");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后更新人");
            entity.Property(e => e.Remark)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Basic_SupplierForwarderSub_Remark");
            entity.Property(e => e.Scale).HasComment("比例");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.SupplierId).HasComment("货代供应商ID");
        });

        modelBuilder.Entity<BasicSupplierWareHouse>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Basic_SupplierWareHouse");

            entity.Property(e => e.BillTypeClassifyId)
                .HasComment("订单类型")
                .HasDefaultValueSql("('')", "DF_Table_1_Name_1");
            entity.Property(e => e.BillTypeId)
                .HasComment("单据类型")
                .HasDefaultValueSql("('')", "DF_Table_1_Code_2");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_SupplierWareHouse_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_SupplierWareHouse_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_SupplierWareHouse_Remark");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
            entity.Property(e => e.SupplierId)
                .HasComment("供应商Id")
                .HasDefaultValueSql("('')", "DF_Table_1_Contacts");
            entity.Property(e => e.WareHouseId).HasComment("仓库Id");
        });

        modelBuilder.Entity<BasicSystemParaMain>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Basic_SystemParaMain");

            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Basic_SystemParaMain_Code");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())", "DF_Basic_SystemParaMain_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateDate)
                .HasDefaultValueSql("(getdate())", "DF_Basic_SystemParaMain_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Basic_SystemParaMain_Name");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_SystemParaMain_Remark");
        });

        modelBuilder.Entity<BasicSystemParaSub>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Basic_SystemParaSub");

            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())", "DF_Basic_SystemParaSub_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateDate)
                .HasDefaultValueSql("(getdate())", "DF_Basic_SystemParaSub_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_SystemParaSub_Remark");
        });

        modelBuilder.Entity<BasicTeamMain>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Basic_TeamMain");

            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .HasDefaultValue("", "DF_Basic_TeamMain_Code");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())", "DF_Basic_TeamMain_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasDefaultValue(0L, "DF_Basic_TeamMain_CreateUserID")
                .HasColumnName("CreateUserID");
            entity.Property(e => e.Id)
                .HasDefaultValue(0L, "DF_Basic_TeamMain_ID")
                .HasColumnName("ID");
            entity.Property(e => e.Name)
                .HasMaxLength(20)
                .HasDefaultValue("", "DF_Basic_TeamMain_Name");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_TeamMain_Remark");
            entity.Property(e => e.TeamLeaderId)
                .HasDefaultValue(0L, "DF_Basic_TeamMain_TeamLeaderID")
                .HasColumnName("TeamLeaderID");
        });

        modelBuilder.Entity<BasicTeamSub>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Basic_TeamSub");

            entity.Property(e => e.EntryDate)
                .HasDefaultValueSql("(getdate())", "DF_Basic_TeamSub_EntryDate")
                .HasColumnType("datetime");
            entity.Property(e => e.Id)
                .HasDefaultValue(0L, "DF_Basic_TeamSub_ID")
                .HasColumnName("ID");
            entity.Property(e => e.MainId).HasDefaultValue(0L, "DF_Basic_TeamSub_MainId");
            entity.Property(e => e.QuitDate)
                .HasDefaultValueSql("(getdate())", "DF_Basic_TeamSub_QuitDate")
                .HasColumnType("datetime");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_TeamSub_Remark");
            entity.Property(e => e.Status).HasDefaultValue(0, "DF_Basic_TeamSub_Status");
            entity.Property(e => e.UserId)
                .HasDefaultValue(0L, "DF_Basic_TeamSub_UserID")
                .HasColumnName("UserID");
        });

        modelBuilder.Entity<BasicTestHistory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Basic_TestHistory_1");

            entity.ToTable("Basic_TestHistory");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BarCode)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_TestHistory_BarCode");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_TestHistory_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.Date)
                .HasDefaultValueSql("(getdate())", "DF_Basic_TestHistory_Date")
                .HasColumnType("datetime");
            entity.Property(e => e.EndDateTime)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Table_1_CreateDate1_1")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_TestHistory_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Maker)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Table_1_BarCode3");
            entity.Property(e => e.Makers)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Table_1_BarCode4");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_TestHistory_Remark");
            entity.Property(e => e.Result)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Table_1_BarCode1");
            entity.Property(e => e.ResultType)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Table_1_BarCode2");
            entity.Property(e => e.StartDateTime)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Table_1_CreateDate2")
                .HasColumnType("datetime");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
            entity.Property(e => e.TestQty).HasColumnType("decimal(18, 6)");
        });

        modelBuilder.Entity<BasicTheTemplateMain>(entity =>
        {
            entity.ToTable("Basic_TheTemplateMain");

            entity.Property(e => e.CheckDate)
                .HasDefaultValueSql("(getdate())", "DF_Basic_TheTemplateMain_CheckDate")
                .HasColumnType("datetime");
            entity.Property(e => e.Checker)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_TheTemplateMain_Checker");
            entity.Property(e => e.CloseDate)
                .HasDefaultValueSql("(getdate())", "DF_Basic_TheTemplateMain_CloseDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CloseMan)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_TheTemplateMain_CloseMan");
            entity.Property(e => e.Code)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_TheTemplateMain_Code");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_TheTemplateMain_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.Hdate)
                .HasDefaultValueSql("(getdate())", "DF_Basic_TheTemplateMain_hdate")
                .HasColumnType("datetime")
                .HasColumnName("hdate");
            entity.Property(e => e.Hname)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_TheTemplateMain_HName")
                .HasColumnName("HName");
            entity.Property(e => e.Hnumber)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_TheTemplateMain_HNumber")
                .HasColumnName("HNumber");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_TheTemplateMain_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Maker)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_TheTemplateMain_Maker");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_TheTemplateMain_Name");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_TheTemplateMain_Remark");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
        });

        modelBuilder.Entity<BasicTheTemplateSub>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.MainId });

            entity.ToTable("Basic_TheTemplateSub");

            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_TheTemplateSub_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_TheTemplateSub_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_TheTemplateSub_Remark1");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
        });

        modelBuilder.Entity<BasicTransfer>(entity =>
        {
            entity.ToTable("Basic_Transfer", tb => tb.HasComment("事务档案"));

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasComment("ID");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("事务编码")
                .HasDefaultValue("", "DF_Basic_Transfer_Code");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_Transfer_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_Transfer_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("事务名称")
                .HasDefaultValue("", "DF_Basic_Transfer_Name");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_Transfer_Remark");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
        });

        modelBuilder.Entity<BasicUnit>(entity =>
        {
            entity.ToTable("Basic_Unit", tb => tb.HasComment("计量单位"));

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("单位编码")
                .HasDefaultValue("", "DF_Basic_Unit_Code");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_Unit_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.Erpid)
                .HasComment("erpid")
                .HasColumnName("ERPid");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_Unit_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("单位名称")
                .HasDefaultValue("", "DF_Basic_Unit_Name");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_Unit_Remark");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
        });

        modelBuilder.Entity<BasicVProcessAction>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Basic_v_ProcessAction");

            entity.Property(e => e.ActionCode).HasMaxLength(50);
            entity.Property(e => e.ActionName).HasMaxLength(50);
            entity.Property(e => e.Actions).HasMaxLength(101);
            entity.Property(e => e.ProcessCode).HasMaxLength(50);
            entity.Property(e => e.ProcessName).HasMaxLength(50);
        });

        modelBuilder.Entity<BasicVProcessMaterialArea>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Basic_v_ProcessMaterialArea");

            entity.Property(e => e.AreaCode).HasMaxLength(50);
            entity.Property(e => e.AreaName).HasMaxLength(150);
            entity.Property(e => e.GroupCode).HasMaxLength(50);
            entity.Property(e => e.GroupName).HasMaxLength(50);
            entity.Property(e => e.HareaId).HasColumnName("HAreaId");
            entity.Property(e => e.HmaterialId).HasColumnName("HMaterialID");
            entity.Property(e => e.HworkCenterId).HasColumnName("HWorkCenterID");
            entity.Property(e => e.ProcessCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.StationNumber).HasMaxLength(50);
            entity.Property(e => e.Whid).HasColumnName("WHID");
            entity.Property(e => e.WorkCenterCode)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<BasicVResourceParam>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Basic_v_ResourceParam");

            entity.Property(e => e.Plc)
                .HasMaxLength(150)
                .HasColumnName("PLC");
            entity.Property(e => e.Plc地址)
                .HasMaxLength(150)
                .HasColumnName("PLC地址");
            entity.Property(e => e.产线id).HasColumnName("产线ID");
            entity.Property(e => e.产线描述)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.产线编码)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.值).HasMaxLength(150);
            entity.Property(e => e.参数名).HasMaxLength(150);
            entity.Property(e => e.地址位).HasMaxLength(150);
            entity.Property(e => e.工序)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.更新时间).HasColumnType("datetime");
            entity.Property(e => e.资源id).HasColumnName("资源ID");
            entity.Property(e => e.资源描述)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.资源编码)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<BasicWareArea>(entity =>
        {
            entity.ToTable("Basic_WareArea", tb => tb.HasComment("库位档案"));

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("库位编码")
                .HasDefaultValue("", "DF_Basic_WareArea_Code");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_WareArea_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.GroundingFlag).HasComment("是否为待上架库位（0否 1是）");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_WareArea_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Level).HasComment("优先号");
            entity.Property(e => e.MixtureFlag).HasComment("是否多物料入库(0否,1是)");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("库位名称")
                .HasDefaultValue("", "DF_Basic_WareArea_Name");
            entity.Property(e => e.Position).HasComment("位置");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_WareArea_Remark");
            entity.Property(e => e.SizeHeight)
                .HasComment("高")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.SizeLength)
                .HasComment("长")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.SizeWidth)
                .HasComment("宽")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
            entity.Property(e => e.Storey).HasComment("层");
            entity.Property(e => e.WareAreaTypeId).HasComment("库位分类ID");
            entity.Property(e => e.WareHouseId).HasComment("仓库ID");
        });

        modelBuilder.Entity<BasicWareAreaType>(entity =>
        {
            entity.ToTable("Basic_WareAreaType", tb => tb.HasComment("库位分类档案"));

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasComment("ID");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("分类编码")
                .HasDefaultValue("", "DF_Basic_WareAreaType_Code");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_WareAreaType_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_WareAreaType_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("分类名称")
                .HasDefaultValue("", "DF_Basic_WareAreaType_Name");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_WareAreaType_Remark");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
        });

        modelBuilder.Entity<BasicWareHouse>(entity =>
        {
            entity.ToTable("Basic_WareHouse", tb => tb.HasComment("仓库档案"));

            entity.HasIndex(e => e.Code, "IX_Basic_WareHouse_Code").IsDescending();

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.AddressId).HasComment("地址ID");
            entity.Property(e => e.BarcodeStockFlag).HasComment("是否非条码库存(0否,1是)");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("仓库编码")
                .HasDefaultValue("", "DF_Basic_WareHouse_Code");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_WareHouse_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.Erpid)
                .HasComment("ERPid")
                .HasColumnName("ERPid");
            entity.Property(e => e.FirstBatchFlag).HasComment("是否根据批次先进先出(0否,1是)");
            entity.Property(e => e.Iqcflag).HasColumnName("IQCFlag");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_WareHouse_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("仓库名称")
                .HasDefaultValue("", "DF_Basic_WareHouse_Name");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_WareHouse_Remark");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
            entity.Property(e => e.WareHouseTypeId).HasComment("仓库分类ID");
        });

        modelBuilder.Entity<BasicWareHouseErp>(entity =>
        {
            entity.ToTable("Basic_WareHouseERP");

            entity.Property(e => e.Id)
                .HasComment("id")
                .HasColumnName("id");
            entity.Property(e => e.Erpid).HasColumnName("ERPid");
            entity.Property(e => e.WareHouse).HasComment("库位ID");
        });

        modelBuilder.Entity<BasicWareHouseType>(entity =>
        {
            entity.ToTable("Basic_WareHouseType", tb => tb.HasComment("库位分类档案"));

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("分类编码")
                .HasDefaultValue("", "DF_Basic_WareHouseType_Code");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_WareHouseType_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_WareHouseType_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("分类名称")
                .HasDefaultValue("", "DF_Basic_WareHouseType_Name");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_WareHouseType_Remark");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
        });

        modelBuilder.Entity<BasicWeldGroup>(entity =>
        {
            entity.HasKey(e => e.HinterId);

            entity.ToTable("Basic_WeldGroup");

            entity.Property(e => e.HinterId).HasColumnName("HInterID");
            entity.Property(e => e.Hcolour)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HColour");
            entity.Property(e => e.HitemId).HasColumnName("HItemID");
            entity.Property(e => e.HlineDiameter)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HLineDiameter");
            entity.Property(e => e.Hposition)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HPosition");
            entity.Property(e => e.Hremark)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HRemark");
            entity.Property(e => e.HweldInformationId).HasColumnName("HWeldInformationID");
        });

        modelBuilder.Entity<BasicWeldInformation>(entity =>
        {
            entity.HasKey(e => e.HweldNum).HasName("PK_WMS_WeldInformation");

            entity.ToTable("Basic_WeldInformation");

            entity.Property(e => e.HweldNum)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HWeldNum");
            entity.Property(e => e.HadhesiveParameter)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HAdhesiveParameter");
            entity.Property(e => e.HadhesiveProcess)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HAdhesiveProcess");
            entity.Property(e => e.HcontrolNum)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HControlNum");
            entity.Property(e => e.Hcover)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HCover");
            entity.Property(e => e.HinterId)
                .ValueGeneratedOnAdd()
                .HasColumnName("HInterID");
            entity.Property(e => e.Hprocess)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("HProcess");
            entity.Property(e => e.HprojectNum)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HProjectNum");
            entity.Property(e => e.Hremark)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HRemark");
            entity.Property(e => e.HshrinkableParameter1)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HShrinkableParameter1");
            entity.Property(e => e.HshrinkableParameter2)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HShrinkableParameter2");
            entity.Property(e => e.HshrinkableProcess)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HShrinkableProcess");
            entity.Property(e => e.HterminalNum)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HTerminalNum");
            entity.Property(e => e.HupdateTime)
                .HasColumnType("datetime")
                .HasColumnName("HUpdateTime");
            entity.Property(e => e.HweldNo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HWeldNo");
            entity.Property(e => e.HweldingDrawing)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HWeldingDrawing");
        });

        modelBuilder.Entity<BasicWhMasterDatum>(entity =>
        {
            entity.ToTable("Basic_WH_Master_Data");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasComment("主键");
            entity.Property(e => e.EntityId).HasComment("工厂");
            entity.Property(e => e.Information)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasComment("SAP返回消息");
            entity.Property(e => e.Place)
                .HasMaxLength(50)
                .HasComment("库存地点");
            entity.Property(e => e.Result)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasComment("状态(S:成功，E:失败)");
            entity.Property(e => e.Time)
                .HasComment("每一次同步SAP接口的时间")
                .HasColumnType("datetime");
            entity.Property(e => e.Type)
                .HasMaxLength(3)
                .HasComment("仓储类型");
            entity.Property(e => e.Whdescription)
                .HasMaxLength(50)
                .HasComment("仓库号描述")
                .HasColumnName("WHDescription");
            entity.Property(e => e.Whid)
                .HasMaxLength(50)
                .HasComment("仓库号")
                .HasColumnName("WHID");
            entity.Property(e => e.Whlocation)
                .HasMaxLength(50)
                .HasComment("仓位")
                .HasColumnName("WHLocation");
        });

        modelBuilder.Entity<BasicWharea>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Basic_WHArea");

            entity.Property(e => e.Acquisitionid).HasDefaultValue(0L, "DF_Basic_WHArea_Acquisition");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Basic_WHArea_Code");
            entity.Property(e => e.Colour)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Basic_WHArea_Colour");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())", "DF_Basic_WHArea_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasDefaultValue(0L, "DF_Basic_WHArea_CreateUserID")
                .HasColumnName("CreateUserID");
            entity.Property(e => e.Id)
                .HasDefaultValue(0L, "DF_Basic_WHArea_ID")
                .HasColumnName("ID");
            entity.Property(e => e.Mainid)
                .HasDefaultValue(0L, "DF_Basic_WHArea_mainid")
                .HasColumnName("mainid");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_WHArea_Name");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Basic_WHArea_Remark");
        });

        modelBuilder.Entity<BasicWhchangeRoute>(entity =>
        {
            entity.ToTable("Basic_WHChangeRoute");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreateUser).HasMaxLength(50);
            entity.Property(e => e.Createdate).HasColumnType("datetime");
            entity.Property(e => e.Flag)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasComment("是否需要接收（01：不需要接收；02：需要接收）");
            entity.Property(e => e.FromCode).HasColumnName("From_Code");
            entity.Property(e => e.ToCode).HasColumnName("To_Code");
        });

        modelBuilder.Entity<BasicWhuser>(entity =>
        {
            entity.ToTable("Basic_WHUser");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Account)
                .HasMaxLength(50)
                .HasComment("人员ID");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasMaxLength(50)
                .HasComment("创建人");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("人员姓名");
            entity.Property(e => e.Whid)
                .HasMaxLength(50)
                .HasComment("仓库编码")
                .HasColumnName("WHId");
        });

        modelBuilder.Entity<BasicWirePara>(entity =>
        {
            entity.ToTable("Basic_WirePara");

            entity.Property(e => e.Diameter)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Basic_WirePara_Diameter");
            entity.Property(e => e.WireType)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Basic_WirePara_WireType");
        });

        modelBuilder.Entity<BasicWorkCenter>(entity =>
        {
            entity.ToTable("Basic_WorkCenter", tb => tb.HasComment("工作中心档案"));

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasComment("工作中心编码")
                .HasDefaultValue("", "DF_Basic_WorkCenter_Code");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_WorkCenter_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.DeptId).HasComment("部门ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_WorkCenter_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasComment("工作中心名称")
                .HasDefaultValue("", "DF_Basic_WorkCenter_Name");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_WorkCenter_Remark");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
            entity.Property(e => e.WareHouseId).HasComment("产线对应仓库Id");
        });

        modelBuilder.Entity<BasicWorkCenterHour>(entity =>
        {
            entity.HasKey(e => e.HinterId);

            entity.ToTable("Basic_WorkCenter_Hour");

            entity.Property(e => e.HinterId).HasColumnName("HInterID");
            entity.Property(e => e.Hhour).HasColumnName("HHour");
            entity.Property(e => e.Hqty).HasColumnName("HQty");
            entity.Property(e => e.HworkCenterId).HasColumnName("HWorkCenterID");
        });

        modelBuilder.Entity<BasicWorkCenterUser>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Basic_WorkCenterUser");
        });

        modelBuilder.Entity<Bu>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("bu");

            entity.Property(e => e.仓库).HasMaxLength(500);
            entity.Property(e => e.料号).HasMaxLength(500);
            entity.Property(e => e.版本).HasMaxLength(500);
            entity.Property(e => e.结存).HasColumnType("decimal(18, 6)");
        });

        modelBuilder.Entity<ClockInTime>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Clock_In_Time");

            entity.Property(e => e.HcheckInTime)
                .HasColumnType("datetime")
                .HasColumnName("HCheck_In_time");
            entity.Property(e => e.HcheckOutTime)
                .HasColumnType("datetime")
                .HasColumnName("HCheck_Out_time");
            entity.Property(e => e.Hdate).HasColumnName("HDate");
            entity.Property(e => e.HinterId)
                .ValueGeneratedOnAdd()
                .HasColumnName("HInterID");
            entity.Property(e => e.Hname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HName");
            entity.Property(e => e.Hno)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HNo");
            entity.Property(e => e.Hposition).HasColumnName("HPosition");
            entity.Property(e => e.HshiftId).HasColumnName("HShiftID");
            entity.Property(e => e.Hshifts).HasColumnName("HShifts");
            entity.Property(e => e.Hstatus).HasColumnName("HStatus");
            entity.Property(e => e.Htype).HasColumnName("HType");
            entity.Property(e => e.IccardId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ICCardID");
            entity.Property(e => e.WorkCenterId).HasColumnName("WorkCenterID");
        });

        modelBuilder.Entity<ClockShift>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Clock_Shift");

            entity.Property(e => e.Hahours)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HAHours");
            entity.Property(e => e.Hdate).HasColumnName("HDate");
            entity.Property(e => e.HdownTime)
                .HasDefaultValue(0m, "DF_Clock_Shift_HDownTime")
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HDownTime");
            entity.Property(e => e.HendMakerTime)
                .HasColumnType("datetime")
                .HasColumnName("HEndMakerTime");
            entity.Property(e => e.HinterId)
                .ValueGeneratedOnAdd()
                .HasColumnName("HInterID");
            entity.Property(e => e.Hjstatus).HasColumnName("HJStatus");
            entity.Property(e => e.Hpeople)
                .HasDefaultValue(0, "DF_Clock_Shift_HPeople")
                .HasColumnName("HPeople");
            entity.Property(e => e.HplanNum)
                .HasDefaultValue(0, "DF_Clock_Shift_HAHour")
                .HasColumnName("HPlanNum");
            entity.Property(e => e.Hposition).HasColumnName("HPosition");
            entity.Property(e => e.HprodectNum)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HProdectNum");
            entity.Property(e => e.Hrhours)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HRHours");
            entity.Property(e => e.Hshift).HasColumnName("HShift");
            entity.Property(e => e.HshiftEnd)
                .HasColumnType("datetime")
                .HasColumnName("HShift_End");
            entity.Property(e => e.HshiftEndMaker)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HShiftEndMaker");
            entity.Property(e => e.HshiftStrat)
                .HasColumnType("datetime")
                .HasColumnName("HShift_Strat");
            entity.Property(e => e.HshiftStratMaker)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HShiftStratMaker");
            entity.Property(e => e.Hshours)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HSHours");
            entity.Property(e => e.Hstatus).HasColumnName("HStatus");
            entity.Property(e => e.HstratMakerTime)
                .HasColumnType("datetime")
                .HasColumnName("HStratMakerTime");
            entity.Property(e => e.Htarge)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HTarge");
            entity.Property(e => e.WorkCenterId).HasColumnName("WorkCenterID");
        });

        modelBuilder.Entity<CursorBarcodeInfo>(entity =>
        {
            entity.ToTable("Cursor_BarcodeInfo", tb => tb.HasComment("临时条码表"));

            entity.Property(e => e.BarCode)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasComment("条码")
                .HasDefaultValue("", "DF_Cursor_BarcodeInfo_BarCode");
            entity.Property(e => e.BatchNum)
                .HasMaxLength(50)
                .HasComment("批次")
                .HasDefaultValue("", "DF_Cursor_BarcodeInfo_BatchNum");
            entity.Property(e => e.BillId).HasComment("单据ID");
            entity.Property(e => e.BillSubId).HasComment("单据明细Id");
            entity.Property(e => e.BillTypeId).HasComment("单据类型");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Cursor_BarcodeInfo_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.CustomerId).HasComment("客户");
            entity.Property(e => e.Dmcode)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Cursor_BarcodeInfo_DMcode")
                .HasColumnName("DMcode");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Cursor_BarcodeInfo_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Level).HasComment("优先号");
            entity.Property(e => e.LotNumber)
                .HasMaxLength(500)
                .HasComment("缸号")
                .HasDefaultValue("", "DF_Cursor_BarcodeInfo_LotNumber");
            entity.Property(e => e.MaterialId).HasComment("物料Id");
            entity.Property(e => e.MinPackage)
                .HasComment("包装量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Qrcode)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Cursor_BarcodeInfo_QRCode")
                .HasColumnName("QRCode");
            entity.Property(e => e.Quantity)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.RecordId).HasComment("条码生成记录ID");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Cursor_BarcodeInfo_Remark");
            entity.Property(e => e.Rid)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Cursor_BarcodeInfo_RID")
                .HasColumnName("RID");
            entity.Property(e => e.Serialnumber)
                .HasMaxLength(50)
                .HasComment("流水号")
                .HasDefaultValue("", "DF_Cursor_BarcodeInfo_Serialnumber");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.SupplierId).HasComment("供应商ID");
            entity.Property(e => e.Template)
                .HasMaxLength(150)
                .HasComment("打印模板")
                .HasDefaultValue("", "DF_Cursor_BarcodeInfo_Template");
            entity.Property(e => e.WorkCenterId).HasComment("产线");
        });

        modelBuilder.Entity<CustomerCodeImport>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("CustomerCode_Import");

            entity.Property(e => e.CustomerC).HasMaxLength(500);
            entity.Property(e => e.CustomerCode).HasMaxLength(500);
            entity.Property(e => e.MaterialCode).HasMaxLength(500);
            entity.Property(e => e.Remark).HasMaxLength(500);
            entity.Property(e => e.Version).HasMaxLength(500);
        });

        modelBuilder.Entity<DatabaseChange>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ColumnName)
                .HasMaxLength(50)
                .HasComment("字段名")
                .HasDefaultValue("", "DF_DatabaseChanges_ColumnName");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())", "DF_DatabaseChanges_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.Instructions)
                .HasMaxLength(50)
                .HasComment("说明")
                .HasDefaultValue("", "DF_DatabaseChanges_Instructions");
            entity.Property(e => e.LastUpdateDate)
                .HasDefaultValueSql("(getdate())", "DF_DatabaseChanges_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.Sqlstatements)
                .HasComment("SQL语句")
                .HasDefaultValue("", "DF_DatabaseChanges_SQLstatements")
                .HasColumnName("SQLstatements");
            entity.Property(e => e.TableName)
                .HasMaxLength(50)
                .HasComment("表名")
                .HasDefaultValue("", "DF_DatabaseChanges_TableName");
        });

        modelBuilder.Entity<DeadlockTest>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Deadlock__3214EC07A987E205");

            entity.ToTable("DeadlockTest");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<EdiAnnouncementMain>(entity =>
        {
            entity.ToTable("EDI_AnnouncementMain", tb => tb.HasComment("公告主表"));

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.Appendix)
                .HasComment("公告附件")
                .HasDefaultValue("", "DF_EDI_AnnouncementMain_Appendix");
            entity.Property(e => e.BillCode)
                .HasMaxLength(150)
                .HasComment("单据编码")
                .HasDefaultValue("", "DF_EDI_AnnouncementMain_BillCode");
            entity.Property(e => e.BillDate)
                .HasComment("单据日期")
                .HasDefaultValueSql("(getdate())", "DF_EDI_AnnouncementMain_BillDate");
            entity.Property(e => e.BillTypeId).HasComment("单据类型ID");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_EDI_AnnouncementMain_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_EDI_AnnouncementMain_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Notice)
                .HasComment("公告信息")
                .HasDefaultValue("", "DF_EDI_AnnouncementMain_Notice");
            entity.Property(e => e.Picture)
                .HasComment("公告图片")
                .HasDefaultValue("", "DF_EDI_AnnouncementMain_Picture");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.Title)
                .HasMaxLength(500)
                .HasComment("公告标题")
                .HasDefaultValue("", "DF_EDI_AnnouncementMain_Title");
        });

        modelBuilder.Entity<EdiAnnouncementSub>(entity =>
        {
            entity.ToTable("EDI_AnnouncementSub", tb => tb.HasComment("公告子表"));

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_EDI_AnnouncementSub_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_EDI_AnnouncementSub_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.MainId).HasComment("主表ID");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.SupplierId).HasComment("供应商ID");
        });

        modelBuilder.Entity<EdiDeliverGoodsMain>(entity =>
        {
            entity.ToTable("EDI_DeliverGoodsMain", tb => tb.HasComment("送货单"));

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.AddressId).HasComment("地址ID");
            entity.Property(e => e.ArrivalDate)
                .HasComment("到货时间")
                .HasDefaultValueSql("(getdate())", "DF_EDI_DeliverGoodsMain_ArrivalDate")
                .HasColumnType("datetime");
            entity.Property(e => e.AttachmentFile).HasDefaultValue("", "DF_EDI_DeliverGoodsMain_AttachmentFile");
            entity.Property(e => e.BillCode)
                .HasMaxLength(150)
                .HasComment("单据编码")
                .HasDefaultValue("", "DF_EDI_DeliverGoodsMain_BillCode");
            entity.Property(e => e.BillDate)
                .HasComment("单据日期")
                .HasDefaultValueSql("(getdate())", "DF_EDI_DeliverGoodsMain_BillDate");
            entity.Property(e => e.BillTypeClassifyId).HasComment("阶段类型Id");
            entity.Property(e => e.BillTypeId).HasComment("单据类型ID");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_EDI_DeliverGoodsMain_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.DemandDate)
                .HasComment("订单需求时间")
                .HasDefaultValueSql("(getdate())", "DF_EDI_DeliverGoodsMain_DemandDate")
                .HasColumnType("datetime");
            entity.Property(e => e.EmployeeId).HasComment("收货人ID");
            entity.Property(e => e.Erpid)
                .HasComment("ERPid")
                .HasColumnName("ERPid");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_EDI_DeliverGoodsMain_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_EDI_DeliverGoodsMain_Remark");
            entity.Property(e => e.Status).HasComment("单据状态");
            entity.Property(e => e.SupplierId).HasComment("供应商ID");
        });

        modelBuilder.Entity<EdiDeliverGoodsSub>(entity =>
        {
            entity.ToTable("EDI_DeliverGoodsSub", tb => tb.HasComment("送货单子表"));

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.Amount)
                .HasComment("金额")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.ArrivalBoxsQuantity)
                .HasComment("到货箱数")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.ArrivalQuantity)
                .HasComment("到货数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.BatchNum)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("批次")
                .HasDefaultValue("", "DF_EDI_DeliverGoodsSub_BatchNum_1");
            entity.Property(e => e.BoxsQuantity)
                .HasComment("交货箱数")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_EDI_DeliverGoodsSub_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.DeliveryPlanQuantity)
                .HasComment("交货计划数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Erpid)
                .HasComment("ERPid")
                .HasColumnName("ERPid");
            entity.Property(e => e.Erpsubid)
                .HasComment("ERPsubid")
                .HasColumnName("ERPsubid");
            entity.Property(e => e.FfbillNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("采购订单号")
                .HasDefaultValue("", "DF_EDI_DeliverGoodsSub_FFBillNo")
                .HasColumnName("FFBillNo");
            entity.Property(e => e.FirstFlag).HasComment("是否首次交付,0否,1是");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_EDI_DeliverGoodsSub_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.LotNumber)
                .HasMaxLength(500)
                .HasComment("缸号")
                .HasDefaultValue("", "DF_EDI_DeliverGoodsSub_LotNumber");
            entity.Property(e => e.MainId).HasComment("送货单主表ID");
            entity.Property(e => e.MaterialId).HasComment("物料ID");
            entity.Property(e => e.PackInfo)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasComment("包装方式")
                .HasDefaultValue("", "DF_EDI_DeliverGoodsSub_PackInfo");
            entity.Property(e => e.PackQuantity).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Price)
                .HasComment("单价")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Project)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasComment("项目")
                .HasDefaultValue("", "DF_EDI_DeliverGoodsSub_Project");
            entity.Property(e => e.PurchaseOrderMainId).HasComment("采购订单主表ID");
            entity.Property(e => e.PurchaseOrderSubId).HasComment("采购订单子表ID");
            entity.Property(e => e.Quantity)
                .HasComment("交货数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_EDI_DeliverGoodsSub_Remark");
            entity.Property(e => e.SourceOrderId).HasComment("源单主表ID");
            entity.Property(e => e.Stage)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasComment("阶段")
                .HasDefaultValue("", "DF_EDI_DeliverGoodsSub_Stage");
            entity.Property(e => e.Status).HasComment("单据状态");
            entity.Property(e => e.WareHouseId)
                .HasComment("仓库")
                .HasDefaultValueSql("('')", "DF_EDI_DeliverGoodsSub_WareHouseId_1");
        });

        modelBuilder.Entity<EdiDeliverGoodsSubActual>(entity =>
        {
            entity.ToTable("EDI_DeliverGoodsSubActual");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasComment("主键");
            entity.Property(e => e.Barcode)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasComment("物料条码");
            entity.Property(e => e.BatchNum)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("批次");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_EDI_DeliverGoodsSubActual_CreateDate");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.DeliveryQuantity)
                .HasComment("交货数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.IqcinspectionId).HasColumnName("IQCInspectionId");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_EDI_DeliverGoodsSubActual_LastUpdateDate");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Level).HasComment("条码层级");
            entity.Property(e => e.LotNumber)
                .HasMaxLength(500)
                .HasComment("缸号")
                .HasDefaultValue("", "DF_EDI_DeliverGoodsSubActual_LotNumber");
            entity.Property(e => e.MainId).HasComment("收获单Id");
            entity.Property(e => e.MaterialId).HasComment("物料id");
            entity.Property(e => e.MinPackage)
                .HasComment("包装量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Quantity)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.SubId).HasComment("收货单子表ID");
            entity.Property(e => e.SupplierId).HasComment("供应商ID");
            entity.Property(e => e.Template)
                .HasMaxLength(150)
                .HasComment("打印模板")
                .HasDefaultValue("", "DF_EDI_DeliverGoodsSubActual_Template");
            entity.Property(e => e.WareHouseId).HasComment("仓库");
        });

        modelBuilder.Entity<EdiDeliveryPlan>(entity =>
        {
            entity.ToTable("EDI_DeliveryPlan", tb => tb.HasComment("交货计划表"));

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.AddressId).HasComment("交货地点");
            entity.Property(e => e.BadQuantity)
                .HasComment("不良数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.BillCode)
                .HasMaxLength(150)
                .HasComment("单据编码")
                .HasDefaultValue("", "DF_EDI_DeliveryPlan_BillCode");
            entity.Property(e => e.BillDate)
                .HasComment("单据日期")
                .HasDefaultValueSql("(getdate())", "DF_EDI_DeliveryPlan_BillDate");
            entity.Property(e => e.BillTypeId).HasComment("单据类型ID");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_EDI_DeliveryPlan_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.DeliveryDate)
                .HasComment("预计到货时间")
                .HasDefaultValueSql("(getdate())", "DF_EDI_DeliveryPlan_DeliveryDate");
            entity.Property(e => e.DeliveryPlanQuantity)
                .HasComment("交货计划数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.DeliveryQuantity)
                .HasComment("送货数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.DeptId).HasComment("采购部门ID");
            entity.Property(e => e.EmployeeId).HasComment("采购人ID");
            entity.Property(e => e.InStorageQuantity)
                .HasComment("入库数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_EDI_DeliveryPlan_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Line).HasComment("行号");
            entity.Property(e => e.MaterialId).HasComment("物料ID");
            entity.Property(e => e.Money)
                .HasComment("金额")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.PackQuantity)
                .HasComment("包装数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Price)
                .HasComment("单价")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Quantity)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.ReceivedQuantity)
                .HasComment("接收数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_EDI_DeliveryPlan_Remark");
            entity.Property(e => e.SourceOrderMainId).HasComment("源单主表ID");
            entity.Property(e => e.SourceOrderSubId).HasComment("源单子表ID");
            entity.Property(e => e.Status).HasComment("单据状态");
            entity.Property(e => e.SupplierId).HasComment("供应商ID");
            entity.Property(e => e.TaxRate)
                .HasComment("税率")
                .HasColumnType("decimal(18, 6)");
        });

        modelBuilder.Entity<EdiForecastInformation>(entity =>
        {
            entity.ToTable("EDI_ForecastInformation", tb => tb.HasComment("预测信息表"));

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_EDI_ForecastInformation_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.InformationDate)
                .HasComment("日期")
                .HasDefaultValueSql("('')", "DF_EDI_ForecastInformation_InformationDate");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_EDI_ForecastInformation_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.MaterialId).HasComment("物料ID");
            entity.Property(e => e.Moq)
                .HasComment("起订点")
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("MOQ");
            entity.Property(e => e.Project)
                .HasMaxLength(150)
                .HasComment("项目号")
                .HasDefaultValue("", "DF_EDI_ForecastInformation_Project");
            entity.Property(e => e.Quantity)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_EDI_ForecastInformation_Remark");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
            entity.Property(e => e.SupplierId).HasComment("供应商ID");
            entity.Property(e => e.Version)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_EDI_ForecastInformation_Version");
        });

        modelBuilder.Entity<EdiForecastSchedule>(entity =>
        {
            entity.ToTable("EDI_ForecastSchedule", tb => tb.HasComment("预测计划表"));

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.BillCode)
                .HasMaxLength(150)
                .HasComment("单号")
                .HasDefaultValue("", "DF_EDI_ForecastSchedule_BillCode");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_EDI_ForecastSchedule_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.ForecastDate)
                .HasComment("预测日期")
                .HasDefaultValueSql("('')", "DF_EDI_ForecastSchedule_ForecastDate");
            entity.Property(e => e.ForecastQuantity)
                .HasComment("预测数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_EDI_ForecastSchedule_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.MaterialId).HasComment("物料ID");
            entity.Property(e => e.Project)
                .HasMaxLength(150)
                .HasComment("项目号")
                .HasDefaultValue("", "DF_EDI_ForecastSchedule_Project");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_EDI_ForecastSchedule_Remark");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
        });

        modelBuilder.Entity<EdiReturnGoodsMain>(entity =>
        {
            entity.ToTable("EDI_ReturnGoodsMain", tb => tb.HasComment("退货单"));

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.BillCode)
                .HasMaxLength(150)
                .HasComment("单据编码")
                .HasDefaultValue("", "DF_EDI_ReturnGoodsMain_BillCode");
            entity.Property(e => e.BillDate)
                .HasComment("退货时间")
                .HasDefaultValueSql("(getdate())", "DF_EDI_ReturnGoodsMain_BillDate");
            entity.Property(e => e.BillTypeId).HasComment("单据类型ID");
            entity.Property(e => e.Contact)
                .HasMaxLength(150)
                .HasComment("联系方式")
                .HasDefaultValue("", "DF_EDI_ReturnGoodsMain_Contact");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_EDI_ReturnGoodsMain_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.EmployeeId)
                .HasComment("退货人ID")
                .HasDefaultValue(0L, "DF_EDI_ReturnGoodsMain_EmployId");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_EDI_ReturnGoodsMain_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.LogisticsInfo)
                .HasMaxLength(150)
                .HasComment("物流信息")
                .HasDefaultValue("", "DF_EDI_ReturnGoodsMain_LogisticsInfo");
            entity.Property(e => e.OutWareHouseId).HasComment("退货仓库");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_EDI_ReturnGoodsMain_Remark");
            entity.Property(e => e.Status).HasComment("单据状态");
            entity.Property(e => e.SupplierAddressId).HasComment("供应商地址ID");
            entity.Property(e => e.SupplierId).HasComment("供应商ID");
        });

        modelBuilder.Entity<EdiReturnGoodsSub>(entity =>
        {
            entity.ToTable("EDI_ReturnGoodsSub", tb => tb.HasComment("退货单子表"));

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.BoxsQuantity)
                .HasComment("退货箱数")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_EDI_ReturnGoodsSub_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_EDI_ReturnGoodsSub_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.MainId).HasComment("退货单主表ID");
            entity.Property(e => e.MaterialId).HasComment("物料ID");
            entity.Property(e => e.Quantity)
                .HasComment("退货数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Reason)
                .HasMaxLength(150)
                .HasComment("退货原因")
                .HasDefaultValue("", "DF_EDI_ReturnGoodsSub_Reason");
            entity.Property(e => e.ReceiveBoxsQuantity)
                .HasComment("接收箱数")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.ReceiveQuantity)
                .HasComment("接收数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_EDI_ReturnGoodsSub_Remark");
            entity.Property(e => e.Status).HasComment("单据状态");
        });

        modelBuilder.Entity<EdiReturnGoodsSubActual>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("EDI_ReturnGoodsSubActual");

            entity.Property(e => e.Barcode)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasComment("物料条码");
            entity.Property(e => e.BatchNum)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("批次");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_EDI_ReturnGoodsSubActual_CreateDate");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.Id).HasComment("主键");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_EDI_ReturnGoodsSubActual_LastUpdateDate");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Level).HasComment("条码层级");
            entity.Property(e => e.MainId).HasComment("收获单Id");
            entity.Property(e => e.MaterialId).HasComment("物料id");
            entity.Property(e => e.MinPackage)
                .HasComment("包装量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Quantity)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.SubId).HasComment("收货单子表ID");
            entity.Property(e => e.SupplierId).HasComment("供应商ID");
            entity.Property(e => e.Template)
                .HasMaxLength(150)
                .HasComment("打印模板")
                .HasDefaultValue("", "DF_EDI_ReturnGoodsSubActual_Template");
            entity.Property(e => e.WareHouseId).HasComment("仓库");
        });

        modelBuilder.Entity<EdiSettlementMain>(entity =>
        {
            entity.ToTable("EDI_SettlementMain", tb => tb.HasComment("结算表"));

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.Appendix)
                .HasComment("附件")
                .HasDefaultValue("", "DF_EDI_SettlementMain_Appendix");
            entity.Property(e => e.BillCode)
                .HasMaxLength(150)
                .HasComment("单据编码")
                .HasDefaultValue("", "DF_EDI_SettlementMain_BillCode");
            entity.Property(e => e.BillDate)
                .HasComment("单据日期")
                .HasDefaultValueSql("(getdate())", "DF_EDI_SettlementMain_BillDate");
            entity.Property(e => e.BillTypeId).HasComment("单据类型ID");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_EDI_SettlementMain_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.EndTime)
                .HasDefaultValueSql("(getdate())", "DF_EDI_SettlementMain_EndTime")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_EDI_SettlementMain_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_EDI_SettlementMain_Remark");
            entity.Property(e => e.StartTime)
                .HasDefaultValueSql("(getdate())", "DF_EDI_SettlementMain_StartTime")
                .HasColumnType("datetime");
            entity.Property(e => e.Status).HasComment("单据状态");
            entity.Property(e => e.SupplierId).HasComment("供应商ID");
        });

        modelBuilder.Entity<EdiSettlementSub>(entity =>
        {
            entity.ToTable("EDI_SettlementSub", tb => tb.HasComment("结算表子表"));

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.Asncode)
                .HasMaxLength(150)
                .HasComment("ASN号")
                .HasDefaultValue("", "DF_EDI_SettlementSub_ASNCode")
                .HasColumnName("ASNCode");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_EDI_SettlementSub_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.DeliveryNo)
                .HasMaxLength(150)
                .HasComment("快递单号")
                .HasDefaultValue("", "DF_EDI_SettlementSub_DeliveryNo");
            entity.Property(e => e.InvoiceNo)
                .HasMaxLength(150)
                .HasComment("发票号")
                .HasDefaultValue("", "DF_EDI_SettlementSub_InvoiceNo");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_EDI_SettlementSub_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.MainId).HasComment("结算表主表ID");
            entity.Property(e => e.MaterialId).HasComment("物料ID");
            entity.Property(e => e.PackAppendix)
                .HasComment("附件")
                .HasDefaultValue("", "DF_EDI_SettlementSub_PackAppendix");
            entity.Property(e => e.Price)
                .HasComment("单价")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.PurchaseOrderSubId).HasComment("采购订单子表ID");
            entity.Property(e => e.Quantity)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_EDI_SettlementSub_Remark");
            entity.Property(e => e.Status).HasComment("单据状态");
            entity.Property(e => e.TaxRate)
                .HasComment("税率")
                .HasColumnType("decimal(18, 6)");
        });

        modelBuilder.Entity<EventCategory>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Event_Category");

            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasDefaultValue("");
        });

        modelBuilder.Entity<FacilityFacilityInfo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Facility_Information");

            entity.ToTable("Facility_FacilityInfo");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.AssetNumber)
                .HasMaxLength(150)
                .HasComment("资产编号")
                .HasDefaultValue("", "DF__Facility___Asset__69E6AD86");
            entity.Property(e => e.BuyDate)
                .HasComment("购买日期")
                .HasDefaultValueSql("(getdate())", "DF_Facility_FacilityInfo_OverhaulDate3");
            entity.Property(e => e.ClassId).HasComment("设备分类");
            entity.Property(e => e.Code)
                .HasMaxLength(150)
                .HasComment("设备编号")
                .HasDefaultValue("", "DF__Facility_I__Code__6521F869");
            entity.Property(e => e.CollectionDate)
                .HasComment("领用日期")
                .HasDefaultValueSql("(getdate())", "DF_Facility_FacilityInfo_CreateDate2");
            entity.Property(e => e.CountryManufacturer)
                .HasMaxLength(150)
                .HasComment("制造国")
                .HasDefaultValue("", "DF_Facility_FacilityInfo_Manufacturer1");
            entity.Property(e => e.CreateDate).HasDefaultValueSql("(getdate())", "DF__Facility___Creat__75586032");
            entity.Property(e => e.DateProduction)
                .HasComment("出厂日期")
                .HasDefaultValueSql("(getdate())", "DF_Facility_FacilityInfo_CreateDate1");
            entity.Property(e => e.DeptId).HasComment("部门");
            entity.Property(e => e.Describe)
                .HasMaxLength(150)
                .HasComment("说明")
                .HasDefaultValue("", "DF_Facility_FacilityInfo_Specs3");
            entity.Property(e => e.DeviceDescription)
                .HasMaxLength(500)
                .HasComment("设备描述")
                .HasDefaultValueSql("((0))", "DF_Facility_FacilityInfo_Specs2_2");
            entity.Property(e => e.Drawings)
                .HasMaxLength(150)
                .HasComment("设备图纸")
                .HasDefaultValue("", "DF_Facility_FacilityInfo_Specs2_1");
            entity.Property(e => e.DropArea)
                .HasMaxLength(150)
                .HasComment("放置区域")
                .HasDefaultValueSql("((0))", "DF_Facility_FacilityInfo_Specs4_1");
            entity.Property(e => e.EvaluationValue)
                .HasComment("评估值")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.FactoryNumber)
                .HasMaxLength(150)
                .HasComment("出厂编号")
                .HasDefaultValue("", "DF_Facility_FacilityInfo_Specs1_1");
            entity.Property(e => e.Grade)
                .HasMaxLength(150)
                .HasComment("保养等级")
                .HasDefaultValueSql("((0))", "DF_Facility_FacilityInfo_Type1");
            entity.Property(e => e.HalfYearCycle)
                .HasComment("半年保养周期")
                .HasDefaultValue(180, "DF_Facility_FacilityInfo_MonthCycle1");
            entity.Property(e => e.HalfYearDate)
                .HasComment("半年保养日期")
                .HasDefaultValueSql("(getdate())", "DF_Facility_FacilityInfo_WeekDate3");
            entity.Property(e => e.HalfYearTemplateId).HasComment("半年保养模板");
            entity.Property(e => e.InspectionTemplateId).HasComment("检验模板");
            entity.Property(e => e.LastMaintenanceDate)
                .HasComment("设备最后维护时间")
                .HasDefaultValueSql("(getdate())", "DF_Facility_FacilityInfo_ValueAddedDate1");
            entity.Property(e => e.LastUpdateDate).HasDefaultValueSql("(getdate())", "DF__Facility___LastU__7740A8A4");
            entity.Property(e => e.MachineRange)
                .HasMaxLength(150)
                .HasComment("加工范围")
                .HasDefaultValue("", "DF_Facility_FacilityInfo_Specs1_3");
            entity.Property(e => e.Manufacturer)
                .HasMaxLength(150)
                .HasComment("制造厂商")
                .HasDefaultValue("", "DF_Facility_FacilityInfo_Model1");
            entity.Property(e => e.Model)
                .HasMaxLength(150)
                .HasComment("设备型号")
                .HasDefaultValue("", "DF__Facility___Model__670A40DB");
            entity.Property(e => e.MonthCycle)
                .HasComment("月保养周期")
                .HasDefaultValue(30, "DF_Facility_FacilityInfo_MonthCycle");
            entity.Property(e => e.MonthDate)
                .HasComment("月保养日期")
                .HasDefaultValueSql("(getdate())", "DF_Facility_FacilityInfo_WeekDate1");
            entity.Property(e => e.MonthTemplateId).HasComment("月保养模板");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasComment("设备名称")
                .HasDefaultValue("", "DF__Facility_I__Name__66161CA2");
            entity.Property(e => e.OriginalValue)
                .HasComment("原值")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.OverhaulDate)
                .HasComment("大修日期")
                .HasDefaultValueSql("(getdate())", "DF_Facility_FacilityInfo_DateProduction1");
            entity.Property(e => e.PeriodDepreciation)
                .HasMaxLength(150)
                .HasComment("折旧年限")
                .HasDefaultValue("", "DF_Facility_FacilityInfo_Model1_1");
            entity.Property(e => e.Project)
                .HasMaxLength(500)
                .HasComment("评估值")
                .HasDefaultValueSql("((0))", "DF_Facility_FacilityInfo_Specs3_1")
                .HasColumnName("project");
            entity.Property(e => e.PurchaseNature)
                .HasMaxLength(150)
                .HasComment("购买性质")
                .HasDefaultValue("", "DF_Facility_FacilityInfo_MachineRange1");
            entity.Property(e => e.Quantity)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.QuarterlyCycle)
                .HasComment("季保养周期")
                .HasDefaultValue(30, "DF_Facility_FacilityInfo_MonthCycle1_1");
            entity.Property(e => e.QuarterlyDate)
                .HasComment("季保养日期")
                .HasDefaultValueSql("(getdate())", "DF_Facility_FacilityInfo_WeekDate2");
            entity.Property(e => e.QuarterlyTemplateId).HasComment("季保养模板");
            entity.Property(e => e.Recipient)
                .HasMaxLength(150)
                .HasComment("领用人")
                .HasDefaultValueSql("((0))", "DF_Facility_FacilityInfo_Grade1");
            entity.Property(e => e.Remark)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF__Facility___Remar__727BF387");
            entity.Property(e => e.RunStatus).HasComment("运行状态");
            entity.Property(e => e.Seal)
                .HasMaxLength(150)
                .HasComment("密封")
                .HasDefaultValueSql("((0))", "DF_Facility_FacilityInfo_Grade2");
            entity.Property(e => e.Size)
                .HasMaxLength(150)
                .HasComment("尺寸")
                .HasDefaultValue("", "DF_Facility_FacilityInfo_Specs2");
            entity.Property(e => e.Status).HasComment("使用状态");
            entity.Property(e => e.SunCycle)
                .HasComment("日保养周期")
                .HasDefaultValue(7, "DF_Facility_FacilityInfo_WeekCycle1");
            entity.Property(e => e.SunDate)
                .HasComment("日保养日期")
                .HasDefaultValueSql("(getdate())", "DF_Facility_FacilityInfo_ManufactureDate1");
            entity.Property(e => e.SunTemplateId).HasComment("日保养模板");
            entity.Property(e => e.TensileValue)
                .HasComment("设定拉力值")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Type)
                .HasMaxLength(150)
                .HasComment("设备类型")
                .HasDefaultValueSql("((0))", "DF_Facility_FacilityInfo_Specs1_5");
            entity.Property(e => e.UnitId).HasComment("单位");
            entity.Property(e => e.UpdateDate)
                .HasComment("台账更新日期")
                .HasDefaultValueSql("(getdate())", "DF_Facility_FacilityInfo_ValueAddedDate2");
            entity.Property(e => e.UseDate)
                .HasComment("使用日期")
                .HasDefaultValueSql("(getdate())", "DF_Facility_FacilityInfo_OverhaulDate2");
            entity.Property(e => e.UseStatus).HasComment("使用状态");
            entity.Property(e => e.ValidateTemplateId).HasComment("验证模板");
            entity.Property(e => e.ValueAdded)
                .HasMaxLength(150)
                .HasComment("设备增值价值")
                .HasDefaultValue("", "DF_Facility_FacilityInfo_MachineRange3");
            entity.Property(e => e.ValueAddedDate)
                .HasComment("增值日期")
                .HasDefaultValueSql("(getdate())", "DF_Facility_FacilityInfo_OverhaulDate1");
            entity.Property(e => e.ValueAddedDescription)
                .HasMaxLength(150)
                .HasComment("设备增值描述")
                .HasDefaultValue("", "DF_Facility_FacilityInfo_MachineRange2");
            entity.Property(e => e.VerificationCycle)
                .HasComment("验证周期")
                .HasDefaultValue(365, "DF_Facility_FacilityInfo_YearCycle1");
            entity.Property(e => e.VerificationDate)
                .HasComment("验证日期")
                .HasDefaultValueSql("(getdate())", "DF_Facility_FacilityInfo_CreateDate1_1");
            entity.Property(e => e.Voltage)
                .HasMaxLength(150)
                .HasComment("电压")
                .HasDefaultValue("", "DF_Facility_FacilityInfo_Specs4");
            entity.Property(e => e.WeekCycle)
                .HasComment("周保养周期")
                .HasDefaultValue(7, "DF_Facility_FacilityInfo_WeekCycle");
            entity.Property(e => e.WeekDate)
                .HasComment("周保养日期")
                .HasDefaultValueSql("(getdate())", "DF_Facility_FacilityInfo_SunDate1");
            entity.Property(e => e.WeekTemplateId).HasComment("周保养模板");
            entity.Property(e => e.Weight)
                .HasMaxLength(150)
                .HasComment("重量")
                .HasDefaultValue("", "DF_Facility_FacilityInfo_Specs1_2");
            entity.Property(e => e.YearCycle)
                .HasComment("年保养周期")
                .HasDefaultValue(365, "DF_Facility_FacilityInfo_MonthCycle2");
            entity.Property(e => e.YearDate)
                .HasComment("年保养日期")
                .HasDefaultValueSql("(getdate())", "DF_Facility_FacilityInfo_WeekDate4");
            entity.Property(e => e.YearTemplateId).HasComment("年保养模板");
        });

        modelBuilder.Entity<FacilityFacilityInfoType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Facility_InformationType");

            entity.ToTable("Facility_FacilityInfoType");

            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasDefaultValue("");
            entity.Property(e => e.CreateDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.LastUpdateDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasDefaultValue("");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("");
        });

        modelBuilder.Entity<GyCzygl>(entity =>
        {
            entity.HasKey(e => e.Czybm);

            entity.ToTable("Gy_Czygl");

            entity.Property(e => e.Czybm)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.AuthorityId)
                .HasMaxLength(8000)
                .IsUnicode(false)
                .HasColumnName("AuthorityID");
            entity.Property(e => e.Czmm)
                .HasMaxLength(60)
                .IsFixedLength();
            entity.Property(e => e.Czymc)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasDefaultValue("", "DF_Gy_Czygl_Czymc123");
            entity.Property(e => e.Explain).HasMaxLength(40);
            entity.Property(e => e.Groups)
                .HasMaxLength(5000)
                .IsUnicode(false);
            entity.Property(e => e.HarrivalDate).HasColumnName("HArrivalDate");
            entity.Property(e => e.HclassId).HasColumnName("HClassID");
            entity.Property(e => e.HpersonId).HasColumnName("HPersonID");
            entity.Property(e => e.HshiftId).HasColumnName("HShiftID");
            entity.Property(e => e.Hstopflag).HasColumnName("HStopflag");
            entity.Property(e => e.Htype)
                .HasMaxLength(5000)
                .IsUnicode(false)
                .HasColumnName("HType");
            entity.Property(e => e.ManagerFlag).HasDefaultValue(false, "DF_Gy_Czygl_ManagerFlag123");
            entity.Property(e => e.Xgrq).HasColumnType("datetime");
        });

        modelBuilder.Entity<GyVDate>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Gy_v_Date");

            entity.Property(e => e.Hdate)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("HDate");
        });

        modelBuilder.Entity<GyVMaterial>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("gy_v_Material");

            entity.Property(e => e.HStopflag).HasColumnName("hStopflag");
            entity.Property(e => e.Hcusname)
                .HasMaxLength(150)
                .HasColumnName("hcusname");
            entity.Property(e => e.HinvSortNumber)
                .HasMaxLength(20)
                .HasColumnName("HInvSortNumber");
            entity.Property(e => e.HinvsortId).HasColumnName("HinvsortID");
            entity.Property(e => e.HinvsortName)
                .HasMaxLength(30)
                .HasColumnName("HInvsortName");
            entity.Property(e => e.HitemType)
                .HasMaxLength(20)
                .HasColumnName("HItemType");
            entity.Property(e => e.Hitemid).HasColumnName("hitemid");
            entity.Property(e => e.Hminpackage)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HMinpackage");
            entity.Property(e => e.Hname)
                .HasMaxLength(150)
                .HasColumnName("hname");
            entity.Property(e => e.Hnumber)
                .HasMaxLength(50)
                .HasColumnName("hnumber");
            entity.Property(e => e.Hremark)
                .HasMaxLength(150)
                .HasColumnName("HRemark");
            entity.Property(e => e.Hremark1)
                .HasMaxLength(150)
                .HasColumnName("hremark1");
            entity.Property(e => e.Hremark2)
                .HasMaxLength(150)
                .HasColumnName("hremark2");
            entity.Property(e => e.Hremark3)
                .HasMaxLength(150)
                .HasColumnName("hremark3");
            entity.Property(e => e.HunitName)
                .HasMaxLength(50)
                .HasColumnName("HUnitName");
            entity.Property(e => e.Hunitid).HasColumnName("HUnitid");
            entity.Property(e => e.Hwhposition)
                .HasMaxLength(150)
                .HasColumnName("HWHPosition");
            entity.Property(e => e.IsZl).HasColumnName("IsZL");
            entity.Property(e => e.Model).HasMaxLength(150);
        });

        modelBuilder.Entity<GyVMaterialCut>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("gy_v_Material_Cut");

            entity.Property(e => e.Hcusname)
                .HasMaxLength(150)
                .HasColumnName("hcusname");
            entity.Property(e => e.HinvSortNumber)
                .HasMaxLength(20)
                .HasColumnName("HInvSortNumber");
            entity.Property(e => e.HinvsortId).HasColumnName("HinvsortID");
            entity.Property(e => e.HinvsortName)
                .HasMaxLength(30)
                .HasColumnName("HInvsortName");
            entity.Property(e => e.HitemType)
                .HasMaxLength(20)
                .HasColumnName("HItemType");
            entity.Property(e => e.Hitemid).HasColumnName("hitemid");
            entity.Property(e => e.Hminpackage)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HMinpackage");
            entity.Property(e => e.Hname)
                .HasMaxLength(150)
                .HasColumnName("hname");
            entity.Property(e => e.Hnumber)
                .HasMaxLength(50)
                .HasColumnName("hnumber");
            entity.Property(e => e.Hremark)
                .HasMaxLength(150)
                .HasColumnName("HRemark");
            entity.Property(e => e.Hremark1)
                .HasMaxLength(150)
                .HasColumnName("hremark1");
            entity.Property(e => e.Hremark2)
                .HasMaxLength(150)
                .HasColumnName("hremark2");
            entity.Property(e => e.Hremark3)
                .HasMaxLength(150)
                .HasColumnName("hremark3");
            entity.Property(e => e.HstopFlag).HasColumnName("HStopFlag");
            entity.Property(e => e.HunitName)
                .HasMaxLength(50)
                .HasColumnName("HUnitName");
            entity.Property(e => e.Hunitid).HasColumnName("HUnitid");
            entity.Property(e => e.Hwhposition)
                .HasMaxLength(150)
                .HasColumnName("HWHPosition");
            entity.Property(e => e.IsZl).HasColumnName("IsZL");
        });

        modelBuilder.Entity<GyVMaterialWeld>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("gy_v_Material_Weld");

            entity.Property(e => e.Hcusname)
                .HasMaxLength(150)
                .HasColumnName("hcusname");
            entity.Property(e => e.HinvSortNumber)
                .HasMaxLength(20)
                .HasColumnName("HInvSortNumber");
            entity.Property(e => e.HinvsortId).HasColumnName("HinvsortID");
            entity.Property(e => e.HinvsortName)
                .HasMaxLength(30)
                .HasColumnName("HInvsortName");
            entity.Property(e => e.HitemType)
                .HasMaxLength(20)
                .HasColumnName("HItemType");
            entity.Property(e => e.Hitemid).HasColumnName("hitemid");
            entity.Property(e => e.Hminpackage)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HMinpackage");
            entity.Property(e => e.Hname)
                .HasMaxLength(150)
                .HasColumnName("hname");
            entity.Property(e => e.Hnumber)
                .HasMaxLength(50)
                .HasColumnName("hnumber");
            entity.Property(e => e.Hremark)
                .HasMaxLength(150)
                .HasColumnName("HRemark");
            entity.Property(e => e.Hremark1)
                .HasMaxLength(150)
                .HasColumnName("hremark1");
            entity.Property(e => e.Hremark2)
                .HasMaxLength(150)
                .HasColumnName("hremark2");
            entity.Property(e => e.Hremark3)
                .HasMaxLength(150)
                .HasColumnName("hremark3");
            entity.Property(e => e.HstopFlag).HasColumnName("HStopFlag");
            entity.Property(e => e.HunitName)
                .HasMaxLength(50)
                .HasColumnName("HUnitName");
            entity.Property(e => e.Hunitid).HasColumnName("HUnitid");
            entity.Property(e => e.Hwhposition)
                .HasMaxLength(150)
                .HasColumnName("HWHPosition");
            entity.Property(e => e.IsZl).HasColumnName("IsZL");
        });

        modelBuilder.Entity<GyVResource>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Gy_v_Resource");

            entity.Property(e => e.HarpositionId).HasColumnName("HARPositionID");
            entity.Property(e => e.HconfirmStock).HasColumnName("HConfirmStock");
            entity.Property(e => e.HcurDxBarcode)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("HCurDX_barcode");
            entity.Property(e => e.HcurDzLBarcode)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("HCurDZ_L_barcode");
            entity.Property(e => e.HcurDzRBarcode)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("HCurDZ_r_barcode");
            entity.Property(e => e.HcurMfsLBarcode)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("HCurMFS_L_barcode");
            entity.Property(e => e.HcurMfsRBarcode)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("HCurMFS_r_barcode");
            entity.Property(e => e.HcurMjLBarcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("HCurMj_L_barcode");
            entity.Property(e => e.HcurMjRBarcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("HCurMj_r_barcode");
            entity.Property(e => e.HdeptName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("HDeptName");
            entity.Property(e => e.HdeptNumber)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("HDeptNumber");
            entity.Property(e => e.HdxId).HasColumnName("HDX_ID");
            entity.Property(e => e.HdxName)
                .HasMaxLength(150)
                .HasColumnName("HDX_Name");
            entity.Property(e => e.HdxNumber)
                .HasMaxLength(50)
                .HasColumnName("HDX_Number");
            entity.Property(e => e.HdzLid).HasColumnName("HDZ_LID");
            entity.Property(e => e.HdzLname)
                .HasMaxLength(150)
                .HasColumnName("HDZ_LName");
            entity.Property(e => e.HdzLnumber)
                .HasMaxLength(50)
                .HasColumnName("HDZ_LNumber");
            entity.Property(e => e.HdzRid).HasColumnName("HDZ_RID");
            entity.Property(e => e.HdzRname)
                .HasMaxLength(150)
                .HasColumnName("HDZ_RName");
            entity.Property(e => e.HdzRnumber)
                .HasMaxLength(50)
                .HasColumnName("HDZ_RNumber");
            entity.Property(e => e.Hexplain)
                .HasMaxLength(50)
                .HasColumnName("HExplain");
            entity.Property(e => e.HinterId).HasColumnName("HInterID");
            entity.Property(e => e.HlastUpdateQtyMould1).HasColumnName("HLastUpdateQty_Mould1");
            entity.Property(e => e.HlastUpdateQtyMould2).HasColumnName("HLastUpdateQty_Mould2");
            entity.Property(e => e.HlastUpdateTimeMould1)
                .HasColumnType("datetime")
                .HasColumnName("HLastUpdateTime_Mould1");
            entity.Property(e => e.HlastUpdateTimeMould2)
                .HasColumnType("datetime")
                .HasColumnName("HLastUpdateTime_Mould2");
            entity.Property(e => e.HlastupdateqtyDx).HasColumnName("hlastupdateqty_dx");
            entity.Property(e => e.HlastupdateqtyDz1).HasColumnName("hlastupdateqty_dz1");
            entity.Property(e => e.HlastupdateqtyDz2).HasColumnName("hlastupdateqty_dz2");
            entity.Property(e => e.HlastupdateqtyMfs1).HasColumnName("hlastupdateqty_mfs1");
            entity.Property(e => e.HlastupdateqtyMfs2).HasColumnName("hlastupdateqty_mfs2");
            entity.Property(e => e.HlastupdatetimeDx)
                .HasColumnType("datetime")
                .HasColumnName("hlastupdatetime_dx");
            entity.Property(e => e.HlastupdatetimeDz1)
                .HasColumnType("datetime")
                .HasColumnName("hlastupdatetime_dz1");
            entity.Property(e => e.HlastupdatetimeDz2)
                .HasColumnType("datetime")
                .HasColumnName("hlastupdatetime_dz2");
            entity.Property(e => e.HlastupdatetimeMfs1)
                .HasColumnType("datetime")
                .HasColumnName("hlastupdatetime_mfs1");
            entity.Property(e => e.HlastupdatetimeMfs2)
                .HasColumnType("datetime")
                .HasColumnName("hlastupdatetime_mfs2");
            entity.Property(e => e.HmfsLid).HasColumnName("HMFS_LID");
            entity.Property(e => e.HmfsLname)
                .HasMaxLength(150)
                .HasColumnName("HMFS_Lname");
            entity.Property(e => e.HmfsLnumber)
                .HasMaxLength(50)
                .HasColumnName("HMFS_LNumber");
            entity.Property(e => e.HmfsRid).HasColumnName("HMFS_RID");
            entity.Property(e => e.HmfsRname)
                .HasMaxLength(150)
                .HasColumnName("HMFS_RName");
            entity.Property(e => e.HmfsRnumber)
                .HasMaxLength(50)
                .HasColumnName("HMFS_RNumber");
            entity.Property(e => e.HmjLid).HasColumnName("HMJ_LID");
            entity.Property(e => e.HmjLnumber)
                .HasMaxLength(150)
                .HasColumnName("HMJ_LNumber");
            entity.Property(e => e.HmjRid).HasColumnName("HMJ_RID");
            entity.Property(e => e.HmjRnumber)
                .HasMaxLength(150)
                .HasColumnName("HMJ_RNumber");
            entity.Property(e => e.Hname)
                .HasMaxLength(150)
                .HasColumnName("HName");
            entity.Property(e => e.Hnumber)
                .HasMaxLength(150)
                .HasColumnName("HNumber");
            entity.Property(e => e.Hoperator)
                .HasMaxLength(150)
                .HasColumnName("HOperator");
            entity.Property(e => e.HpositionId).HasColumnName("HPositionID");
            entity.Property(e => e.HprocName)
                .HasMaxLength(50)
                .HasColumnName("HProcName");
            entity.Property(e => e.HprocNumber)
                .HasMaxLength(50)
                .HasColumnName("HProcNumber");
            entity.Property(e => e.Hproportion)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HProportion");
            entity.Property(e => e.Hremark)
                .HasMaxLength(150)
                .HasColumnName("HRemark");
            entity.Property(e => e.Hstopflag).HasColumnName("HStopflag");
            entity.Property(e => e.Htype).HasColumnName("HType");
            entity.Property(e => e.HworkCenterName)
                .HasMaxLength(50)
                .HasColumnName("HWorkCenterName");
            entity.Property(e => e.HworkCenterNumber)
                .HasMaxLength(50)
                .HasColumnName("HWorkCenterNumber");
            entity.Property(e => e.HworkTimes)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("HWorkTimes");
            entity.Property(e => e.KomaxPara).HasColumnName("KOMAX_Para");
        });

        modelBuilder.Entity<GyVResourceStatus>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Gy_V_ResourceStatus");

            entity.Property(e => e.HcurDxBarcode)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("HCurDX_barcode");
            entity.Property(e => e.HcurDzLBarcode)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("HCurDZ_L_barcode");
            entity.Property(e => e.HcurDzRBarcode)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("HCurDZ_r_barcode");
            entity.Property(e => e.HcurMfsLBarcode)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("HCurMFS_L_barcode");
            entity.Property(e => e.HcurMfsRBarcode)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("HCurMFS_r_barcode");
            entity.Property(e => e.HcurMjLBarcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("HCurMj_L_barcode");
            entity.Property(e => e.HcurMjRBarcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("HCurMj_r_barcode");
            entity.Property(e => e.HdxId).HasColumnName("HDX_ID");
            entity.Property(e => e.HdxName)
                .HasMaxLength(150)
                .HasColumnName("HDX_Name");
            entity.Property(e => e.HdxNumber)
                .HasMaxLength(50)
                .HasColumnName("HDX_Number");
            entity.Property(e => e.HdzLid).HasColumnName("HDZ_LID");
            entity.Property(e => e.HdzLname)
                .HasMaxLength(150)
                .HasColumnName("HDZ_LName");
            entity.Property(e => e.HdzLnumber)
                .HasMaxLength(50)
                .HasColumnName("HDZ_LNumber");
            entity.Property(e => e.HdzRid).HasColumnName("HDZ_RID");
            entity.Property(e => e.HdzRname)
                .HasMaxLength(150)
                .HasColumnName("HDZ_RName");
            entity.Property(e => e.HdzRnumber)
                .HasMaxLength(50)
                .HasColumnName("HDZ_RNumber");
            entity.Property(e => e.HlastUpdateQtyMould1).HasColumnName("HLastUpdateQty_Mould1");
            entity.Property(e => e.HlastUpdateQtyMould2).HasColumnName("HLastUpdateQty_Mould2");
            entity.Property(e => e.HlastUpdateTimeMould1)
                .HasColumnType("datetime")
                .HasColumnName("HLastUpdateTime_Mould1");
            entity.Property(e => e.HlastUpdateTimeMould2)
                .HasColumnType("datetime")
                .HasColumnName("HLastUpdateTime_Mould2");
            entity.Property(e => e.HlastupdateqtyDx).HasColumnName("hlastupdateqty_dx");
            entity.Property(e => e.HlastupdateqtyDz1).HasColumnName("hlastupdateqty_dz1");
            entity.Property(e => e.HlastupdateqtyDz2).HasColumnName("hlastupdateqty_dz2");
            entity.Property(e => e.HlastupdateqtyMfs1).HasColumnName("hlastupdateqty_mfs1");
            entity.Property(e => e.HlastupdateqtyMfs2).HasColumnName("hlastupdateqty_mfs2");
            entity.Property(e => e.HlastupdatetimeDx)
                .HasColumnType("datetime")
                .HasColumnName("hlastupdatetime_dx");
            entity.Property(e => e.HlastupdatetimeDz1)
                .HasColumnType("datetime")
                .HasColumnName("hlastupdatetime_dz1");
            entity.Property(e => e.HlastupdatetimeDz2)
                .HasColumnType("datetime")
                .HasColumnName("hlastupdatetime_dz2");
            entity.Property(e => e.HlastupdatetimeMfs1)
                .HasColumnType("datetime")
                .HasColumnName("hlastupdatetime_mfs1");
            entity.Property(e => e.HlastupdatetimeMfs2)
                .HasColumnType("datetime")
                .HasColumnName("hlastupdatetime_mfs2");
            entity.Property(e => e.HmfsLid).HasColumnName("HMFS_LID");
            entity.Property(e => e.HmfsLname)
                .HasMaxLength(150)
                .HasColumnName("HMFS_Lname");
            entity.Property(e => e.HmfsLnumber)
                .HasMaxLength(50)
                .HasColumnName("HMFS_LNumber");
            entity.Property(e => e.HmfsRid).HasColumnName("HMFS_RID");
            entity.Property(e => e.HmfsRname)
                .HasMaxLength(150)
                .HasColumnName("HMFS_RName");
            entity.Property(e => e.HmfsRnumber)
                .HasMaxLength(50)
                .HasColumnName("HMFS_RNumber");
            entity.Property(e => e.HmjLid).HasColumnName("HMJ_LID");
            entity.Property(e => e.HmjLnumber)
                .HasMaxLength(150)
                .HasColumnName("HMJ_LNumber");
            entity.Property(e => e.HmjRid).HasColumnName("HMJ_RID");
            entity.Property(e => e.HmjRnumber)
                .HasMaxLength(150)
                .HasColumnName("HMJ_RNumber");
        });

        modelBuilder.Entity<Id>(entity =>
        {
            entity.HasNoKey();
        });

        modelBuilder.Entity<ImportInherBill>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Import_InherBill");

            entity.Property(e => e.BarCode).HasMaxLength(500);
            entity.Property(e => e.BillCode).HasMaxLength(500);
            entity.Property(e => e.CustomerCode).HasMaxLength(500);
            entity.Property(e => e.CustomerName).HasMaxLength(500);
            entity.Property(e => e.LotNumber).HasMaxLength(500);
            entity.Property(e => e.Model).HasMaxLength(500);
            entity.Property(e => e.Quantity).HasMaxLength(500);
            entity.Property(e => e.Unit).HasMaxLength(500);
        });

        modelBuilder.Entity<InspectionTemplateMain>(entity =>
        {
            entity.ToTable("Inspection_TemplateMain");

            entity.Property(e => e.BillCode)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Inspection_TemplateMain_BillCode");
            entity.Property(e => e.BillDate).HasDefaultValueSql("(getdate())", "DF_Inspection_TemplateMain_BillDate");
            entity.Property(e => e.CreateDate).HasDefaultValueSql("(getdate())", "DF__Inspectio__Creat__5D96B091");
            entity.Property(e => e.LastUpdateDate).HasDefaultValueSql("(getdate())", "DF__Inspectio__LastU__5F7EF903");
            entity.Property(e => e.Remark)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF__Inspectio__Remar__5ABA43E6");
        });

        modelBuilder.Entity<InspectionTemplateSub>(entity =>
        {
            entity.ToTable("Inspection_TemplateSub");

            entity.Property(e => e.CheckMethod)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Inspection_TemplateSub_CheckMethod");
            entity.Property(e => e.CreateDate).HasDefaultValueSql("(getdate())", "DF_Inspection_TemplateSub_CreateDate");
            entity.Property(e => e.Frequency)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Inspection_TemplateSub_Frequency");
            entity.Property(e => e.LastUpdateDate).HasDefaultValueSql("(getdate())", "DF_Inspection_TemplateSub_LastUpdateDate");
            entity.Property(e => e.MaxStdValue).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.MaxValue).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.MinStdValue).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.MinValue).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.Project)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Inspection_TemplateSub_Project");
            entity.Property(e => e.Remark)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Inspection_TemplateSub_Remark");
            entity.Property(e => e.StdValue).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.UpkeepMethod)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Inspection_TemplateSub_UpkeepMethod");
        });

        modelBuilder.Entity<InterfaceVHrwcscreateTask>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Interface_v_HRWCSCreateTask");

            entity.Property(e => e.FromStn).HasMaxLength(500);
            entity.Property(e => e.Info1)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Info2)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.TaskNo).HasMaxLength(150);
            entity.Property(e => e.ToStn).HasMaxLength(500);
            entity.Property(e => e.Wlcode)
                .HasMaxLength(500)
                .HasColumnName("WLCode");
        });

        modelBuilder.Entity<InterfaceVHrwcscreateTask0>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Interface_v_HRWCSCreateTask0");

            entity.Property(e => e.FromStn).HasMaxLength(500);
            entity.Property(e => e.Info1)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Info2)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.TaskNo).HasMaxLength(150);
            entity.Property(e => e.ToStn).HasMaxLength(500);
            entity.Property(e => e.Wlcode)
                .HasMaxLength(500)
                .HasColumnName("WLCode");
        });

        modelBuilder.Entity<InterfaceVHrwcscreateTask2>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Interface_v_HRWCSCreateTask2");

            entity.Property(e => e.FromStn).HasMaxLength(500);
            entity.Property(e => e.Info1)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Info2)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.TaskNo).HasMaxLength(150);
            entity.Property(e => e.ToStn).HasMaxLength(500);
            entity.Property(e => e.Wlcode)
                .HasMaxLength(500)
                .HasColumnName("WLCode");
        });

        modelBuilder.Entity<InterfaceVProductionMain>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Interface_v_ProductionMain");

            entity.Property(e => e.BusinessDate).HasColumnName("businessDate");
            entity.Property(e => e.CompleteDate).HasColumnName("completeDate");
            entity.Property(e => e.CompleteQty)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("completeQty");
            entity.Property(e => e.Direction)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("direction");
            entity.Property(e => e.Mocode)
                .HasMaxLength(150)
                .HasColumnName("MOCode");
            entity.Property(e => e.OrgCode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("orgCode");
            entity.Property(e => e.RcvDocType)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("rcvDocType");
            entity.Property(e => e.RcvLotNo)
                .HasMaxLength(500)
                .HasColumnName("rcvLotNo");
            entity.Property(e => e.Wh)
                .HasMaxLength(50)
                .HasColumnName("wh");
        });

        modelBuilder.Entity<InterfaceVPurchaseMain>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Interface_v_PurchaseMain");

            entity.Property(e => e.ArriveDate).HasColumnName("arriveDate");
            entity.Property(e => e.BusinessDate).HasColumnName("businessDate");
            entity.Property(e => e.IsInitEvaluation)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.OrgCode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("orgCode");
            entity.Property(e => e.RcvDocType)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("rcvDocType");
            entity.Property(e => e.SrcDocType)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("srcDocType");
            entity.Property(e => e.Supplier)
                .HasMaxLength(50)
                .HasColumnName("supplier");
        });

        modelBuilder.Entity<InterfaceVPurchaseOrderMain>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Interface_v_PurchaseOrderMain");

            entity.Property(e => e.ArriveDate).HasColumnName("arriveDate");
            entity.Property(e => e.BusinessDate).HasColumnName("businessDate");
            entity.Property(e => e.IsInitEvaluation)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.OrgCode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("orgCode");
            entity.Property(e => e.RcvDocType)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("rcvDocType");
            entity.Property(e => e.SrcDocType)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("srcDocType");
            entity.Property(e => e.Supplier)
                .HasMaxLength(50)
                .HasColumnName("supplier");
        });

        modelBuilder.Entity<InterfaceVPurchaseOrderSub>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Interface_v_PurchaseOrderSub");

            entity.Property(e => e.ArriveQtyTu)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("arriveQtyTU");
            entity.Property(e => e.EyeballingQtyTu)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("eyeballingQtyTU");
            entity.Property(e => e.ItemCode)
                .HasMaxLength(50)
                .HasColumnName("itemCode");
            entity.Property(e => e.ItemVersion)
                .HasMaxLength(150)
                .HasColumnName("itemVersion");
            entity.Property(e => e.PlanQtyTu)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("planQtyTU");
            entity.Property(e => e.RcvQtyTu)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("rcvQtyTU");
            entity.Property(e => e.SrcDocLineNo).HasColumnName("srcDocLineNo");
            entity.Property(e => e.SrcDocNo)
                .HasMaxLength(150)
                .HasColumnName("srcDocNo");
            entity.Property(e => e.SrcDocSubLineNo).HasColumnName("srcDocSubLineNo");
            entity.Property(e => e.SrcDocType)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("srcDocType");
            entity.Property(e => e.SrcDocVer)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("srcDocVer");
        });

        modelBuilder.Entity<InterfaceVPurchaseSub>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Interface_v_PurchaseSub");

            entity.Property(e => e.ArriveDate).HasColumnName("arriveDate");
            entity.Property(e => e.BusinessDate).HasColumnName("businessDate");
            entity.Property(e => e.Iqcflag).HasColumnName("IQCFlag");
            entity.Property(e => e.MCheckedTime).HasColumnName("m_checkedTime");
            entity.Property(e => e.MDeliveryQcqtyTu)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("m_deliveryQCQtyTU");
            entity.Property(e => e.MQCbillNo)
                .HasMaxLength(150)
                .HasColumnName("m_qCBillNo");
            entity.Property(e => e.MQCconclusion)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("m_qCConclusion");
            entity.Property(e => e.MQClotCode)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("m_qCLotCode");
            entity.Property(e => e.MQCqtyTu)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("m_qCQtyTU");
            entity.Property(e => e.MRtnDeductQtyTu).HasColumnName("m_rtnDeductQtyTU");
            entity.Property(e => e.MRtnFillQtyTu).HasColumnName("m_rtnFillQtyTU");
            entity.Property(e => e.SrcDocLineNo).HasColumnName("srcDocLineNo");
            entity.Property(e => e.SrcDocNo)
                .HasMaxLength(150)
                .HasColumnName("srcDocNo");
            entity.Property(e => e.Subid).HasColumnName("subid");
            entity.Property(e => e.TransQty)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("transQty");
            entity.Property(e => e.Wh)
                .HasMaxLength(50)
                .HasColumnName("wh");
            entity.Property(e => e.WhMan)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("whMan");
        });

        modelBuilder.Entity<InterfaceVRcsrecord>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Interface_v_RCSRecord");

            entity.Property(e => e.FromWareAreaCode).HasMaxLength(500);
            entity.Property(e => e.PackCode).HasMaxLength(500);
            entity.Property(e => e.TaskId).HasColumnName("TaskID");
            entity.Property(e => e.TaskType).HasMaxLength(500);
            entity.Property(e => e.ToWareAreaCode).HasMaxLength(500);
        });

        modelBuilder.Entity<InterfaceVRcsremovelocation>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Interface_v_RCSRemovelocation");

            entity.Property(e => e.TaskId).HasColumnName("TaskID");
        });

        modelBuilder.Entity<InterfaceVSaleErp>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Interface_v_SaleErp");

            entity.Property(e => e.ShipConfirmDate)
                .HasColumnType("datetime")
                .HasColumnName("shipConfirmDate");
            entity.Property(e => e.ShipDate).HasColumnName("shipDate");
            entity.Property(e => e.ShipDocTypeId)
                .HasMaxLength(16)
                .IsUnicode(false)
                .HasColumnName("shipDocTypeID");
        });

        modelBuilder.Entity<InterfaceVSaleErpSub>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Interface_v_SaleErpSub");

            entity.Property(e => e.CurShipQty1)
                .HasColumnType("decimal(38, 6)")
                .HasColumnName("curShipQty1");
            entity.Property(e => e.CurShipQty2)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("curShipQty2");
            entity.Property(e => e.CustomerPono)
                .HasMaxLength(150)
                .HasColumnName("customerPONo");
            entity.Property(e => e.ItemCode)
                .HasMaxLength(50)
                .HasColumnName("itemCode");
            entity.Property(e => e.ItemVersion)
                .HasMaxLength(150)
                .HasColumnName("itemVersion");
            entity.Property(e => e.LotCode)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("lotCode");
            entity.Property(e => e.Project)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("project");
            entity.Property(e => e.SAsn2)
                .HasMaxLength(150)
                .HasColumnName("sASN2");
            entity.Property(e => e.SOisConsign)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("sOIsConsign");
            entity.Property(e => e.SrcDocLineNo).HasColumnName("srcDocLineNo");
            entity.Property(e => e.SrcDocNo)
                .HasMaxLength(150)
                .HasColumnName("srcDocNo");
            entity.Property(e => e.SrcDocType)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("srcDocType");
            entity.Property(e => e.Stage)
                .HasMaxLength(150)
                .HasColumnName("stage");
            entity.Property(e => e.Wh)
                .HasMaxLength(50)
                .HasColumnName("wh");
        });

        modelBuilder.Entity<InterfaceVSaleMe>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Interface_v_SaleMes");

            entity.Property(e => e.BusinessDate).HasColumnName("businessDate");
            entity.Property(e => e.OrgCode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("orgCode");
            entity.Property(e => e.TransInDocType)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("transInDocType");
            entity.Property(e => e.TransferType)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("transferType");
            entity.Property(e => e.Wmsno)
                .HasMaxLength(150)
                .HasColumnName("WMSNo");
        });

        modelBuilder.Entity<InterfaceVSaleMessub>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Interface_v_SaleMESSub");

            entity.Property(e => e.CostUomqty)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("costUOMQty");
            entity.Property(e => e.ItemCode)
                .HasMaxLength(150)
                .HasColumnName("itemCode");
            entity.Property(e => e.ItemVersion)
                .HasMaxLength(150)
                .HasColumnName("itemVersion");
            entity.Property(e => e.TransInWh)
                .HasMaxLength(50)
                .HasColumnName("transInWh");
            entity.Property(e => e.TransOutWh)
                .HasMaxLength(50)
                .HasColumnName("transOutWh");
        });

        modelBuilder.Entity<InterfaceVToQmssub>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Interface_v_ToQMSSub");

            entity.Property(e => e.Barcode)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("barcode");
            entity.Property(e => e.Barcodeqty)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("barcodeqty");
        });

        modelBuilder.Entity<InterfaceVTransferOrderMain>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Interface_v_TransferOrderMain");

            entity.Property(e => e.BusinessDate)
                .HasColumnType("datetime")
                .HasColumnName("businessDate");
            entity.Property(e => e.OrgCode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("orgCode");
            entity.Property(e => e.TransInDocType)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("transInDocType");
            entity.Property(e => e.TransferType)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("transferType");
            entity.Property(e => e.Wmsno)
                .HasMaxLength(150)
                .HasColumnName("WMSNo");
        });

        modelBuilder.Entity<InterfaceVTransferOrderSub>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Interface_v_TransferOrderSub");

            entity.Property(e => e.CostUomqty)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("costUOMQty");
            entity.Property(e => e.ItemCode)
                .HasMaxLength(50)
                .HasColumnName("itemCode");
            entity.Property(e => e.ItemVersion)
                .HasMaxLength(150)
                .HasColumnName("itemVersion");
            entity.Property(e => e.TransInWh)
                .HasMaxLength(50)
                .HasColumnName("transInWh");
            entity.Property(e => e.TransOutWh)
                .HasMaxLength(50)
                .HasColumnName("transOutWh");
        });

        modelBuilder.Entity<InterfaceVWcseditPriority>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Interface_v_WCSEditPriority");

            entity.Property(e => e.TaskId).HasColumnName("TaskID");
        });

        modelBuilder.Entity<InterfaceVWcsrecord>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Interface_v_WCSRecord");

            entity.Property(e => e.FromWareAreaCode).HasMaxLength(500);
            entity.Property(e => e.PackCode).HasMaxLength(500);
            entity.Property(e => e.TaskId).HasColumnName("TaskID");
            entity.Property(e => e.TaskType).HasMaxLength(500);
            entity.Property(e => e.ToWareAreaCode).HasMaxLength(500);
        });

        modelBuilder.Entity<InterfaceVWcsremove>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Interface_v_WCSRemove");

            entity.Property(e => e.LocationNo).HasMaxLength(500);
            entity.Property(e => e.TrayCode).HasMaxLength(500);
        });

        modelBuilder.Entity<InterfaceVWcsremoveTask>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Interface_v_WCSRemoveTask");

            entity.Property(e => e.TaskId).HasColumnName("TaskID");
        });

        modelBuilder.Entity<InterfaceVWwpurchaseMain>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Interface_v_WWPurchaseMain");

            entity.Property(e => e.OrgCode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .HasColumnName("orgCode");
            entity.Property(e => e.RcvDocType)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("rcvDocType");
        });

        modelBuilder.Entity<InterfaceVWwpurchaseSub>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Interface_v_WWPurchaseSub");

            entity.Property(e => e.ArriveDate).HasColumnName("arriveDate");
            entity.Property(e => e.BusinessDate).HasColumnName("businessDate");
            entity.Property(e => e.Iqcflag).HasColumnName("IQCFlag");
            entity.Property(e => e.MCheckedTime).HasColumnName("m_checkedTime");
            entity.Property(e => e.MDeliveryQcqtyTu)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("m_deliveryQCQtyTU");
            entity.Property(e => e.MQCbillNo)
                .HasMaxLength(150)
                .HasColumnName("m_qCBillNo");
            entity.Property(e => e.MQCconclusion)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("m_qCConclusion");
            entity.Property(e => e.MQClotCode)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("m_qCLotCode");
            entity.Property(e => e.MQCqtyTu)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("m_qCQtyTU");
            entity.Property(e => e.MRtnDeductQtyTu).HasColumnName("m_rtnDeductQtyTU");
            entity.Property(e => e.MRtnFillQtyTu).HasColumnName("m_rtnFillQtyTU");
            entity.Property(e => e.SrcDocLineNo).HasColumnName("srcDocLineNo");
            entity.Property(e => e.SrcDocNo)
                .HasMaxLength(150)
                .HasColumnName("srcDocNo");
            entity.Property(e => e.TransQty)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("transQty");
            entity.Property(e => e.Wh)
                .HasMaxLength(50)
                .HasColumnName("wh");
            entity.Property(e => e.WhMan)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("whMan");
        });

        modelBuilder.Entity<InterfaceVZaFaMain>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Interface_v_ZaFaMain");

            entity.Property(e => e.BusinessDate).HasColumnName("businessDate");
            entity.Property(e => e.MiscShipDocType)
                .HasMaxLength(50)
                .HasColumnName("miscShipDocType");
        });

        modelBuilder.Entity<InterfaceVZaFaSub>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Interface_v_ZaFaSub");

            entity.Property(e => e.CostUomqty)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("costUOMQty");
            entity.Property(e => e.CustomerInfo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("customerInfo");
            entity.Property(e => e.ItemInfo)
                .HasMaxLength(50)
                .HasColumnName("itemInfo");
            entity.Property(e => e.ItemVersion)
                .HasMaxLength(150)
                .HasColumnName("itemVersion");
            entity.Property(e => e.Wh)
                .HasMaxLength(50)
                .HasColumnName("wh");
            entity.Property(e => e.WhMan)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("whMan");
        });

        modelBuilder.Entity<InterfaceVZaShouMain>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Interface_v_ZaShouMain");

            entity.Property(e => e.BusinessDate).HasColumnName("businessDate");
            entity.Property(e => e.MiscRcvDocType)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("miscRcvDocType");
        });

        modelBuilder.Entity<InterfaceVZaShouSub>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Interface_v_ZaShouSub");

            entity.Property(e => e.BenefitDept)
                .HasMaxLength(50)
                .HasColumnName("benefitDept");
            entity.Property(e => e.BenefitProject)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("benefitProject");
            entity.Property(e => e.CostUomqty)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("costUOMQty");
            entity.Property(e => e.ItemCode)
                .HasMaxLength(50)
                .HasColumnName("itemCode");
            entity.Property(e => e.ItemVersion)
                .HasMaxLength(150)
                .HasColumnName("itemVersion");
            entity.Property(e => e.Subid).HasColumnName("subid");
            entity.Property(e => e.SupplierInfo)
                .HasMaxLength(50)
                .HasColumnName("supplierInfo");
            entity.Property(e => e.Wh)
                .HasMaxLength(50)
                .HasColumnName("wh");
            entity.Property(e => e.WhMan)
                .HasMaxLength(50)
                .HasColumnName("whMan");
        });

        modelBuilder.Entity<IqcInspection>(entity =>
        {
            entity.ToTable("IQC_Inspection", tb => tb.HasComment("交货计划表"));

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.BarCode)
                .HasMaxLength(150)
                .HasComment("条码")
                .HasDefaultValue("", "DF_IQC_Inspection_BarCode");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_IQC_Inspection_CreateDate");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.DeliverGoodsMainId).HasComment("送货单主表ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_IQC_Inspection_LastUpdateDate");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.MaterialId).HasComment("物料ID");
            entity.Property(e => e.Result)
                .HasMaxLength(150)
                .HasComment("检验结果")
                .HasDefaultValue("", "DF_IQC_Inspection_Result");
            entity.Property(e => e.Status).HasComment("单据状态");
        });

        modelBuilder.Entity<LayBoard>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_lay_Board_1");

            entity.ToTable("lay_Board");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Hcategory)
                .HasMaxLength(100)
                .HasDefaultValue("")
                .HasColumnName("HCategory");
            entity.Property(e => e.Hcontent)
                .HasDefaultValue("")
                .HasColumnType("text")
                .HasColumnName("HContent");
            entity.Property(e => e.HcreateDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("HCreateDate");
            entity.Property(e => e.Hdeleted).HasColumnName("HDeleted");
            entity.Property(e => e.HlayoutBackground)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("HLayoutBackground");
            entity.Property(e => e.HlayoutFbl)
                .HasMaxLength(100)
                .HasDefaultValue("")
                .HasColumnName("HLayoutFbl");
            entity.Property(e => e.HlayoutName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasColumnName("HLayoutName");
            entity.Property(e => e.HupdateTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("HUpdateTime");
        });

        modelBuilder.Entity<LayCategory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_lay_Category_1");

            entity.ToTable("lay_Category");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.HinterId).HasColumnName("HInterId");
            entity.Property(e => e.Hname)
                .HasMaxLength(20)
                .HasDefaultValue("")
                .HasColumnName("HName");
        });

        modelBuilder.Entity<LayReport>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Reports");

            entity.ToTable("Lay_Reports");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ReportName)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Lay_Reports_Report_Name")
                .HasColumnName("Report_Name");
            entity.Property(e => e.ReportType).HasColumnName("Report_Type");
            entity.Property(e => e.UpdateTime)
                .HasDefaultValueSql("(getdate())", "DF_Lay_Reports_Update_Time")
                .HasColumnType("datetime")
                .HasColumnName("Update_Time");
            entity.Property(e => e.UpdateUserId).HasColumnName("Update_User_Id");
        });

        modelBuilder.Entity<LayReportSub>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Report_Subs");

            entity.ToTable("Lay_Report_Subs");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.AutoRefreshFlag).HasColumnName("Auto_Refresh_Flag");
            entity.Property(e => e.PageNumber).HasColumnName("Page_Number");
            entity.Property(e => e.ReportGraphicType).HasColumnName("Report_Graphic_Type");
            entity.Property(e => e.ReportHeight).HasColumnName("Report_Height");
            entity.Property(e => e.ReportId).HasColumnName("Report_Id");
            entity.Property(e => e.ReportSort).HasColumnName("Report_Sort");
            entity.Property(e => e.ReportSql)
                .HasDefaultValue("", "DF_Lay_Report_Subs_Report_SQL")
                .HasColumnName("Report_SQL");
            entity.Property(e => e.ReportTitle)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Lay_Report_Subs_Report_Title")
                .HasColumnName("Report_Title");
            entity.Property(e => e.ReportTotal)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Lay_Report_Subs_Report_Total")
                .HasColumnName("Report_Total");
            entity.Property(e => e.ReportViewName)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Lay_Report_Subs_Report_View_Name")
                .HasColumnName("Report_View_Name");
            entity.Property(e => e.ReportWidth).HasColumnName("Report_Width");
            entity.Property(e => e.XbarNames)
                .HasMaxLength(1500)
                .HasDefaultValue("", "DF_Lay_Report_Subs_XBarNames")
                .HasColumnName("XBarNames");
            entity.Property(e => e.Xnames)
                .HasMaxLength(1500)
                .HasDefaultValue("", "DF_Lay_Report_Subs_XNames")
                .HasColumnName("XNames");
            entity.Property(e => e.YbarNames)
                .HasMaxLength(1500)
                .HasDefaultValue("", "DF_Lay_Report_Subs_YBarNames")
                .HasColumnName("YBarNames");
            entity.Property(e => e.Ynames)
                .HasMaxLength(1500)
                .HasDefaultValue("", "DF_Lay_Report_Subs_YNames")
                .HasColumnName("YNames");
        });

        modelBuilder.Entity<LayReportSubControl>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Report_Sub_Controls");

            entity.ToTable("Lay_Report_Sub_Controls");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ControlDataSource)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Lay_Report_Sub_Controls_Control_Data_Source")
                .HasColumnName("Control_Data_Source");
            entity.Property(e => e.ControlDataTextField)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Lay_Report_Sub_Controls_Control_Data_Text_Field")
                .HasColumnName("Control_Data_Text_Field");
            entity.Property(e => e.ControlDataValueField)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Lay_Report_Sub_Controls_Control_Data_Value_Field")
                .HasColumnName("Control_Data_Value_Field");
            entity.Property(e => e.ControlTitle)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Lay_Report_Sub_Controls_Control_Title")
                .HasColumnName("Control_Title");
            entity.Property(e => e.ControlType).HasColumnName("Control_Type");
            entity.Property(e => e.ReportSubField)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF__Lay_Repor__Repor__08D61451")
                .HasColumnName("Report_Sub_Field");
            entity.Property(e => e.ReportSubId).HasColumnName("Report_Sub_Id");
        });

        modelBuilder.Entity<LdYtmplan>(entity =>
        {
            entity.HasKey(e => e.HinterId);

            entity.ToTable("LD_YTMPlan");

            entity.Property(e => e.HinterId).HasColumnName("HInterID");
            entity.Property(e => e.HactionTime)
                .HasColumnType("datetime")
                .HasColumnName("HActionTime");
            entity.Property(e => e.Hdxxh)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("HDXXH");
            entity.Property(e => e.Hdzid).HasColumnName("HDZID");
            entity.Property(e => e.Hmaker)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("HMaker");
            entity.Property(e => e.Hmfsid).HasColumnName("HMFSID");
            entity.Property(e => e.HmouldId).HasColumnName("HMouldID");
            entity.Property(e => e.HplanId).HasColumnName("HPlanID");
            entity.Property(e => e.HresourceId).HasColumnName("HResourceID");
            entity.Property(e => e.Hrl).HasColumnName("HRL");
            entity.Property(e => e.Hstatus).HasColumnName("HStatus");
            entity.Property(e => e.Hxj)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HXJ");
            entity.Property(e => e.HytmresourceId).HasColumnName("HYTMResourceID");
        });

        modelBuilder.Entity<Linshi>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("linshi");

            entity.Property(e => e.仓库).HasMaxLength(500);
            entity.Property(e => e.数量).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.料号).HasMaxLength(500);
            entity.Property(e => e.版本).HasMaxLength(500);
        });

        modelBuilder.Entity<MaterialAttribute>(entity =>
        {
            entity.ToTable("MaterialAttribute");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Attribute).HasMaxLength(50);
            entity.Property(e => e.DryingTime).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.MaterialCode).HasMaxLength(50);
        });

        modelBuilder.Entity<Mes2erpSync>(entity =>
        {
            entity.ToTable("MES2ERP_Sync");

            entity.Property(e => e.BillCode)
                .HasMaxLength(200)
                .HasDefaultValue("", "DF_MES2ERP_Sync_BillCode");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_MES2ERP_Sync_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_MES2ERP_Sync_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_MES2ERP_Sync_Remark");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
            entity.Property(e => e.TableName)
                .HasMaxLength(150)
                .HasComment("表名")
                .HasDefaultValue("", "DF_MES2ERP_Sync_TableName");
        });

        modelBuilder.Entity<MoldMaintenanceMain>(entity =>
        {
            entity.ToTable("Mold_MaintenanceMain");

            entity.Property(e => e.BillCode)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Mold_MaintenanceMain_BillCode");
            entity.Property(e => e.BillDate).HasDefaultValueSql("(getdate())", "DF_Mold_MaintenanceMain_BillDate");
            entity.Property(e => e.CreateDate).HasDefaultValueSql("(getdate())", "DF_Mold_MaintenanceMain_CreateDate");
            entity.Property(e => e.LastUpdateDate).HasDefaultValueSql("(getdate())", "DF_Mold_MaintenanceMain_LastUpdateDate");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasComment("模具名称")
                .HasDefaultValue("", "DF_Mold_MaintenanceMain_BillCode1");
            entity.Property(e => e.Remark)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Mold_MaintenanceMain_Remark");
            entity.Property(e => e.Type).HasComment("类型");
        });

        modelBuilder.Entity<MoldMaintenanceSub>(entity =>
        {
            entity.ToTable("Mold_MaintenanceSub");

            entity.Property(e => e.CheckMethod)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Mold_MaintenanceSub_CheckMethod");
            entity.Property(e => e.CreateDate).HasDefaultValueSql("(getdate())", "DF_Mold_MaintenanceSub_CreateDate");
            entity.Property(e => e.Frequency)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Mold_MaintenanceSub_Frequency");
            entity.Property(e => e.LastUpdateDate).HasDefaultValueSql("(getdate())", "DF_Mold_MaintenanceSub_LastUpdateDate");
            entity.Property(e => e.Project)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Mold_MaintenanceSub_Project");
            entity.Property(e => e.Remark)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Mold_MaintenanceSub_Remark");
            entity.Property(e => e.UpkeepMethod)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Mold_MaintenanceSub_UpkeepMethod");
        });

        modelBuilder.Entity<MoldMoldBlade>(entity =>
        {
            entity.ToTable("Mold_MoldBlade");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BladeCode)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Mold_MoldBlade_BladeCode1");
            entity.Property(e => e.CreateDate).HasDefaultValueSql("(getdate())", "DF_Mold_MoldBlade_CreateDate");
            entity.Property(e => e.LastMaintenanceDate)
                .HasDefaultValueSql("(getdate())", "DF_Mold_MoldBlade_LastMaintenanceDate1")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateDate).HasDefaultValueSql("(getdate())", "DF_Mold_MoldBlade_LastUpdateDate");
            entity.Property(e => e.LifeLevel)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Mold_MoldBlade_LifeLevel1");
            entity.Property(e => e.LifeValue)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Mold_MoldBlade_LifeValue1");
            entity.Property(e => e.Remark)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Mold_MoldBlade_Remark");
        });

        modelBuilder.Entity<MoldMoldInfo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Mold_Information");

            entity.ToTable("Mold_MoldInfo");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Code)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF__Mold_Infor__Code__28D80438");
            entity.Property(e => e.CreateDate).HasDefaultValueSql("(getdate())", "DF__Mold_Info__Creat__353DDB1D");
            entity.Property(e => e.LastUpdateDate).HasDefaultValueSql("(getdate())", "DF__Mold_Info__LastU__3726238F");
            entity.Property(e => e.Model)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF__Mold_Info__Model__2AC04CAA");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF__Mold_Infor__Name__29CC2871");
            entity.Property(e => e.Remark)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF__Mold_Info__Remar__32616E72");
            entity.Property(e => e.ResourceId).HasComment("机台ID");
            entity.Property(e => e.Specs)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF__Mold_Info__Specs__2BB470E3");
            entity.Property(e => e.Supplier)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF__Mold_Info__Suppl__2CA8951C");
            entity.Property(e => e.WareArea)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF__Mold_Info__WareA__316D4A39");
        });

        modelBuilder.Entity<PProductionBarCodeTraceBack>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("p_Production_BarCodeTraceBack");

            entity.Property(e => e.成品名称)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.成品编码)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.扣料工序)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.扣料日期).HasColumnType("datetime");
            entity.Property(e => e.条码)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.零件名称)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.零件批次)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.零件编码)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ParameterQualityCrimp>(entity =>
        {
            entity.ToTable("Parameter_QualityCrimp");

            entity.Property(e => e.ActiveDate).HasDefaultValueSql("(getdate())", "DF__Parameter__Activ__32A230EB");
            entity.Property(e => e.CchmaxValue)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("CCHMaxValue");
            entity.Property(e => e.CchminValue)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("CCHMinValue");
            entity.Property(e => e.CchstdValue)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("CCHStdValue");
            entity.Property(e => e.CcwmaxValue)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("CCWMaxValue");
            entity.Property(e => e.CcwminValue)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("CCWMinValue");
            entity.Property(e => e.CcwstdValue)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("CCWStdValue");
            entity.Property(e => e.CloseDate).HasDefaultValue(new DateOnly(9999, 12, 31), "DF__Parameter__Close__33965524");
            entity.Property(e => e.CreateDate).HasDefaultValueSql("(getdate())", "DF__Parameter__Creat__3766E608");
            entity.Property(e => e.Diameter)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF__Parameter__Diame__254835CD");
            entity.Property(e => e.IchmaxValue)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("ICHMaxValue");
            entity.Property(e => e.IchminValue)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("ICHMinValue");
            entity.Property(e => e.IchstdValue)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("ICHStdValue");
            entity.Property(e => e.IcwmaxValue)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("ICWMaxValue");
            entity.Property(e => e.IcwminValue)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("ICWMinValue");
            entity.Property(e => e.IcwstdValue)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("ICWStdValue");
            entity.Property(e => e.LastUpdateDate).HasDefaultValueSql("(getdate())", "DF__Parameter__LastU__394F2E7A");
            entity.Property(e => e.LeftTension).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF__Parameter__Remar__348A795D");
            entity.Property(e => e.WireType)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF__Parameter__WireT__24541194");
        });

        modelBuilder.Entity<ProductionApsVersion>(entity =>
        {
            entity.ToTable("Production_ApsVersion");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasComment("主键ID");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.Date)
                .HasComment("班次日期")
                .HasColumnType("datetime");
            entity.Property(e => e.DeptId).HasComment("车间Id");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人");
            entity.Property(e => e.ProcessId).HasComment("工序ID");
            entity.Property(e => e.Remark)
                .HasMaxLength(255)
                .HasComment("备注");
            entity.Property(e => e.Status).HasComment("启用标识");
            entity.Property(e => e.Versions).HasMaxLength(30);
        });

        modelBuilder.Entity<ProductionBadReason>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Production_BadReason");

            entity.Property(e => e.Hbarcode)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("HBarcode");
            entity.Property(e => e.HdateTime)
                .HasColumnType("datetime")
                .HasColumnName("HDateTime");
            entity.Property(e => e.HinterId)
                .ValueGeneratedOnAdd()
                .HasColumnName("HInterID");
            entity.Property(e => e.Hmaker)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("HMaker");
            entity.Property(e => e.HprocId).HasColumnName("HProcID");
            entity.Property(e => e.HreasonId).HasColumnName("HReasonID");
            entity.Property(e => e.HresourceId).HasColumnName("HResourceID");
            entity.Property(e => e.Htype).HasColumnName("HType");
        });

        modelBuilder.Entity<ProductionBarCodeBzmain>(entity =>
        {
            entity.HasKey(e => e.HbarCodeCp).HasName("PK_Sc_BarCodeBZMain");

            entity.ToTable("Production_BarCodeBZMain");

            entity.Property(e => e.HbarCodeCp)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasComment("箱贴条码")
                .HasColumnName("HBarCodeCP");
            entity.Property(e => e.HitemId)
                .HasComment("产品物料ID")
                .HasColumnName("HItemID");
            entity.Property(e => e.Hminpackage)
                .HasComment("最小包装")
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HMinpackage");
            entity.Property(e => e.Hnumber)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("产品物料编码")
                .HasColumnName("HNumber");
            entity.Property(e => e.HpackageKey)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("HPackageKey");
            entity.Property(e => e.HproductBatch)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("HProductBatch");
            entity.Property(e => e.Hquantity)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HQuantity");
            entity.Property(e => e.Hstatus)
                .HasComment("装箱状态")
                .HasColumnName("HStatus");
            entity.Property(e => e.HworkCenterId)
                .HasComment("工作中心")
                .HasColumnName("HWorkCenterID");
            entity.Property(e => e.Id).HasComment("ID");
        });

        modelBuilder.Entity<ProductionBarCodeBzsub>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Sc_BarCodeBZSub");

            entity.ToTable("Production_BarCodeBZSub");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasComment("ID");
            entity.Property(e => e.Hbarcode)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasComment("产品条码")
                .HasColumnName("HBarcode");
            entity.Property(e => e.HbarcodeCp)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasComment("箱贴条码")
                .HasColumnName("HBarcodeCP");
            entity.Property(e => e.Hdatetime)
                .HasComment("扫入时间")
                .HasDefaultValueSql("(getdate())", "DF_Sc_BarCodeBZSub_HDatetime")
                .HasColumnType("datetime")
                .HasColumnName("HDatetime");
            entity.Property(e => e.HitemId)
                .HasComment("产品物料ID")
                .HasColumnName("HItemID");
            entity.Property(e => e.Hmaker)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasComment("操作员")
                .HasColumnName("HMaker");
            entity.Property(e => e.HplanId)
                .HasComment("计划ID")
                .HasColumnName("HPlanID");
            entity.Property(e => e.Hquantity)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HQuantity");
            entity.Property(e => e.HresourceId)
                .HasComment("生产资源ID")
                .HasColumnName("HResourceID");
        });

        modelBuilder.Entity<ProductionBarCodeTraceBack>(entity =>
        {
            entity.ToTable("Production_BarCodeTraceBack");

            entity.Property(e => e.Id).HasComment("自增ID");
            entity.Property(e => e.HdateTime)
                .HasComment("时间")
                .HasColumnType("datetime")
                .HasColumnName("HDateTime");
            entity.Property(e => e.HkeyPartsBarCode)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasComment("关键件唯一码")
                .HasColumnName("HKeyPartsBarCode");
            entity.Property(e => e.Hmaker)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("操作员编码")
                .HasColumnName("HMaker");
            entity.Property(e => e.HmaterialBarCode)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasComment("物料条码")
                .HasColumnName("HMaterialBarCode");
            entity.Property(e => e.HmaterialId)
                .HasComment("物料ID")
                .HasColumnName("HMaterialID");
            entity.Property(e => e.HmaterialQty)
                .HasComment("使用数量")
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HMaterialQty");
            entity.Property(e => e.HprocessId)
                .HasComment("区域ID")
                .HasColumnName("HProcessID");
            entity.Property(e => e.HproductBarCode)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasComment("产品条码")
                .HasColumnName("HProductBarCode");
            entity.Property(e => e.HproductId)
                .HasComment("产品ID")
                .HasColumnName("HProductID");
            entity.Property(e => e.HresourceId)
                .HasComment("生产资源ID")
                .HasColumnName("HResourceID");
            entity.Property(e => e.HworkCenterId)
                .HasComment("产线ID")
                .HasColumnName("HWorkCenterID");
        });

        modelBuilder.Entity<ProductionBarcodeInfo>(entity =>
        {
            entity.ToTable("Production_BarcodeInfo");

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.Hbarcode)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasComment("条码")
                .HasDefaultValue("", "DF_Production_BarcodeInfo_HBarcode")
                .HasColumnName("HBarcode");
            entity.Property(e => e.HbarcodeStatus)
                .HasDefaultValue(0, "DF_Production_BarcodeInfo_HBarcodeStatus")
                .HasColumnName("HBarcodeStatus");
            entity.Property(e => e.HbillId)
                .HasComment("计划ID")
                .HasColumnName("HBillID");
            entity.Property(e => e.HbillType)
                .HasComment("单号类型")
                .HasColumnName("HBillType");
            entity.Property(e => e.HcustomerBarcode)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Production_BarcodeInfo_HCustomerBarcode")
                .HasColumnName("HCustomerBarcode");
            entity.Property(e => e.HdateTime)
                .HasComment("日期")
                .HasDefaultValueSql("(getdate())", "DF_Production_BarcodeInfo_HDateTime")
                .HasColumnType("datetime")
                .HasColumnName("HDateTime");
            entity.Property(e => e.HmaterialId)
                .HasComment("物料ID")
                .HasColumnName("HMaterialID");
            entity.Property(e => e.HproductBatch)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Production_BarcodeInfo_HProductBatch")
                .HasColumnName("HProductBatch");
            entity.Property(e => e.Hqty)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HQty");
            entity.Property(e => e.Hstatus)
                .HasComment("状态")
                .HasColumnName("HStatus");
            entity.Property(e => e.HtagNumber)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasComment("标签号")
                .HasDefaultValue("", "DF_Production_BarcodeInfo_HTagNumber")
                .HasColumnName("HTagNumber");
            entity.Property(e => e.TeamRecordMainId).HasDefaultValue(0L, "DF_Production_BarcodeInfo_TeamRecordMainId");
        });

        modelBuilder.Entity<ProductionBarcodeIntreface>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Production_BarcodeIntreface");

            entity.Property(e => e.BarCode).HasMaxLength(100);
            entity.Property(e => e.EndTime).HasColumnType("datetime");
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.InterfaceTime)
                .HasDefaultValueSql("(getdate())", "DF_Production_BarcodeIntreface_InterfaceTime")
                .HasColumnType("datetime");
            entity.Property(e => e.Operator).HasMaxLength(100);
            entity.Property(e => e.ProcessId).HasColumnName("ProcessID");
            entity.Property(e => e.ProductionNo).HasMaxLength(100);
            entity.Property(e => e.ResourceId).HasColumnName("ResourceID");
            entity.Property(e => e.Result).HasMaxLength(10);
            entity.Property(e => e.SJson)
                .HasDefaultValue("", "DF_Production_BarcodeIntreface_sJson")
                .HasColumnName("sJson");
            entity.Property(e => e.StartTime).HasColumnType("datetime");
        });

        modelBuilder.Entity<ProductionBarcodeQuan>(entity =>
        {
            entity.ToTable("Production_BarcodeQuan");

            entity.HasIndex(e => e.Hbarcode, "IX_Production_BarcodeQuan").IsUnique();

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.Hbarcode)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasComment("条码")
                .HasColumnName("HBarcode");
            entity.Property(e => e.HbillId)
                .HasComment("区域ID")
                .HasColumnName("HBillID");
            entity.Property(e => e.HmaterialId)
                .HasComment("物料ID")
                .HasColumnName("HMaterialID");
            entity.Property(e => e.HprocId).HasColumnName("HProcID");
            entity.Property(e => e.HtaskBillSubId)
                .HasComment("库位ID")
                .HasColumnName("HTaskBillSubID");
        });

        modelBuilder.Entity<ProductionBarcodeTransfer>(entity =>
        {
            entity.ToTable("Production_BarcodeTransfer");

            entity.HasIndex(e => e.Hbarcode, "IX_Production_BarcodeTransfer");

            entity.HasIndex(e => e.HresourceId, "IX_Production_BarcodeTransfer_1");

            entity.HasIndex(e => e.HtaskBillSubId, "IX_Production_BarcodeTransfer_2");

            entity.HasIndex(e => e.HmaterialId, "IX_Production_BarcodeTransfer_3");

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.Hbarcode)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasComment("条码")
                .HasColumnName("HBarcode");
            entity.Property(e => e.HbillId)
                .HasComment("计划ID")
                .HasColumnName("HBillID");
            entity.Property(e => e.HbillType)
                .HasComment("单号类型")
                .HasColumnName("HBillType");
            entity.Property(e => e.HmakerDate)
                .HasComment("时间")
                .HasColumnType("datetime")
                .HasColumnName("HMakerDate");
            entity.Property(e => e.HmakerNumber)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("人员编码")
                .HasColumnName("HMakerNumber");
            entity.Property(e => e.HmaterialId)
                .HasComment("物料ID")
                .HasColumnName("HMaterialID");
            entity.Property(e => e.HprocId).HasColumnName("HProcID");
            entity.Property(e => e.Hqty)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HQty");
            entity.Property(e => e.Hremark)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasComment("备注")
                .HasColumnName("HRemark");
            entity.Property(e => e.HresourceId)
                .HasComment("生产资源ID")
                .HasColumnName("HResourceID");
            entity.Property(e => e.Hrfid)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("HRFID");
            entity.Property(e => e.Hstatus)
                .HasComment("状态")
                .HasColumnName("HStatus");
            entity.Property(e => e.HtaskBillSubId)
                .HasComment("任务单子表ID")
                .HasColumnName("HTaskBillSubID");
            entity.Property(e => e.HtransferId)
                .HasComment("事物ID")
                .HasColumnName("HTransferID");
        });

        modelBuilder.Entity<ProductionCapacity>(entity =>
        {
            entity.ToTable("Production_Capacity");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasComment("Ö÷¼üID");
            entity.Property(e => e.Capacity)
                .HasComment("²úÄÜ")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.ClassId).HasComment("°à´ÎID");
            entity.Property(e => e.CreateDate)
                .HasComment("´´½¨Ê±¼ä")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("´´½¨ÈË");
            entity.Property(e => e.Date)
                .HasComment("°à´ÎÈÕÆÚ")
                .HasColumnType("datetime");
            entity.Property(e => e.DeptId).HasComment("³µ¼äId");
            entity.Property(e => e.EndDate)
                .HasComment("°à´Î½áÊøÊ±¼ä")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("×îºóÐÞ¸ÄÊ±¼ä")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("×îºóÐÞ¸ÄÈË");
            entity.Property(e => e.PlanEndDate)
                .HasComment("¼Æ»®½áÊøÊ±¼ä")
                .HasColumnType("datetime");
            entity.Property(e => e.PlanEndDateOld)
                .HasComment("¼Æ»®½áÊøÊ±¼ä")
                .HasDefaultValueSql("(getdate())", "DF_Production_Capacity_PlanEndDateOld")
                .HasColumnType("datetime");
            entity.Property(e => e.ProcessId).HasComment("¹¤ÐòID");
            entity.Property(e => e.Remark)
                .HasMaxLength(255)
                .HasComment("±¸×¢");
            entity.Property(e => e.ResourceId).HasComment("×ÊÔ´Id");
            entity.Property(e => e.StartDate)
                .HasComment("°à´Î¿ªÊ¼Ê±¼ä")
                .HasColumnType("datetime");
            entity.Property(e => e.Status).HasComment("ÆôÓÃ±êÊ¶");
            entity.Property(e => e.SysCapacity).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.UseCapacity)
                .HasComment("Ê¹ÓÃ²úÄÜ")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.UseCapacityOld)
                .HasComment("Ê¹ÓÃ²úÄÜ")
                .HasColumnType("decimal(18, 6)");
        });

        modelBuilder.Entity<ProductionCapacityDetailed>(entity =>
        {
            entity.ToTable("Production_CapacityDetailed");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasComment("Ö÷¼üID");
            entity.Property(e => e.ActualEndDate)
                .HasComment("Êµ¼Ê½áÊøÊ±¼ä")
                .HasColumnType("datetime");
            entity.Property(e => e.ActualStartDate)
                .HasComment("Êµ¼Ê¿ªÊ¼Ê±¼ä")
                .HasColumnType("datetime");
            entity.Property(e => e.Capacity).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.CreateDate)
                .HasComment("´´½¨Ê±¼ä")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("´´½¨ÈË");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("×îºóÐÞ¸ÄÊ±¼ä")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("×îºóÐÞ¸ÄÈË");
            entity.Property(e => e.MaterialId).HasComment("ÎïÁÏID");
            entity.Property(e => e.PlanEndDate)
                .HasComment("¼Æ»®½áÊøÊ±¼ä")
                .HasColumnType("datetime");
            entity.Property(e => e.PlanStartDate)
                .HasComment("¼Æ»®¿ªÊ¼Ê±¼ä")
                .HasColumnType("datetime");
            entity.Property(e => e.Qty)
                .HasComment("¼Æ»®ÊýÁ¿")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(255)
                .HasComment("±¸×¢");
            entity.Property(e => e.ResourceId).HasComment("×ÊÔ´Id");
            entity.Property(e => e.Status).HasComment("ÆôÓÃ±êÊ¶");
            entity.Property(e => e.Type).HasComment("ÀàÐÍ 1¼Æ»®2»»ÐÍ");
        });

        modelBuilder.Entity<ProductionCapacityPara>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Production_CapacityPara");

            entity.Property(e => e.CapacityFlag).HasComment("×Ü²úÄÜÊÇ·ñÔÊÐí³¬³ö");
            entity.Property(e => e.CapacityRate)
                .HasComment("×Ü²úÄÜ³¬³ö±ÈÀý")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.CreateDate)
                .HasComment("´´½¨Ê±¼ä")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("´´½¨ÈË");
            entity.Property(e => e.DeptId).HasComment("³µ¼äId");
            entity.Property(e => e.Id).HasComment("Ö÷¼üID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("×îºóÐÞ¸ÄÊ±¼ä")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("×îºóÐÞ¸ÄÈË");
            entity.Property(e => e.ProcessId).HasComment("¹¤ÐòID");
            entity.Property(e => e.Remark)
                .HasMaxLength(255)
                .HasComment("±¸×¢");
            entity.Property(e => e.ResourceId).HasComment("ÁÙÊ±»úÌ¨");
            entity.Property(e => e.SealDoubleFlag).HasComment("Ë«Èû²úÄÜÊÇ·ñÔÊÐí³¬³ö");
            entity.Property(e => e.SealDoubleRate)
                .HasComment("Ë«Èû²úÄÜ³¬³ö±ÈÀý")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.SealFlag).HasComment("Èû²úÄÜÊÇ·ñÔÊÐí³¬³ö");
            entity.Property(e => e.SealRate)
                .HasComment("Èû²úÄÜ³¬³ö±ÈÀý")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.SpecialWireLenFlag).HasComment("ÌØÊâÏß³¤²úÄÜÊÇ·ñÔÊÐí³¬³ö");
            entity.Property(e => e.SpecialWireLenRate)
                .HasComment("ÌØÊâÏß³¤²úÄÜ³¬³ö±ÈÀý")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.SpecialWireSizeFlag).HasComment("ÌØÊâÏß¾¶²úÄÜÊÇ·ñÔÊÐí³¬³ö");
            entity.Property(e => e.SpecialWireSizeRate)
                .HasComment("ÌØÊâÏß¾¶²úÄÜ³¬³ö±ÈÀý")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Status).HasComment("ÆôÓÃ±êÊ¶");
            entity.Property(e => e.Way).HasComment("²úÄÜºÄÓÃÄ£Ê½");
        });

        modelBuilder.Entity<ProductionCapacityRateRecord>(entity =>
        {
            entity.ToTable("Production_CapacityRateRecord");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasComment("Ö÷¼üID");
            entity.Property(e => e.Capacity)
                .HasComment("¼Æ»®ÊýÁ¿")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.ClassId).HasComment("°à´ÎID");
            entity.Property(e => e.CreateDate)
                .HasComment("´´½¨Ê±¼ä")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("´´½¨ÈË");
            entity.Property(e => e.Date)
                .HasComment("°à´ÎÈÕÆÚ")
                .HasColumnType("datetime");
            entity.Property(e => e.DeptId).HasComment("³µ¼äId");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("×îºóÐÞ¸ÄÊ±¼ä")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("×îºóÐÞ¸ÄÈË");
            entity.Property(e => e.MaterialId).HasComment("ÎïÁÏID");
            entity.Property(e => e.ProcessId).HasComment("¹¤ÐòID");
            entity.Property(e => e.Qty)
                .HasComment("¼Æ»®ÊýÁ¿")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(255)
                .HasComment("±¸×¢");
            entity.Property(e => e.ResourceId).HasComment("×ÊÔ´Id");
            entity.Property(e => e.StandardTime)
                .HasComment("¼Æ»®ÊýÁ¿")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Status).HasComment("ÆôÓÃ±êÊ¶");
            entity.Property(e => e.Type).HasComment("¼Æ»®ÊýÁ¿");
            entity.Property(e => e.Versions).HasMaxLength(30);
        });

        modelBuilder.Entity<ProductionCapacityVersion>(entity =>
        {
            entity.ToTable("Production_CapacityVersion");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasComment("Ö÷¼üID");
            entity.Property(e => e.Capacity)
                .HasComment("²úÄÜ")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.ClassId).HasComment("°à´ÎID");
            entity.Property(e => e.CreateDate)
                .HasComment("´´½¨Ê±¼ä")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("´´½¨ÈË");
            entity.Property(e => e.Date)
                .HasComment("°à´ÎÈÕÆÚ")
                .HasColumnType("datetime");
            entity.Property(e => e.DeptId).HasComment("³µ¼äId");
            entity.Property(e => e.EndDate)
                .HasComment("°à´Î½áÊøÊ±¼ä")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("×îºóÐÞ¸ÄÊ±¼ä")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("×îºóÐÞ¸ÄÈË");
            entity.Property(e => e.PlanEndDate)
                .HasComment("¼Æ»®½áÊøÊ±¼ä")
                .HasColumnType("datetime");
            entity.Property(e => e.ProcessId).HasComment("¹¤ÐòID");
            entity.Property(e => e.Remark)
                .HasMaxLength(255)
                .HasComment("±¸×¢");
            entity.Property(e => e.ResourceId).HasComment("×ÊÔ´Id");
            entity.Property(e => e.StartDate)
                .HasComment("°à´Î¿ªÊ¼Ê±¼ä")
                .HasColumnType("datetime");
            entity.Property(e => e.Status).HasComment("ÆôÓÃ±êÊ¶");
            entity.Property(e => e.UseCapacity)
                .HasComment("Ê¹ÓÃ²úÄÜ")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Versions).HasMaxLength(30);
        });

        modelBuilder.Entity<ProductionChallengeParameterRecordSub>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Production_ChallengeParameterRecordSub");

            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Production_ChallengeParameterRecordSub_Code");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())", "DF_Production_ChallengeParameterRecordSub_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.Id)
                .HasDefaultValue(0L, "DF_Production_ChallengeParameterRecordSub_ID")
                .HasColumnName("ID");
            entity.Property(e => e.MainId)
                .HasDefaultValue(0L, "DF_Production_ChallengeParameterRecordSub_MainID")
                .HasColumnName("MainID");
            entity.Property(e => e.MaxValue)
                .HasDefaultValue(0m, "DF_Production_ChallengeParameterRecordSub_MaxValue")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.MinValue)
                .HasDefaultValue(0m, "DF_Production_ChallengeParameterRecordSub_MinValue")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Production_ChallengeParameterRecordSub_Name");
            entity.Property(e => e.ProcId)
                .HasDefaultValue(0L, "DF_Production_ChallengeParameterRecordSub_ProcID")
                .HasColumnName("ProcID");
            entity.Property(e => e.Qualified)
                .HasComment("是否合格（0：合格，1：不合格")
                .HasDefaultValue(0, "DF_Production_ChallengeParameterRecordSub_Qualified");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Production_ChallengeParameterRecordSub_Remark");
            entity.Property(e => e.StdValue)
                .HasDefaultValue(0m, "DF_Production_ChallengeParameterRecordSub_StdValue")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.SubId)
                .HasDefaultValue(0L, "DF_Production_ChallengeParameterRecordSub_SubID")
                .HasColumnName("SubID");
            entity.Property(e => e.Type)
                .HasComment("类型（0：数值，1：是否）")
                .HasDefaultValue(0, "DF_Production_ChallengeParameterRecordSub_Type");
        });

        modelBuilder.Entity<ProductionChallengeRecordMain>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Production_ChallengeRecordMain");

            entity.Property(e => e.BarCode)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Production_ChallengeRecordMain_BarCode");
            entity.Property(e => e.Billno)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Production_ChallengeRecordMain_Billno");
            entity.Property(e => e.ClassDate).HasDefaultValueSql("(getdate())", "DF_Production_ChallengeRecordMain_ClassDate");
            entity.Property(e => e.ClassId)
                .HasDefaultValue(0L, "DF_Production_ChallengeRecordMain_ClassID")
                .HasColumnName("ClassID");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())", "DF_Production_ChallengeRecordMain_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasDefaultValue(0L, "DF_Production_ChallengeRecordMain_CreateUserID")
                .HasColumnName("CreateUserID");
            entity.Property(e => e.Id)
                .HasDefaultValue(0L, "DF_Production_ChallengeRecordMain_ID")
                .HasColumnName("ID");
            entity.Property(e => e.InterfaceTime)
                .HasDefaultValueSql("(getdate())", "DF_Production_ChallengeRecordMain_InterfaceTime")
                .HasColumnType("datetime");
            entity.Property(e => e.MaterialId)
                .HasDefaultValue(0L, "DF_Production_ChallengeRecordMain_MaterialID")
                .HasColumnName("MaterialID");
            entity.Property(e => e.ProcId)
                .HasDefaultValue(0L, "DF_Production_ChallengeRecordMain_ProcID")
                .HasColumnName("ProcID");
            entity.Property(e => e.Qualified)
                .HasComment("是否合格（0：合格，1：不合格")
                .HasDefaultValue(0, "DF_Production_ChallengeRecordMain_Qualified");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Production_ChallengeRecordMain_Remark");
            entity.Property(e => e.SJson)
                .HasDefaultValue("", "DF_Production_ChallengeRecordMain_sJson")
                .HasColumnName("sJson");
            entity.Property(e => e.Status)
                .HasComment("是否启用（0：启用，1：禁用")
                .HasDefaultValue(0, "DF_Production_ChallengeRecordMain_Status");
            entity.Property(e => e.TeamRecordMainId).HasDefaultValue(0L, "DF_Production_ChallengeRecordMain_TeamRecordMainId");
            entity.Property(e => e.WorkCenterId).HasDefaultValue(0L, "DF_Production_ChallengeRecordMain_WorkCenterId");
        });

        modelBuilder.Entity<ProductionChallengeRecordSub>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Production_ChallengeRecordSub");

            entity.Property(e => e.Acquisitionid).HasDefaultValue(0L, "DF_Production_ChallengeRecordSub_Acquisitionid");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())", "DF_Production_ChallengeRecordSub_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.Hvalue)
                .HasMaxLength(150)
                .HasComment("是否合格（0：合格，1：不合格")
                .HasDefaultValue("", "DF_Production_ChallengeRecordSub_HValue")
                .HasColumnName("HValue");
            entity.Property(e => e.Id)
                .HasDefaultValue(0L, "DF_Production_ChallengeRecordSub_ID")
                .HasColumnName("ID");
            entity.Property(e => e.MainId)
                .HasDefaultValue(0L, "DF_Production_ChallengeRecordSub_MainID")
                .HasColumnName("MainID");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Production_ChallengeRecordSub_Remark");
            entity.Property(e => e.Resourceid).HasDefaultValue(0L, "DF_Production_ChallengeRecordSub_Resourceid");
        });

        modelBuilder.Entity<ProductionChangeRecord>(entity =>
        {
            entity.ToTable("Production_ChangeRecord");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasComment("Ö÷¼üId");
            entity.Property(e => e.ChangeDate)
                .HasComment("换型时间")
                .HasDefaultValueSql("(getdate())", "DF_Production_ChangeRecord_ChangeDate")
                .HasColumnType("datetime");
            entity.Property(e => e.ChangeTime)
                .HasComment("换型时间")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.ClassId).HasComment("°à´ÎID");
            entity.Property(e => e.CreateDate)
                .HasComment("´´½¨Ê±¼ä")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("´´½¨ÈË");
            entity.Property(e => e.Date)
                .HasComment("°à´ÎÈÕÆÚ")
                .HasColumnType("datetime");
            entity.Property(e => e.DeptId).HasComment("³µ¼äId");
            entity.Property(e => e.FrontMaterialId).HasComment("³µ¼äId");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("×îºóÐÞ¸ÄÊ±¼ä")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("×îºóÐÞ¸ÄÈË");
            entity.Property(e => e.Planid).HasComment("³µ¼äId");
            entity.Property(e => e.ProcessId).HasComment("¹¤ÐòID");
            entity.Property(e => e.Remark)
                .HasMaxLength(255)
                .HasComment("±¸×¢")
                .HasDefaultValue("", "DF_Production_ChangeRecord_Remark");
            entity.Property(e => e.ResourceId).HasComment("×ÊÔ´Id");
            entity.Property(e => e.Status).HasComment("ÆôÓÃ±êÊ¶");
            entity.Property(e => e.Type).HasComment("类型");
        });

        modelBuilder.Entity<ProductionDayReport>(entity =>
        {
            entity.ToTable("Production_DayReport");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasComment("主键ID");
            entity.Property(e => e.HclassSubId)
                .HasComment("班次ID")
                .HasColumnName("HClassSubID");
            entity.Property(e => e.Hdate)
                .HasComment("日期")
                .HasColumnName("HDate");
            entity.Property(e => e.HdateTimeE)
                .HasComment("结班时间")
                .HasColumnType("datetime")
                .HasColumnName("HDateTime_E");
            entity.Property(e => e.HdateTimeS)
                .HasComment("开班时间")
                .HasColumnType("datetime")
                .HasColumnName("HDateTime_S");
            entity.Property(e => e.HmakerE)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("结班人员")
                .HasColumnName("HMaker_E");
            entity.Property(e => e.HmakerS)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("开班人员")
                .HasColumnName("HMaker_S");
            entity.Property(e => e.HresourceId).HasColumnName("HResourceID");
            entity.Property(e => e.Hstasus)
                .HasComment("状态")
                .HasColumnName("HStasus");
        });

        modelBuilder.Entity<ProductionDemand>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Production_Demand");

            entity.Property(e => e.ApsQty).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.BillCode)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Production_Demand_BillCode");
            entity.Property(e => e.CreateDate)
                .HasComment("´´½¨Ê±¼ä")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("´´½¨ÈË");
            entity.Property(e => e.Date)
                .HasComment("ÈÕÆÚ")
                .HasColumnType("datetime");
            entity.Property(e => e.DeptId).HasComment("³µ¼ä");
            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("×îºóÐÞ¸ÄÊ±¼ä")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("×îºóÐÞ¸ÄÈË");
            entity.Property(e => e.MaterialId).HasComment("ÎïÁÏID");
            entity.Property(e => e.ProcessId).HasComment("¹¤Ðò");
            entity.Property(e => e.ProductBatch)
                .HasMaxLength(50)
                .HasComment("Åú´Î")
                .HasDefaultValue("", "DF_Production_Demand_ProductBatch");
            entity.Property(e => e.Qty)
                .HasComment("¼Æ»®ÊýÁ¿")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(255)
                .HasComment("±¸×¢")
                .HasDefaultValue("", "DF_Production_Demand_Remark");
            entity.Property(e => e.Status).HasComment("ÆôÓÃ±êÊ¶");
        });

        modelBuilder.Entity<ProductionHourProduction>(entity =>
        {
            entity.HasKey(e => e.HinterId).HasName("PK_Sc_HourProduction");

            entity.ToTable("Production_HourProduction");

            entity.Property(e => e.HinterId).HasColumnName("HInterID");
            entity.Property(e => e.HbadQty).HasColumnName("HBadQty");
            entity.Property(e => e.HclassDate).HasColumnName("HClassDate");
            entity.Property(e => e.HclassId).HasColumnName("HClassID");
            entity.Property(e => e.Hdate).HasColumnName("HDate");
            entity.Property(e => e.Hhour).HasColumnName("HHour");
            entity.Property(e => e.HitemId).HasColumnName("HItemID");
            entity.Property(e => e.HpositionId).HasColumnName("HPositionID");
            entity.Property(e => e.Hqty).HasColumnName("HQty");
            entity.Property(e => e.HresourceId).HasColumnName("HResourceID");
            entity.Property(e => e.Htarget).HasColumnName("HTarget");
            entity.Property(e => e.HworkCenterId).HasColumnName("HWorkCenterID");
        });

        modelBuilder.Entity<ProductionMaterialMain>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Production_MaterialMain");

            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasColumnName("CreateUserID");
            entity.Property(e => e.HworkCenterId).HasColumnName("HWorkCenterID");
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.MaterialId).HasColumnName("MaterialID");
            entity.Property(e => e.Remark).HasMaxLength(150);
        });

        modelBuilder.Entity<ProductionMaterialSub>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Production_MaterialSub");

            entity.Property(e => e.Hvalue)
                .HasMaxLength(150)
                .HasDefaultValueSql("((0))", "DF_Production_MaterialSub_MaxValue")
                .HasColumnName("HValue");
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.MainId).HasColumnName("MainID");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Production_MaterialSub_Remark");
        });

        modelBuilder.Entity<ProductionParamValue>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Production_ParamValue");

            entity.Property(e => e.BarCode).HasMaxLength(150);
            entity.Property(e => e.DateTime).HasColumnType("datetime");
            entity.Property(e => e.Hkey)
                .HasMaxLength(150)
                .HasColumnName("HKey");
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("ID");
            entity.Property(e => e.ParamValue).HasMaxLength(150);
            entity.Property(e => e.ProcessId).HasColumnName("ProcessID");
            entity.Property(e => e.Remark).HasMaxLength(150);
            entity.Property(e => e.Status).HasMaxLength(10);
        });

        modelBuilder.Entity<ProductionParameterMain>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Production_ParameterMain");

            entity.Property(e => e.Billno)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Production_ParameterMain_Billno");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())", "DF_Production_ParameterMain_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasDefaultValue(0L, "DF_Production_ParameterMain_CreateUserID")
                .HasColumnName("CreateUserID");
            entity.Property(e => e.Id)
                .HasDefaultValue(0L, "DF_Production_ParameterMain_ID")
                .HasColumnName("ID");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Production_ParameterMain_Remark");
            entity.Property(e => e.Status).HasDefaultValue(0, "DF_Production_ParameterMain_Status");
            entity.Property(e => e.WorkCenterId)
                .HasDefaultValue(0L, "DF_Production_ParameterMain_WorkCenterID")
                .HasColumnName("WorkCenterID");
        });

        modelBuilder.Entity<ProductionParameterRecordMain>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Production_ParameterRecordMain");

            entity.Property(e => e.Billno)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Production_ParameterRecordMain_Billno");
            entity.Property(e => e.ClassDate).HasDefaultValueSql("(getdate())", "DF_Production_ParameterRecordMain_ClassDate");
            entity.Property(e => e.ClassId)
                .HasDefaultValue(0L, "DF_Production_ParameterRecordMain_ClassID")
                .HasColumnName("ClassID");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())", "DF_Production_ParameterRecordMain_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId)
                .HasDefaultValue(0L, "DF_Production_ParameterRecordMain_CreateUserID")
                .HasColumnName("CreateUserID");
            entity.Property(e => e.HworkCenterId)
                .HasDefaultValue(0L, "DF_Production_ParameterRecordMain_HWorkCenterID")
                .HasColumnName("HWorkCenterID");
            entity.Property(e => e.Id)
                .HasDefaultValue(0L, "DF_Production_ParameterRecordMain_ID")
                .HasColumnName("ID");
            entity.Property(e => e.MaterialId)
                .HasDefaultValue(0L, "DF_Production_ParameterRecordMain_MaterialID")
                .HasColumnName("MaterialID");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Production_ParameterRecordMain_Remark");
            entity.Property(e => e.Status)
                .HasComment("是否启用（0：启用，1：禁用")
                .HasDefaultValue(0, "DF_Production_ParameterRecordMain_Status");
            entity.Property(e => e.TaskBillid).HasDefaultValue(0L, "DF_Production_ParameterRecordMain_TaskBillid");
            entity.Property(e => e.TeamRecordMainId).HasDefaultValue(0L, "DF_Production_ParameterRecordMain_TeamRecordMainId");
            entity.Property(e => e.WorkCenterId).HasDefaultValue(0L, "DF_Production_ParameterRecordMain_WorkCenterId");
        });

        modelBuilder.Entity<ProductionParameterRecordSub>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Production_ParameterRecordSub");

            entity.Property(e => e.AcquisitionId).HasDefaultValue(0L, "DF_Production_ParameterRecordSub_AcquisitionId");
            entity.Property(e => e.ActualValue)
                .HasDefaultValue(0m, "DF_Production_ParameterRecordSub_actualValue")
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("actualValue");
            entity.Property(e => e.Id)
                .HasDefaultValue(0L, "DF_Production_ParameterRecordSub_ID")
                .HasColumnName("ID");
            entity.Property(e => e.MainId)
                .HasDefaultValue(0L, "DF_Production_ParameterRecordSub_MainID")
                .HasColumnName("MainID");
            entity.Property(e => e.MaxValue)
                .HasDefaultValue(0m, "DF_Production_ParameterRecordSub_MaxValue")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.MinValue)
                .HasDefaultValue(0m, "DF_Production_ParameterRecordSub_MinValue")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.ProcId)
                .HasDefaultValue(0L, "DF_Production_ParameterRecordSub_ProcID")
                .HasColumnName("ProcID");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Production_ParameterRecordSub_Remark");
            entity.Property(e => e.Resourceid).HasDefaultValue(0L, "DF_Production_ParameterRecordSub_Resourceid");
            entity.Property(e => e.Result)
                .HasComment("是否合格（0：合格，1：不合格）")
                .HasDefaultValue(0, "DF_Production_ParameterRecordSub_result")
                .HasColumnName("result");
            entity.Property(e => e.StdValue)
                .HasDefaultValue(0m, "DF_Production_ParameterRecordSub_StdValue")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Type)
                .HasComment("类型（0：数值，1：是否）")
                .HasDefaultValue(0, "DF_Production_ParameterRecordSub_Type");
        });

        modelBuilder.Entity<ProductionParameterSub>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Production_ParameterSub");

            entity.Property(e => e.AcquisitionId).HasDefaultValue(0L, "DF_Production_ParameterSub_AcquisitionId");
            entity.Property(e => e.ActualValue)
                .HasDefaultValue(0m, "DF_Production_ParameterSub_actualValue")
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("actualValue");
            entity.Property(e => e.Id)
                .HasDefaultValue(0L, "DF_Production_ParameterSub_ID")
                .HasColumnName("ID");
            entity.Property(e => e.MainId)
                .HasDefaultValue(0L, "DF_Production_ParameterSub_MainID")
                .HasColumnName("MainID");
            entity.Property(e => e.MaxValue)
                .HasDefaultValue(0m, "DF_Production_ParameterSub_MaxValue")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.MinValue)
                .HasDefaultValue(0m, "DF_Production_ParameterSub_MinValue")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.ProcId)
                .HasDefaultValue(0L, "DF_Production_ParameterSub_ProcID")
                .HasColumnName("ProcID");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValueSql("((0))", "DF_Production_ParameterSub_Remark");
            entity.Property(e => e.Resourceid).HasDefaultValue(0L, "DF_Production_ParameterSub_Resourceid");
            entity.Property(e => e.StdValue)
                .HasDefaultValue(0m, "DF_Production_ParameterSub_StdValue")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Type).HasDefaultValue(0, "DF_Production_ParameterSub_Type");
        });

        modelBuilder.Entity<ProductionPlan>(entity =>
        {
            entity.ToTable("Production_Plan");

            entity.Property(e => e.BillCode)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Production_Plan_BillCode");
            entity.Property(e => e.Bomid).HasColumnName("BOMId");
            entity.Property(e => e.CompleteQty).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())", "DF_Production_Plan_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.Date)
                .HasDefaultValueSql("(getdate())", "DF_Production_Plan_Date")
                .HasColumnType("datetime");
            entity.Property(e => e.Diameter)
                .HasMaxLength(20)
                .HasDefaultValue("", "DF_Production_Plan_Diameter");
            entity.Property(e => e.LastUpdateDate)
                .HasDefaultValueSql("(getdate())", "DF_Production_Plan_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.Maker)
                .HasMaxLength(20)
                .HasDefaultValue("", "DF_Production_Plan_Process21");
            entity.Property(e => e.MakerDate)
                .HasDefaultValueSql("(getdate())", "DF_Production_Plan_PlanStartDate1")
                .HasColumnType("datetime");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Production_Plan_MaterialCode");
            entity.Property(e => e.MaterialName)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Production_Plan_MaterialName");
            entity.Property(e => e.PlanEndDate)
                .HasDefaultValueSql("(getdate())", "DF_Production_Plan_PlanEndDate")
                .HasColumnType("datetime");
            entity.Property(e => e.PlanStartDate)
                .HasDefaultValueSql("(getdate())", "DF_Production_Plan_PlanStartDate")
                .HasColumnType("datetime");
            entity.Property(e => e.PlanTime).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Process1)
                .HasMaxLength(20)
                .HasDefaultValue("", "DF_Production_Plan_Process1");
            entity.Property(e => e.Process2)
                .HasMaxLength(20)
                .HasDefaultValue("", "DF_Production_Plan_Process2");
            entity.Property(e => e.ProductBatch)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Production_Plan_ProductBatch");
            entity.Property(e => e.Qty).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(255)
                .HasDefaultValue("", "DF_Production_Plan_Remark");
            entity.Property(e => e.ResourceQty).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Seal1Code)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Production_Plan_Seal1Code");
            entity.Property(e => e.Seal1Name)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Production_Plan_Seal1Name");
            entity.Property(e => e.Seal2Code)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Production_Plan_Seal2Code");
            entity.Property(e => e.Seal2Name)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Production_Plan_Seal2Name");
            entity.Property(e => e.StandardTime).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Terminal1Code)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Production_Plan_Terminal1Code");
            entity.Property(e => e.Terminal1Name)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Production_Plan_Terminal1Name");
            entity.Property(e => e.Terminal2Code)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Production_Plan_Terminal2Code");
            entity.Property(e => e.Terminal2Name)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Production_Plan_Terminal2Name");
            entity.Property(e => e.WireCode)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Production_Plan_WireCode");
            entity.Property(e => e.WireLength).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.WireName)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Production_Plan_WireName");
            entity.Property(e => e.WireType)
                .HasMaxLength(20)
                .HasDefaultValue("", "DF_Production_Plan_WireType");
        });

        modelBuilder.Entity<ProductionProductionInfo>(entity =>
        {
            entity.ToTable("Production_ProductionInfo");

            entity.HasIndex(e => e.HmaterialId, "IX_Production_ProductionInfo").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasComment("ID");
            entity.Property(e => e.HcreateDate)
                .HasComment("创建时间")
                .HasColumnType("datetime")
                .HasColumnName("HCreateDate");
            entity.Property(e => e.HcreateUserId)
                .HasComment("创建人ID")
                .HasColumnName("HCreateUserID");
            entity.Property(e => e.HlastUpdateDate)
                .HasComment("最后修改时间")
                .HasColumnType("datetime")
                .HasColumnName("HLastUpdateDate");
            entity.Property(e => e.HlastUpdateUserId)
                .HasComment("最后修改人ID")
                .HasColumnName("HLastUpdateUserID");
            entity.Property(e => e.HmaterialId)
                .HasComment("物料ID")
                .HasColumnName("HMaterialID");
            entity.Property(e => e.HminPackage)
                .HasComment("最小包装")
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HMinPackage");
            entity.Property(e => e.Hremark)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasComment("备注")
                .HasColumnName("HRemark");
        });

        modelBuilder.Entity<ProductionQchistoryMain>(entity =>
        {
            entity.ToTable("Production_QCHistoryMain");

            entity.HasIndex(e => e.Hbarcode, "IX_Production_QCHistoryMain");

            entity.HasIndex(e => e.Hposition, "IX_Production_QCHistoryMain_1");

            entity.HasIndex(e => e.Hresource, "IX_Production_QCHistoryMain_2");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Hbarcode)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("HBarcode");
            entity.Property(e => e.HbillId).HasColumnName("HBillID");
            entity.Property(e => e.HinterfaceId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("HInterfaceID");
            entity.Property(e => e.Hposition).HasColumnName("HPosition");
            entity.Property(e => e.Hresource)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("HResource");
            entity.Property(e => e.Hstatus).HasColumnName("HStatus");
        });

        modelBuilder.Entity<ProductionQchistorySub>(entity =>
        {
            entity.ToTable("Production_QCHistorySub");

            entity.HasIndex(e => e.Id, "IX_Production_QCHistorySub");

            entity.HasIndex(e => e.HacquisitionId, "IX_Production_QCHistorySub_1");

            entity.HasIndex(e => e.MainId, "IX_Production_QCHistorySub_2");

            entity.HasIndex(e => e.TaskBillSubQcid, "IX_Production_QCHistorySub_3");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.HacquisitionId).HasColumnName("HAcquisitionId");
            entity.Property(e => e.HbranchBarCode)
                .HasMaxLength(150)
                .HasColumnName("HBranchBarCode");
            entity.Property(e => e.HbranchStatus)
                .HasMaxLength(10)
                .HasColumnName("HBranchStatus");
            entity.Property(e => e.Hcheck).HasColumnName("HCheck");
            entity.Property(e => e.Hdate)
                .HasColumnType("datetime")
                .HasColumnName("HDate");
            entity.Property(e => e.Hremark)
                .HasMaxLength(10)
                .HasColumnName("HRemark");
            entity.Property(e => e.Hvalue)
                .HasMaxLength(50)
                .HasColumnName("HValue");
            entity.Property(e => e.TaskBillSubQcid).HasColumnName("TaskBillSubQCId");
        });

        modelBuilder.Entity<ProductionReplaceKey>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Production_ReplaceKey");

            entity.Property(e => e.Hbarcode)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("HBarcode");
            entity.Property(e => e.Hdate)
                .HasColumnType("datetime")
                .HasColumnName("HDate");
            entity.Property(e => e.HkeyAfter)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("HKeyAfter");
            entity.Property(e => e.HkeyBefore)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("HKeyBefore");
            entity.Property(e => e.Hmaker)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("HMaker");
            entity.Property(e => e.HpositionId).HasColumnName("HPositionID");
            entity.Property(e => e.HresourceId).HasColumnName("HResourceID");
        });

        modelBuilder.Entity<ProductionReplaceKeySub>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Production_ReplaceKeySub");

            entity.Property(e => e.Hreason).HasColumnName("HReason");
        });

        modelBuilder.Entity<ProductionResourceDown>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Production_ResourceDown");

            entity.Property(e => e.Interfacestatus).HasDefaultValue(0, "DF_Production_ResourceDown_Interfacestatus");
            entity.Property(e => e.Starttime)
                .HasColumnType("datetime")
                .HasColumnName("starttime");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.Stoptime)
                .HasColumnType("datetime")
                .HasColumnName("stoptime");
        });

        modelBuilder.Entity<ProductionResourceMaterial>(entity =>
        {
            entity.ToTable("Production_ResourceMaterial");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasComment("主键ID");
            entity.Property(e => e.Hbarcode)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasComment("条码")
                .HasColumnName("HBarcode");
            entity.Property(e => e.HkeyPartsBarcode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HKeyPartsBarcode");
            entity.Property(e => e.HmakerDate)
                .HasComment("人员日期")
                .HasColumnType("datetime")
                .HasColumnName("HMakerDate");
            entity.Property(e => e.HmakerNumber)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("人员编码")
                .HasColumnName("HMakerNumber");
            entity.Property(e => e.HmaterialId)
                .HasComment("物料ID")
                .HasColumnName("HMaterialID");
            entity.Property(e => e.HresourceId)
                .HasComment("生产资源ID")
                .HasColumnName("HResourceID");
        });

        modelBuilder.Entity<ProductionResourcewait>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Production_Resourcewait");

            entity.Property(e => e.Starttime)
                .HasColumnType("datetime")
                .HasColumnName("starttime");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.Stoptime)
                .HasColumnType("datetime")
                .HasColumnName("stoptime");
            entity.Property(e => e.Workcenterid).HasColumnName("workcenterid");
        });

        modelBuilder.Entity<ProductionStandardTime>(entity =>
        {
            entity.ToTable("Production_StandardTime");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasComment("ID");
            entity.Property(e => e.CreateDate)
                .HasComment("´´½¨Ê±¼ä")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("´´½¨ÈË");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("×îºóÐÞ¸ÄÊ±¼ä")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("×îºóÐÞ¸ÄÈË");
            entity.Property(e => e.MaterialId).HasComment("ÎïÁÏID");
            entity.Property(e => e.Remark)
                .HasMaxLength(255)
                .HasComment("±¸×¢");
            entity.Property(e => e.ResourceId).HasComment("×ÊÔ´Id");
            entity.Property(e => e.StandardTime)
                .HasComment("±ê×¼¹¤Ê±")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Status).HasComment("ÆôÓÃ±êÊ¶");
        });

        modelBuilder.Entity<ProductionTaskBill>(entity =>
        {
            entity.ToTable("Production_TaskBill");

            entity.HasIndex(e => e.HtaskBillNo, "IX_Production_TaskBill").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasComment("ID");
            entity.Property(e => e.Hbfqty)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HBFQty");
            entity.Property(e => e.HcreateDate)
                .HasComment("创建时间")
                .HasColumnType("datetime")
                .HasColumnName("HCreateDate");
            entity.Property(e => e.HcreateUserId)
                .HasComment("创建人ID")
                .HasColumnName("HCreateUserID");
            entity.Property(e => e.Hdate)
                .HasComment("日期")
                .HasColumnType("datetime")
                .HasColumnName("HDate");
            entity.Property(e => e.HendUserId).HasColumnName("HEndUserID");
            entity.Property(e => e.Henddate)
                .HasColumnType("datetime")
                .HasColumnName("HEnddate");
            entity.Property(e => e.HlastUpdateDate)
                .HasComment("最后修改时间")
                .HasColumnType("datetime")
                .HasColumnName("HLastUpdateDate");
            entity.Property(e => e.HlastUpdateUserId)
                .HasComment("最后修改人ID")
                .HasColumnName("HLastUpdateUserID");
            entity.Property(e => e.HmaterialId)
                .HasComment("物料ID")
                .HasColumnName("HMaterialID");
            entity.Property(e => e.HproductBatch)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("批次号")
                .HasColumnName("HProductBatch");
            entity.Property(e => e.Hqty)
                .HasComment("计划数量")
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HQty");
            entity.Property(e => e.Hremark)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasComment("备注")
                .HasColumnName("HRemark");
            entity.Property(e => e.Hremark1)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasComment("备注")
                .HasColumnName("HRemark1");
            entity.Property(e => e.HreportQty)
                .HasComment("完成数量")
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HReportQty");
            entity.Property(e => e.HstartUserId).HasColumnName("HStartUserID");
            entity.Property(e => e.Hstartdate)
                .HasColumnType("datetime")
                .HasColumnName("HStartdate");
            entity.Property(e => e.Hstatus)
                .HasComment("状态")
                .HasColumnName("HStatus");
            entity.Property(e => e.HtaskBillNo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("任务单号")
                .HasColumnName("HTaskBillNo");
            entity.Property(e => e.HworkCenterId).HasColumnName("HWorkCenterID");
        });

        modelBuilder.Entity<ProductionTaskBillSub>(entity =>
        {
            entity.ToTable("Production_TaskBillSub");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasComment("ID");
            entity.Property(e => e.HbadQty)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HBadQty");
            entity.Property(e => e.HcreateDate)
                .HasComment("创建时间")
                .HasColumnType("datetime")
                .HasColumnName("HCreateDate");
            entity.Property(e => e.HcreateUserId)
                .HasComment("创建人ID")
                .HasColumnName("HCreateUserID");
            entity.Property(e => e.HgoodQty)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HGoodQty");
            entity.Property(e => e.HlastUpdateDate)
                .HasComment("最后修改时间")
                .HasColumnType("datetime")
                .HasColumnName("HLastUpdateDate");
            entity.Property(e => e.HlastUpdateUserId)
                .HasComment("最后修改人ID")
                .HasColumnName("HLastUpdateUserID");
            entity.Property(e => e.HmakerDate)
                .HasComment("生产时间")
                .HasColumnType("datetime")
                .HasColumnName("HMakerDate");
            entity.Property(e => e.HmakerId)
                .HasComment("生产人ID")
                .HasColumnName("HMakerID");
            entity.Property(e => e.HprocId)
                .HasComment("工序ID")
                .HasColumnName("HProcID");
            entity.Property(e => e.HprocType).HasColumnName("HProcType");
            entity.Property(e => e.Hremark)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasComment("备注")
                .HasColumnName("HRemark");
            entity.Property(e => e.HreportQty)
                .HasComment("完成数量")
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HReportQty");
            entity.Property(e => e.HsubNo)
                .HasComment("序号")
                .HasColumnName("HSubNo");
            entity.Property(e => e.HtaskBillId)
                .HasComment("任务单ID")
                .HasColumnName("HTaskBillID");
        });

        modelBuilder.Entity<ProductionTaskBillSubMaterial>(entity =>
        {
            entity.ToTable("Production_TaskBillSubMaterial");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasComment("ID");
            entity.Property(e => e.HboxBarcode)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasComment("工装条码")
                .HasColumnName("HBoxBarcode");
            entity.Property(e => e.HcreateDate)
                .HasComment("创建时间")
                .HasColumnType("datetime")
                .HasColumnName("HCreateDate");
            entity.Property(e => e.HcreateUserId)
                .HasComment("创建人ID")
                .HasColumnName("HCreateUserID");
            entity.Property(e => e.HisKeyParts).HasColumnName("HIsKeyParts");
            entity.Property(e => e.HlastUpdateDate)
                .HasComment("最后修改时间")
                .HasColumnType("datetime")
                .HasColumnName("HLastUpdateDate");
            entity.Property(e => e.HlastUpdateUserId)
                .HasComment("最后修改人ID")
                .HasColumnName("HLastUpdateUserID");
            entity.Property(e => e.HmaterialId)
                .HasComment("物料ID")
                .HasColumnName("HMaterialID");
            entity.Property(e => e.Hqty)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HQty");
            entity.Property(e => e.Hremark)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasComment("备注")
                .HasColumnName("HRemark");
            entity.Property(e => e.HsubNo)
                .HasComment("序号")
                .HasColumnName("HSubNo");
            entity.Property(e => e.HtaskBillId).HasColumnName("HTaskBillID");
            entity.Property(e => e.HtaskBillSubId)
                .HasComment("任务工序ID")
                .HasColumnName("HTaskBillSubID");
        });

        modelBuilder.Entity<ProductionTaskBillSubQc>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Production_TaskBillSubQCMain");

            entity.ToTable("Production_TaskBillSubQC");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.HacquisitionId).HasColumnName("HAcquisitionID");
            entity.Property(e => e.Hcondition)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasComment("检测描述")
                .HasColumnName("HCondition");
            entity.Property(e => e.Hmax)
                .HasComment("小于等于")
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HMax");
            entity.Property(e => e.Hmin)
                .HasComment("大于等于")
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HMin");
            entity.Property(e => e.Hremark)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasComment("备注")
                .HasColumnName("HRemark");
            entity.Property(e => e.HsubNo)
                .HasComment("序号")
                .HasColumnName("HSubNo");
            entity.Property(e => e.HtaskBillId).HasColumnName("HTaskBillID");
            entity.Property(e => e.HtaskBillSubId)
                .HasComment("工序子表ID")
                .HasColumnName("HTaskBillSubID");
            entity.Property(e => e.HtestType)
                .HasComment("检测类型")
                .HasColumnName("HTestType");
            entity.Property(e => e.Htype).HasColumnName("HType");
            entity.Property(e => e.PictureKey)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Production_TaskBillSubQC_PictureKey");
            entity.Property(e => e.Unit)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Production_TaskBillSubQC_Unit");
        });

        modelBuilder.Entity<ProductionTeamRecordMain>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Production_TeamRecordMain");

            entity.Property(e => e.ClassDate)
                .HasDefaultValueSql("(getdate())", "DF_Production_TeamRecordMain_ClassDate")
                .HasColumnType("datetime");
            entity.Property(e => e.ClassId)
                .HasDefaultValue(0L, "DF_Production_TeamRecordMain_ClassID")
                .HasColumnName("ClassID");
            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .HasDefaultValue("", "DF_Production_TeamRecordMain_Code");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())", "DF_Production_TeamRecordMain_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.DownDate)
                .HasDefaultValueSql("(getdate())", "DF_Production_TeamRecordMain_DownDate")
                .HasColumnType("datetime");
            entity.Property(e => e.DownUserId).HasDefaultValue(0L, "DF_Production_TeamRecordMain_DownUserId");
            entity.Property(e => e.Id)
                .HasDefaultValue(0L, "DF_Production_TeamRecordMain_ID")
                .HasColumnName("ID");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Production_TeamRecordMain_Name");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Production_TeamRecordMain_Remark");
            entity.Property(e => e.Startdate)
                .HasDefaultValueSql("(getdate())", "DF_Production_TeamRecordMain_Startdate")
                .HasColumnType("datetime");
            entity.Property(e => e.Status).HasDefaultValue(0, "DF_Production_TeamRecordMain_Status");
            entity.Property(e => e.TeamLeaderId)
                .HasDefaultValue(0L, "DF_Production_TeamRecordMain_TeamLeaderID")
                .HasColumnName("TeamLeaderID");
            entity.Property(e => e.TeamMainId).HasDefaultValue(0L, "DF_Production_TeamRecordMain_TeamMainId");
            entity.Property(e => e.UpUserId).HasDefaultValue(0L, "DF_Production_TeamRecordMain_UpUserId");
            entity.Property(e => e.WorkCenterId).HasDefaultValue(0L, "DF_Production_TeamRecordMain_WorkCenterId");
        });

        modelBuilder.Entity<ProductionTeamRecordSub>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Production_TeamRecordSub");

            entity.Property(e => e.DownDate)
                .HasDefaultValueSql("(getdate())", "DF_Production_TeamRecordSub_DownDate")
                .HasColumnType("datetime");
            entity.Property(e => e.Id)
                .HasDefaultValue(0L, "DF_Production_TeamRecordSub_ID")
                .HasColumnName("ID");
            entity.Property(e => e.MainId).HasDefaultValue(0L, "DF_Production_TeamRecordSub_MainId");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Production_TeamRecordSub_Remark");
            entity.Property(e => e.Startdate)
                .HasDefaultValueSql("(getdate())", "DF_Production_TeamRecordSub_Startdate")
                .HasColumnType("datetime");
            entity.Property(e => e.Status).HasDefaultValue(0, "DF_Production_TeamRecordSub_Status");
            entity.Property(e => e.UserId)
                .HasDefaultValue(0L, "DF_Production_TeamRecordSub_UserID")
                .HasColumnName("UserID");
        });

        modelBuilder.Entity<ProductionTongguolv>(entity =>
        {
            entity.HasKey(e => e.Fid);

            entity.ToTable("Production_Tongguolv");

            entity.Property(e => e.Fid).HasColumnName("FID");
            entity.Property(e => e.Hcode)
                .HasMaxLength(50)
                .HasColumnName("HCode");
            entity.Property(e => e.Hname)
                .HasMaxLength(150)
                .HasColumnName("HName");
        });

        modelBuilder.Entity<QcInspection>(entity =>
        {
            entity.ToTable("QC_Inspection");

            entity.Property(e => e.BillTypeId).HasDefaultValueSql("('')", "DF_QC_Inspection_BillTypeId");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_QC_Inspection_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.DeliverGoodsMainId).HasComment("送货单主表ID");
            entity.Property(e => e.DeliverGoodsSubId).HasComment("送货单子表ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后更新时间")
                .HasDefaultValueSql("(getdate())", "DF_QC_Inspection_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后更新人ID");
            entity.Property(e => e.MaterialId).HasComment("物料ID");
            entity.Property(e => e.Ngquantity)
                .HasComment("不合格数量")
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NGQuantity");
            entity.Property(e => e.Okquantity)
                .HasComment("合格数量")
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("OKQuantity");
            entity.Property(e => e.PurchaseOrderMainId).HasComment("采购订单主表ID");
            entity.Property(e => e.PurchaseOrderSubId).HasComment("采购订单子表ID");
            entity.Property(e => e.Qcdate)
                .HasComment("日期")
                .HasDefaultValueSql("(getdate())", "DF_QC_Inspection_QCDate")
                .HasColumnType("datetime")
                .HasColumnName("QCDate");
            entity.Property(e => e.Qcstatus)
                .HasComment("检验状态")
                .HasColumnName("QCStatus");
            entity.Property(e => e.Quantity)
                .HasComment("收货数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_QC_Inspection_Remark");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.SupplierId).HasComment("供应商ID");
            entity.Property(e => e.Tpye).HasComment("是否检验类型");
        });

        modelBuilder.Entity<QcInspectionActual>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_QC_InspectionSheetSubActual");

            entity.ToTable("QC_InspectionActual");

            entity.Property(e => e.Id).HasComment("主键");
            entity.Property(e => e.Barcode)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasComment("物料条码")
                .HasDefaultValue("", "DF_QC_InspectionActual_Barcode");
            entity.Property(e => e.BatchNum)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("批次")
                .HasDefaultValue("", "DF_QC_InspectionActual_BatchNum");
            entity.Property(e => e.BillId).HasComment("检验单Id");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_QC_InspectionSheetSubActual_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.DeliveryQuantity).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_QC_InspectionSheetSubActual_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Level).HasComment("条码层级");
            entity.Property(e => e.MaterialId).HasComment("物料id");
            entity.Property(e => e.MinPackage)
                .HasComment("包装量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Quantity)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.SupplierId).HasComment("供应商ID");
            entity.Property(e => e.Template)
                .HasMaxLength(150)
                .HasComment("打印模板")
                .HasDefaultValue("", "DF_QC_InspectionSheetSubActual_Template");
            entity.Property(e => e.WareHouseId).HasComment("仓库");
        });

        modelBuilder.Entity<QcInspectionSheetMain>(entity =>
        {
            entity.ToTable("QC_InspectionSheetMain");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BillCode)
                .HasMaxLength(150)
                .HasComment("单据编码")
                .HasDefaultValue("", "DF_QC_InspectionSheetMain_BillCode");
            entity.Property(e => e.BillDate)
                .HasComment("日清")
                .HasDefaultValueSql("(getdate())", "DF_QC_InspectionSheetMain_BillDate")
                .HasColumnType("datetime");
            entity.Property(e => e.BillTypeId).HasComment("单据类型");
            entity.Property(e => e.ConcessionQuantity)
                .HasComment("让步放行数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.CreateDate)
                .HasComment("创建日期")
                .HasDefaultValueSql("(getdate())", "DF_QC_InspectionSheetMain_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.EmployeeId).HasComment("检验员ID");
            entity.Property(e => e.InspectionId).HasComment("请检单ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后更新时间")
                .HasDefaultValueSql("(getdate())", "DF_QC_InspectionSheetMain_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后更新人ID");
            entity.Property(e => e.MaterialId).HasComment("物料ID");
            entity.Property(e => e.Qcstatus)
                .HasComment("检验结果")
                .HasColumnName("QCStatus");
            entity.Property(e => e.QualifiedQuantity)
                .HasComment("合格数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Quantity)
                .HasComment("单据数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_QC_InspectionSheetMain_Remark");
            entity.Property(e => e.Status).HasComment("单据状态");
            entity.Property(e => e.UnqualifiedQuantity)
                .HasComment("不合格数量")
                .HasColumnType("decimal(18, 6)");
        });

        modelBuilder.Entity<QcInspectionSheetSub>(entity =>
        {
            entity.ToTable("QC_InspectionSheetSub");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_QC_InspectionSheetSub_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后更新时间")
                .HasDefaultValueSql("(getdate())", "DF_QC_InspectionSheetSub_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后更新人ID");
            entity.Property(e => e.MainId).HasComment("检验单ID");
            entity.Property(e => e.MaxValue)
                .HasComment("最大值")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.MinValue)
                .HasComment("最小值")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasComment("检验项目")
                .HasDefaultValue("", "DF_QC_InspectionSheetSub_Name");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_QC_InspectionSheetSub_Remark");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.StdValue)
                .HasComment("标准值")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Type).HasComment("检验类型");
        });

        modelBuilder.Entity<QcTemplateMain>(entity =>
        {
            entity.ToTable("QC_TemplateMain");

            entity.Property(e => e.Code)
                .HasMaxLength(150)
                .HasComment("编码")
                .HasDefaultValue("", "DF_QC_TemplateMain_Code");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_QC_TemplateMain_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后更新时间")
                .HasDefaultValueSql("(getdate())", "DF_QC_TemplateMain_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后更新人ID");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasComment("名称")
                .HasDefaultValue("", "DF_QC_TemplateMain_Name");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_QC_TemplateMain_Remark");
            entity.Property(e => e.Status).HasComment("状态");
        });

        modelBuilder.Entity<QcTemplateSub>(entity =>
        {
            entity.ToTable("QC_TemplateSub");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_QC_TemplateSub_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后更新时间")
                .HasDefaultValueSql("(getdate())", "DF_QC_TemplateSub_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后更新人ID");
            entity.Property(e => e.MainId).HasComment("检验模板主表ID");
            entity.Property(e => e.MaxValue)
                .HasComment("最大值")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.MinValue)
                .HasComment("最小值")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasComment("检验项目")
                .HasDefaultValue("", "DF_QC_TemplateSub_Name");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_QC_TemplateSub_Remark");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.StdValue)
                .HasComment("标准值")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Type).HasComment("检验类型");
        });

        modelBuilder.Entity<ReportChangeMaterial>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Report_ChangeMaterial");

            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.Date).HasMaxLength(20);
            entity.Property(e => e.物料描述).HasMaxLength(150);
            entity.Property(e => e.物料编码).HasMaxLength(50);
        });

        modelBuilder.Entity<RtRouting>(entity =>
        {
            entity.ToTable("Rt_Routing");

            entity.Property(e => e.DeviceModel)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("‘’", "DF_Rt_Routing_DeviceModel");
            entity.Property(e => e.Diameter).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("‘’", "DF_Rt_Routing_Remark");
            entity.Property(e => e.WireType)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("‘’", "DF_Rt_Routing_WireType");
            entity.Property(e => e.WorkQty).HasColumnType("decimal(18, 6)");
        });

        modelBuilder.Entity<RtVBom>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Rt_v_Bom");

            entity.Property(e => e.HinterId).HasColumnName("HInterID");
            entity.Property(e => e.HitemId).HasColumnName("HItemID");
            entity.Property(e => e.HitemMainId).HasColumnName("HItem_MainID");
            entity.Property(e => e.Hitemnumber)
                .HasMaxLength(50)
                .HasColumnName("hitemnumber");
            entity.Property(e => e.HitemnumberMain)
                .HasMaxLength(50)
                .HasColumnName("hitemnumber_Main");
            entity.Property(e => e.Hqty)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HQty");
        });

        modelBuilder.Entity<SbVTemplateList>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("sb_v_TemplateList");

            entity.Property(e => e.DataType).HasMaxLength(150);
            entity.Property(e => e.Hbtype).HasColumnName("HBType");
            entity.Property(e => e.Hcontent)
                .HasMaxLength(150)
                .HasColumnName("HContent");
            entity.Property(e => e.HfacilityId).HasColumnName("HFacilityID");
            entity.Property(e => e.HinspectionItemId).HasColumnName("HInspectionItemID");
            entity.Property(e => e.Hmethods)
                .HasMaxLength(150)
                .HasColumnName("HMethods");
            entity.Property(e => e.Hqty)
                .HasMaxLength(1)
                .IsUnicode(false)
                .HasColumnName("HQty");
            entity.Property(e => e.HresourceId).HasColumnName("HResourceID");
            entity.Property(e => e.Hsql)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Hstandard)
                .HasMaxLength(150)
                .HasColumnName("HStandard");
            entity.Property(e => e.HtheTemplateMainId).HasColumnName("HTheTemplateMainID");
            entity.Property(e => e.HtheTemplateSubId).HasColumnName("HTheTemplateSubID");
        });

        modelBuilder.Entity<ScBarCodeInfo>(entity =>
        {
            entity.HasKey(e => e.Id)
                .HasName("PK_Sc_BarcodeInfo")
                .HasFillFactor(85);

            entity.ToTable("Sc_BarCodeInfo");

            entity.Property(e => e.BarCode)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasDefaultValueSql("((0))", "DF_Sc_BarcodeInfo_BarCode");
            entity.Property(e => e.DateTime)
                .HasDefaultValueSql("(getdate())", "DF__Sc_Barcod__HDate__61B71734")
                .HasColumnType("datetime");
            entity.Property(e => e.Maker)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Qty).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("", "DF__Sc_Barcod__HRema__60C2F2FB");
            entity.Property(e => e.ReplaceBarcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Sc_BarcodeInfo_ReplaceBarcode");
            entity.Property(e => e.Status).HasComment("S,P,E(建立，在制，结束)");
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();
        });

        modelBuilder.Entity<ScBarCodeInfoZz>(entity =>
        {
            entity.ToTable("Sc_BarCodeInfo_ZZ");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BarCode)
                .HasMaxLength(150)
                .HasDefaultValueSql("((0))", "DF_Sc_BarCodeInfo_ZZ_BarCode");
            entity.Property(e => e.DateTime)
                .HasDefaultValueSql("(getdate())", "DF_Sc_BarCodeInfo_ZZ_DateTime")
                .HasColumnType("datetime");
            entity.Property(e => e.Qty).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Sc_BarCodeInfo_ZZ_Remark");
            entity.Property(e => e.ReplaceBarcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Sc_BarCodeInfo_ZZ_ReplaceBarcode");
            entity.Property(e => e.Status).HasComment("S,P,E(建立，在制，结束)");
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();
        });

        modelBuilder.Entity<ScBarCodeQuan>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Sc_BarcodeQuan");

            entity.ToTable("Sc_BarCodeQuan");

            entity.Property(e => e.BarCode)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Sc_BarCodeQuan_BarCode");
            entity.Property(e => e.DateTime)
                .HasDefaultValueSql("(getdate())", "DF_Sc_BarCodeQuan_DateTime")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<ScBarCodeQuanZz>(entity =>
        {
            entity.ToTable("Sc_BarCodeQuan_ZZ");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BarCode)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Sc_BarCodeQuan_ZZ_BarCode");
            entity.Property(e => e.DateTime)
                .HasDefaultValueSql("(getdate())", "DF_Sc_BarCodeQuan_ZZ_DateTime")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<ScBarCodeTransfer>(entity =>
        {
            entity.HasKey(e => e.Id)
                .HasName("PK__Sc_BarcodeTransf_BAK1129__117F9D94")
                .HasFillFactor(85);

            entity.ToTable("Sc_BarCodeTransfer");

            entity.Property(e => e.BarCode)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Sc_BarCodeTransfer_Barcode");
            entity.Property(e => e.BatchNum)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Sc_BarCodeTransfer_BatchNum");
            entity.Property(e => e.DateTime)
                .HasDefaultValueSql("(getdate())", "DF_Sc_BarCodeTransfer_DateTime")
                .HasColumnType("datetime");
            entity.Property(e => e.Maker)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Sc_BarCodeTransfer_Maker");
            entity.Property(e => e.Qty).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Sc_BarCodeTransfer_Remark");
        });

        modelBuilder.Entity<ScBarCodeTransferZz>(entity =>
        {
            entity.ToTable("Sc_BarCodeTransfer_ZZ");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BarCode)
                .HasMaxLength(200)
                .HasDefaultValue("", "DF_Sc_BarCodeTransfer_ZZ_BarCode");
            entity.Property(e => e.BatchNum)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Sc_BarCodeTransfer_ZZ_BatchNum");
            entity.Property(e => e.DateTime)
                .HasDefaultValueSql("(getdate())", "DF_Sc_BarCodeTransfer_ZZ_DateTime")
                .HasColumnType("datetime");
            entity.Property(e => e.Maker)
                .HasMaxLength(20)
                .HasDefaultValue("", "DF_Sc_BarCodeTransfer_ZZ_Maker");
            entity.Property(e => e.Qty).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(1000)
                .HasDefaultValue("", "DF_Sc_BarCodeTransfer_ZZ_Remark");
        });

        modelBuilder.Entity<ScBarcodeBz>(entity =>
        {
            entity.HasKey(e => e.HinterId).HasName("PK_Sc_BarcodeCP");

            entity.ToTable("Sc_BarcodeBZ");

            entity.HasIndex(e => e.Hbarcode, "IX_Sc_BarcodeBZ").IsUnique();

            entity.Property(e => e.HinterId).HasColumnName("HInterID");
            entity.Property(e => e.Hbarcode)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("HBarcode");
            entity.Property(e => e.HbarcodeCp)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("HBarcodeCP");
            entity.Property(e => e.Hdatetime)
                .HasColumnType("datetime")
                .HasColumnName("hdatetime");
            entity.Property(e => e.HitemId).HasColumnName("HItemID");
            entity.Property(e => e.Hmaker)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("hmaker");
            entity.Property(e => e.Hminpackage).HasColumnName("HMinpackage");
            entity.Property(e => e.HpackageKey)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("", "DF__Sc_Barcod__HPack__7C255952")
                .HasColumnName("HPackageKey");
            entity.Property(e => e.Hquantity).HasColumnName("HQuantity");
            entity.Property(e => e.HresourceId).HasColumnName("HResourceID");
            entity.Property(e => e.Hstatus).HasColumnName("HStatus");
        });

        modelBuilder.Entity<ScControlInBillMain>(entity =>
        {
            entity.HasKey(e => e.HinterId).HasName("PK_Sc_ControlBill");

            entity.ToTable("Sc_ControlInBillMain");

            entity.Property(e => e.HinterId)
                .ValueGeneratedNever()
                .HasColumnName("HInterID");
            entity.Property(e => e.HbillDate)
                .HasColumnType("datetime")
                .HasColumnName("HBillDate");
            entity.Property(e => e.HbillNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("HBillNo");
            entity.Property(e => e.HcheckDate)
                .HasColumnType("datetime")
                .HasColumnName("HCheckDate");
            entity.Property(e => e.Hchecker)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HChecker");
            entity.Property(e => e.HitemDzid1).HasColumnName("HItemDZID1");
            entity.Property(e => e.HitemDzid2).HasColumnName("HItemDZID2");
            entity.Property(e => e.Hlogo).HasColumnName("HLogo");
            entity.Property(e => e.HmakeDate)
                .HasColumnType("datetime")
                .HasColumnName("HMakeDate");
            entity.Property(e => e.Hmaker)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("HMaker");
            entity.Property(e => e.Hreason)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("HReason");
            entity.Property(e => e.Hremark)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("HRemark");
            entity.Property(e => e.Hstatus).HasColumnName("HStatus");
        });

        modelBuilder.Entity<ScControlInBillSub>(entity =>
        {
            entity.HasKey(e => new { e.HinterId, e.HsubId });

            entity.ToTable("Sc_ControlInBillSub");

            entity.Property(e => e.HinterId).HasColumnName("HInterID");
            entity.Property(e => e.HsubId).HasColumnName("HSubID");
            entity.Property(e => e.Hbarcode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HBarcode");
            entity.Property(e => e.HcontrolPositionId).HasColumnName("HControlPositionID");
            entity.Property(e => e.HctlQty)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HCtlQty");
            entity.Property(e => e.HitemId).HasColumnName("HItemID");
            entity.Property(e => e.HpositionId).HasColumnName("HPositionID");
            entity.Property(e => e.Hqty)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HQty");
            entity.Property(e => e.Hremark)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HRemark");
            entity.Property(e => e.Hrepair)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("HRepair");
            entity.Property(e => e.HresourceId).HasColumnName("HResourceID");
        });

        modelBuilder.Entity<ScControlWhy>(entity =>
        {
            entity.HasKey(e => e.HitemId);

            entity.ToTable("Sc_ControlWhy");

            entity.Property(e => e.HitemId).HasColumnName("HItemID");
            entity.Property(e => e.Hname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HName");
            entity.Property(e => e.HparentId).HasColumnName("HParentID");

            entity.HasOne(d => d.Hparent).WithMany(p => p.InverseHparent)
                .HasForeignKey(d => d.HparentId)
                .HasConstraintName("FK_Sc_ControlWhy_Sc_ControlWhy");
        });

        modelBuilder.Entity<ScControlinBillDetail>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Sc_ControlinBillDetail");

            entity.Property(e => e.HinterId).HasColumnName("HInterID");
            entity.Property(e => e.HitemId).HasColumnName("HItemID");
            entity.Property(e => e.Hqty)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HQty");

            entity.HasOne(d => d.Hinter).WithMany()
                .HasForeignKey(d => d.HinterId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Sc_ControlinBillDetail_Sc_ControlInBillMain");
        });

        modelBuilder.Entity<ScCountRecordHjx>(entity =>
        {
            entity.HasKey(e => e.HinterId);

            entity.ToTable("Sc_CountRecord_HJX");

            entity.Property(e => e.HinterId).HasColumnName("HInterID");
            entity.Property(e => e.Hamplitude)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HAmplitude");
            entity.Property(e => e.HbillId).HasColumnName("HBillID");
            entity.Property(e => e.HcompHeight)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HCompHeight");
            entity.Property(e => e.HcompHeightRef)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HCompHeightRef");
            entity.Property(e => e.HcrossSection)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HCrossSection");
            entity.Property(e => e.HdateTime)
                .HasColumnType("datetime")
                .HasColumnName("HDateTime");
            entity.Property(e => e.Hday)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HDay");
            entity.Property(e => e.Henergy)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HEnergy");
            entity.Property(e => e.HerrorNo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HErrorNo");
            entity.Property(e => e.HerrorText)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("HErrorText");
            entity.Property(e => e.Hhour)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HHour");
            entity.Property(e => e.HitemId).HasColumnName("HItemID");
            entity.Property(e => e.Hminute)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HMinute");
            entity.Property(e => e.Hmode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HMode");
            entity.Property(e => e.HparCurve)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HParCurve");
            entity.Property(e => e.Hpressure)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HPressure");
            entity.Property(e => e.HresourceId).HasColumnName("HResourceID");
            entity.Property(e => e.Hsecond)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HSecond");
            entity.Property(e => e.Hsequence)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HSequence");
            entity.Property(e => e.Hsplice)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HSplice");
            entity.Property(e => e.HweldHeight)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HWeldHeight");
            entity.Property(e => e.HweldHeightRef)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HWeldHeightRef");
            entity.Property(e => e.HweldMode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HWeldMode");
            entity.Property(e => e.HweldTime)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HWeldTime");
            entity.Property(e => e.HweldTimeRef)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HWeldTimeRef");
            entity.Property(e => e.Hwidth)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HWidth");
        });

        modelBuilder.Entity<ScMoldTransfer>(entity =>
        {
            entity.ToTable("Sc_MoldTransfer");

            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Sc_MoldTransfer_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Sc_MoldTransfer_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.MoldInfoId).HasComment("模具ID");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Sc_MoldTransfer_Remark");
            entity.Property(e => e.ResourceId).HasComment("机台ID");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
            entity.Property(e => e.WareAreaId).HasComment("库位ID");
            entity.Property(e => e.WareHouseId).HasComment("仓库ID");
        });

        modelBuilder.Entity<ScParaSetting>(entity =>
        {
            entity.HasKey(e => e.HinterId);

            entity.ToTable("Sc_ParaSetting");

            entity.Property(e => e.HinterId).HasColumnName("HInterID");
            entity.Property(e => e.HcreateDate)
                .HasDefaultValueSql("(getdate())", "DF_Sc_ParaSetting_HCreateDate")
                .HasColumnType("datetime")
                .HasColumnName("HCreateDate");
            entity.Property(e => e.HcreateUser)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Sc_ParaSetting_HCreateUser")
                .HasColumnName("HCreateUser");
            entity.Property(e => e.Hstopflag).HasColumnName("HStopflag");
            entity.Property(e => e.HupdateDate)
                .HasDefaultValueSql("(getdate())", "DF_Sc_ParaSetting_HUpdateDate")
                .HasColumnType("datetime")
                .HasColumnName("HUpdateDate");
            entity.Property(e => e.HupdateUser)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Sc_ParaSetting_HUpdateUser")
                .HasColumnName("HUpdateUser");
            entity.Property(e => e.Hxmh)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HXMH");
        });

        modelBuilder.Entity<ScPlanBillBarCodeJh>(entity =>
        {
            entity.HasKey(e => e.HinterId);

            entity.ToTable("Sc_PlanBill_BarCode_JH");

            entity.Property(e => e.HinterId).HasColumnName("HInterID");
            entity.Property(e => e.Hbarcode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HBarcode");
            entity.Property(e => e.Hcpbarcode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HCPBarcode");
            entity.Property(e => e.Hdatetime)
                .HasDefaultValueSql("(getdate())", "DF_Sc_PlanBill_BarCode_JH_HDatetime")
                .HasColumnType("datetime")
                .HasColumnName("HDatetime");
            entity.Property(e => e.HitemId).HasColumnName("HItemID");
            entity.Property(e => e.HitemNumber)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HItemNumber");
            entity.Property(e => e.HplanId).HasColumnName("HPlanID");
        });

        modelBuilder.Entity<ScQchistoryZz>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Sc_QCHistory_ZZ");

            entity.Property(e => e.Hbarcode)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Sc_QCHistory_ZZ_HBarcode")
                .HasColumnName("HBarcode");
            entity.Property(e => e.HbillId).HasColumnName("HBillID");
            entity.Property(e => e.HdateTime)
                .HasDefaultValueSql("(getdate())", "DF_Sc_QCHistory_ZZ_HDateTime")
                .HasColumnType("datetime")
                .HasColumnName("HDateTime");
            entity.Property(e => e.HinterId).HasColumnName("HInterID");
            entity.Property(e => e.Hmaker)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Sc_QCHistory_ZZ_HMaker")
                .HasColumnName("HMaker");
            entity.Property(e => e.Hmakers)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Sc_QCHistory_ZZ_HMakers")
                .HasColumnName("HMakers");
            entity.Property(e => e.HpositionId).HasColumnName("HPositionID");
            entity.Property(e => e.Hqcstatus).HasColumnName("HQCStatus");
            entity.Property(e => e.HreWorkDate)
                .HasDefaultValueSql("(getdate())", "DF_Sc_QCHistory_ZZ_HReWorkDate")
                .HasColumnType("datetime")
                .HasColumnName("HReWorkDate");
            entity.Property(e => e.HreWorkMaker)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Sc_QCHistory_ZZ_HReWorkMaker")
                .HasColumnName("HReWorkMaker");
            entity.Property(e => e.HreWorkStatus).HasColumnName("HReWorkStatus");
            entity.Property(e => e.HreasonId).HasColumnName("HReasonID");
            entity.Property(e => e.HreasonRemark)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Sc_QCHistory_ZZ_HReasonRemark")
                .HasColumnName("HReasonRemark");
            entity.Property(e => e.Hremark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Sc_QCHistory_ZZ_HRemark")
                .HasColumnName("HRemark");
            entity.Property(e => e.HresourceId).HasColumnName("HResourceID");
            entity.Property(e => e.Hstatus).HasColumnName("HStatus");
            entity.Property(e => e.HtestHistoryId).HasColumnName("HTestHistoryID");
        });

        modelBuilder.Entity<ScResourceRecordHjx>(entity =>
        {
            entity.HasKey(e => e.HbarCode);

            entity.ToTable("Sc_ResourceRecord_HJX");

            entity.Property(e => e.HbarCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HBarCode");
            entity.Property(e => e.HdateTime)
                .HasColumnType("datetime")
                .HasColumnName("HDateTime");
            entity.Property(e => e.HinterId).HasColumnName("HInterID");
            entity.Property(e => e.HitemId).HasColumnName("HItemID");
            entity.Property(e => e.HitemNumber)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HItemNumber");
            entity.Property(e => e.Hmaker)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HMaker");
            entity.Property(e => e.HplanId).HasColumnName("HPlanID");
            entity.Property(e => e.Hremark)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HRemark");
            entity.Property(e => e.HresourceId).HasColumnName("HResourceID");
        });

        modelBuilder.Entity<ScRontingInfoJh>(entity =>
        {
            entity.HasKey(e => e.HinterId);

            entity.ToTable("Sc_RontingInfo_JH");

            entity.Property(e => e.HinterId)
                .ValueGeneratedNever()
                .HasColumnName("HInterID");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Sc_RontingInfo_JH_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.HbackLengthMax)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HBackLengthMax");
            entity.Property(e => e.HbackLengthMin)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HBackLengthMin");
            entity.Property(e => e.HcpitemId).HasColumnName("HCPItemID");
            entity.Property(e => e.Hdxxh1)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Sc_RontingInfo_JH_HDXXH1")
                .HasColumnName("HDXXH1");
            entity.Property(e => e.Hdxxh2)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Sc_RontingInfo_JH_HDXXH2")
                .HasColumnName("HDXXH2");
            entity.Property(e => e.Hdz1).HasColumnName("HDZ1");
            entity.Property(e => e.Hdz2).HasColumnName("HDZ2");
            entity.Property(e => e.HfrontLength)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HFrontLength");
            entity.Property(e => e.HitemId1).HasColumnName("HItemID1");
            entity.Property(e => e.HitemId2).HasColumnName("HItemID2");
            entity.Property(e => e.HitemId3).HasColumnName("HItemID3");
            entity.Property(e => e.HitemId4).HasColumnName("HItemID4");
            entity.Property(e => e.HitemId5).HasColumnName("HItemID5");
            entity.Property(e => e.Hjjmax)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HJJMax");
            entity.Property(e => e.Hjjmin)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HJJMin");
            entity.Property(e => e.Hjjstd)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HJJStd");
            entity.Property(e => e.Hremark)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Sc_RontingInfo_JH_HRemark")
                .HasColumnName("HRemark");
            entity.Property(e => e.Hsimilarity)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Sc_RontingInfo_JH_HSimilarity")
                .HasColumnName("HSimilarity");
            entity.Property(e => e.HsixCode)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Sc_RontingInfo_JH_HSixCode")
                .HasColumnName("HSixCode");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Sc_RontingInfo_JH_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Sc_RontingInfo_JH_Remark");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
            entity.Property(e => e.UntwistMax)
                .HasComment("脱绞尺寸最大值")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.UntwistMin)
                .HasComment("脱绞尺寸最小值")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.UntwistStd)
                .HasComment("脱绞尺寸标准值")
                .HasColumnType("decimal(18, 6)");
        });

        modelBuilder.Entity<ScVBarcodebzList>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("sc_v_barcodebzList");

            entity.Property(e => e.Hbarcode)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("HBarcode");
            entity.Property(e => e.HbarcodeCp)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("HBarcodeCP");
            entity.Property(e => e.Hitemid).HasColumnName("hitemid");
            entity.Property(e => e.Hminpackage).HasColumnName("HMinpackage");
            entity.Property(e => e.Hnumber)
                .HasMaxLength(50)
                .HasColumnName("hnumber");
            entity.Property(e => e.Hpackagekey)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("hpackagekey");
            entity.Property(e => e.HresourceId).HasColumnName("HResourceID");
        });

        modelBuilder.Entity<ScVTechnologyRoutingInfo>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Sc_v_Technology_RoutingInfo");

            entity.Property(e => e.ActiveDate)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.CloseDate)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Color).HasMaxLength(150);
            entity.Property(e => e.ColorStd1)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("Color_Std1");
            entity.Property(e => e.ColorStd2)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("Color_Std2");
            entity.Property(e => e.Diameter).HasMaxLength(150);
            entity.Property(e => e.HalfPeelLength1).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.HalfPeelLength2).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.HeatShrinkTubeCode).HasMaxLength(50);
            entity.Property(e => e.HeatShrinkTubeCode1).HasMaxLength(50);
            entity.Property(e => e.HeatShrinkTubeCode2).HasMaxLength(50);
            entity.Property(e => e.HeatShrinkTubeName).HasMaxLength(150);
            entity.Property(e => e.HeatShrinkTubeName1).HasMaxLength(150);
            entity.Property(e => e.HeatShrinkTubeName2).HasMaxLength(150);
            entity.Property(e => e.Length).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.MaterialArea).HasMaxLength(50);
            entity.Property(e => e.MaterialCode).HasMaxLength(50);
            entity.Property(e => e.MaterialType).HasMaxLength(20);
            entity.Property(e => e.PeelingLength).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Process).HasMaxLength(50);
            entity.Property(e => e.Process1).HasMaxLength(50);
            entity.Property(e => e.Process2).HasMaxLength(50);
            entity.Property(e => e.ProductMaterialCode).HasMaxLength(50);
            entity.Property(e => e.ProductMaterialName).HasMaxLength(150);
            entity.Property(e => e.ProjectCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ProjectName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.RoutingFlowCode).HasMaxLength(500);
            entity.Property(e => e.RoutingFlowName).HasMaxLength(500);
            entity.Property(e => e.RoutingFlowRemark).HasMaxLength(500);
            entity.Property(e => e.SealCode1).HasMaxLength(50);
            entity.Property(e => e.SealCode2).HasMaxLength(50);
            entity.Property(e => e.SealName1).HasMaxLength(150);
            entity.Property(e => e.SealName2).HasMaxLength(150);
            entity.Property(e => e.StripLength).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.StripLength1).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.StripLength2).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TerminalCode).HasMaxLength(50);
            entity.Property(e => e.TerminalCode1).HasMaxLength(50);
            entity.Property(e => e.TerminalCode2).HasMaxLength(50);
            entity.Property(e => e.TerminalName).HasMaxLength(150);
            entity.Property(e => e.TerminalName1).HasMaxLength(150);
            entity.Property(e => e.TerminalName2).HasMaxLength(150);
            entity.Property(e => e.WireCode).HasMaxLength(50);
            entity.Property(e => e.WireModel).HasMaxLength(150);
            entity.Property(e => e.WireType).HasMaxLength(150);
        });

        modelBuilder.Entity<ScVWeldGroup>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("sc_v_WeldGroup");

            entity.Property(e => e.Hcolour)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HColour");
            entity.Property(e => e.HinterId).HasColumnName("HInterID");
            entity.Property(e => e.HitemId).HasColumnName("HItemID");
            entity.Property(e => e.HitemNumber)
                .HasMaxLength(50)
                .HasColumnName("HItemNumber");
            entity.Property(e => e.HlineDiameter)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HLineDiameter");
            entity.Property(e => e.Hposition)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HPosition");
            entity.Property(e => e.Hremark)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HRemark");
            entity.Property(e => e.HreplaceFrontNumber).HasColumnName("HReplaceFrontNumber");
            entity.Property(e => e.HweldInformationId).HasColumnName("HWeldInformationID");
        });

        modelBuilder.Entity<Subactualtemp>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("subactualtemp");

            entity.Property(e => e.ActualQuantity).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Barcode)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.BatchNum)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.LastUpdateDate).HasColumnType("datetime");
            entity.Property(e => e.LotNumber).HasMaxLength(500);
            entity.Property(e => e.MinPackage).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Quantity).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.ReceivedQuantity).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark).HasMaxLength(150);
            entity.Property(e => e.Template).HasMaxLength(150);
        });

        modelBuilder.Entity<SynConfig>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__SyncConf__3214EC07BDCB0F8C");

            entity.ToTable("SynConfig");

            entity.HasIndex(e => e.IsActive, "IX_SyncConfig_IsActive");

            entity.HasIndex(e => e.LastSyncTime, "IX_SyncConfig_LastSyncTime");

            entity.HasIndex(e => e.BusinessTypeCode, "UQ__SyncConf__00724F5E42351C3C").IsUnique();

            entity.Property(e => e.BusinessDescription).HasMaxLength(200);
            entity.Property(e => e.BusinessTypeCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CreateTime).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.ExecuteFrequency).HasDefaultValue(60);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Remarks).HasMaxLength(500);
            entity.Property(e => e.TargetStoredProcedure).HasMaxLength(100);
            entity.Property(e => e.TargetTable).HasMaxLength(100);
            entity.Property(e => e.UpdateTime).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<SyncAnDeng>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Sync_AnDeng");

            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.LastUpdateDate).HasColumnType("datetime");
            entity.Property(e => e.Value).HasMaxLength(500);
        });

        modelBuilder.Entity<SyncHmwcsrecord>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Sync_HMWCSRecord");

            entity.Property(e => e.BarCode)
                .HasMaxLength(500)
                .HasDefaultValue("‘’", "DF_Sync_HMWCSRecord_BarCode");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())", "DF_Sync_HMWCSRecord_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.FromWareAreaCode)
                .HasMaxLength(500)
                .HasDefaultValue("‘’", "DF_Sync_HMWCSRecord_FromWareAreaCode");
            entity.Property(e => e.LastUpdateDate)
                .HasDefaultValueSql("(getdate())", "DF_Sync_HMWCSRecord_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.MaterialCode).HasMaxLength(150);
            entity.Property(e => e.PackCode)
                .HasMaxLength(500)
                .HasDefaultValue("‘’", "DF_Sync_HMWCSRecord_PackCode");
            entity.Property(e => e.QueryStnWlinfoId).HasColumnName("QueryStnWLInfoId");
            entity.Property(e => e.Remark).HasDefaultValue("", "DF_Sync_HMWCSRecord_Remark");
            entity.Property(e => e.TaskNo)
                .HasMaxLength(150)
                .HasDefaultValueSql("((0))", "DF_Sync_HMWCSRecord_TaskId");
            entity.Property(e => e.TaskType)
                .HasMaxLength(500)
                .HasDefaultValue("‘’", "DF_Sync_HMWCSRecord_TaskType");
            entity.Property(e => e.ToWareAreaCode)
                .HasMaxLength(500)
                .HasDefaultValue("‘’", "DF_Sync_HMWCSRecord_ToWareAreaCode");
            entity.Property(e => e.Weight).HasColumnType("decimal(18, 6)");
        });

        modelBuilder.Entity<SyncRcsrecord>(entity =>
        {
            entity.ToTable("Sync_RCSRecord");

            entity.HasIndex(e => e.BarCode, "IX_Sync_RCSRecord");

            entity.HasIndex(e => e.FromWareAreaCode, "IX_Sync_RCSRecord_1");

            entity.HasIndex(e => e.ToWareAreaCode, "IX_Sync_RCSRecord_2");

            entity.Property(e => e.BarCode)
                .HasMaxLength(150)
                .HasDefaultValue("‘’", "DF_Sync_RCSRecord_BarCode");
            entity.Property(e => e.CreateDate).HasDefaultValueSql("(getdate())", "DF_Sync_RCSRecord_CreateDate");
            entity.Property(e => e.FromWareAreaCode)
                .HasMaxLength(150)
                .HasDefaultValue("‘’", "DF_Sync_RCSRecord_FromWareAreaCode");
            entity.Property(e => e.LastUpdateDate)
                .HasDefaultValueSql("(getdate())", "DF_Sync_RCSRecord_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.PackCode)
                .HasMaxLength(500)
                .HasDefaultValue("‘’", "DF_Sync_RCSRecord_PackCode");
            entity.Property(e => e.Remark).HasDefaultValue("", "DF_Sync_RCSRecord_Remark");
            entity.Property(e => e.TaskType)
                .HasMaxLength(500)
                .HasDefaultValue("‘’", "DF_Sync_RCSRecord_TaskType");
            entity.Property(e => e.ToWareAreaCode)
                .HasMaxLength(150)
                .HasDefaultValue("‘’", "DF_Sync_RCSRecord_ToWareAreaCode");
            entity.Property(e => e.Weight).HasColumnType("decimal(18, 6)");
        });

        modelBuilder.Entity<SyncRecord>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Sync_Record");

            entity.Property(e => e.BillType).HasMaxLength(100);
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Sync_Record_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.ErpId)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Sync_Record_ErpId");
            entity.Property(e => e.ErpNo)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Sync_Record_ErpNo");
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.KeyValue).HasMaxLength(100);
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Sync_Record_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
            entity.Property(e => e.SyncJson).HasDefaultValueSql("((0))", "DF_Table_1_SyncCount");
        });

        modelBuilder.Entity<SyncResourceErr>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Sync_ResourceErr");

            entity.Property(e => e.Code).HasMaxLength(150);
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.LastUpdateDate).HasColumnType("datetime");
            entity.Property(e => e.Msg).HasMaxLength(500);
            entity.Property(e => e.MsgCreateDate).HasColumnType("datetime");
            entity.Property(e => e.MsgId).HasMaxLength(150);
            entity.Property(e => e.Remark).HasMaxLength(150);
            entity.Property(e => e.ResourceCode).HasMaxLength(150);
        });

        modelBuilder.Entity<SysApplication>(entity =>
        {
            entity.ToTable("Sys_Application");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.AppKey)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Sys_Application_AppKey");
            entity.Property(e => e.AppSecret)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Sys_Application_AppSecret");
            entity.Property(e => e.CreateTime)
                .HasDefaultValueSql("(getdate())", "DF_Sys_Application_CreateTime")
                .HasColumnType("datetime");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Sys_Application_Name");
            entity.Property(e => e.Remark)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Sys_Application_Remark");
            entity.Property(e => e.ReturnUrl)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Sys_Application_ReturnUrl");
        });

        modelBuilder.Entity<SysBillOperationRecord>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Sys_BillOperationRecord");

            entity.Property(e => e.BillId).HasComment("单据Id");
            entity.Property(e => e.BillTypeId)
                .HasComment("单据类型")
                .HasDefaultValueSql("('')", "DF_Sys_BillOperationRecord_BillType");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Sys_BillOperationRecord_CreateDate");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Sys_BillOperationRecord_LastUpdateDate");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Operation).HasComment("操作");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
        });

        modelBuilder.Entity<SysDept>(entity =>
        {
            entity.ToTable("Sys_Dept");

            entity.Property(e => e.ApprovalFlag).HasComment("部门审批终止点");
            entity.Property(e => e.CreateDate).HasDefaultValueSql("(getdate())", "DF_Sys_Dept_CreateDate");
            entity.Property(e => e.CustomCode)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Sys_Dept_CustomCode");
            entity.Property(e => e.DeptType)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Sys_Dept_DeptType");
            entity.Property(e => e.Description)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Sys_Dept_Description");
            entity.Property(e => e.Erpid)
                .HasComment("erpid")
                .HasColumnName("ERPid");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Sys_Dept_LastUpdateDate");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Sys_Dept_Name");
            entity.Property(e => e.Remark)
                .HasMaxLength(500)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Sys_Dept_Remark");
        });

        modelBuilder.Entity<SysDictionary>(entity =>
        {
            entity.ToTable("Sys_Dictionary");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())", "DF_Sys_Dictionary_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.Description)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Sys_Dictionary_Description");
            entity.Property(e => e.KeyCode)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Sys_Dictionary_KeyCode");
            entity.Property(e => e.KeyName)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Sys_Dictionary_KeyName");
            entity.Property(e => e.KeyValue)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Sys_Dictionary_KeyValue");
            entity.Property(e => e.LastUpdateDate)
                .HasDefaultValueSql("(getdate())", "DF_Sys_Dictionary_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Sys_Dictionary_Type");
        });

        modelBuilder.Entity<SysEntity>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_gy_Entity");

            entity.ToTable("sys_Entity");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_sys_Entity_Code");
            entity.Property(e => e.HcustCodeKzzdb)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_sys_Entity_HCustCode_KZZDB")
                .HasColumnName("HCustCode_KZZDB");
            entity.Property(e => e.HsupplierCodeKzzdb)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_sys_Entity_HSupplierCode_KZZDB")
                .HasColumnName("HSupplierCode_KZZDB");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_sys_Entity_Name");
            entity.Property(e => e.Remark)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_sys_Entity_Remark");
        });

        modelBuilder.Entity<SysFeedingInfo>(entity =>
        {
            entity.ToTable("Sys_FeedingInfo");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BatchNum)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Sys_FeedingInfo_Batch_Num")
                .HasColumnName("Batch_Num");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())", "DF_Sys_FeedingInfo_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateDate)
                .HasDefaultValueSql("(getdate())", "DF_Sys_FeedingInfo_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.ShiftName)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Sys_FeedingInfo_ShiftName");
        });

        modelBuilder.Entity<SysFilter>(entity =>
        {
            entity.ToTable("Sys_Filter");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Code).HasMaxLength(100);
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())", "DF_Sys_Filter_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateDate)
                .HasDefaultValueSql("(getdate())", "DF_Sys_Filter_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.Url).HasMaxLength(100);
        });

        modelBuilder.Entity<SysFlowManagement>(entity =>
        {
            entity.HasKey(e => e.HinterId);

            entity.ToTable("Sys_FlowManagement");

            entity.Property(e => e.HinterId).HasColumnName("HInterID");
            entity.Property(e => e.HbillType)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Sys_FlowManagement_HBillType")
                .HasColumnName("HBillType");
            entity.Property(e => e.HflowId).HasColumnName("HFlowID");
            entity.Property(e => e.Horder).HasColumnName("HOrder");
        });

        modelBuilder.Entity<SysLog>(entity =>
        {
            entity.ToTable("Sys_Logs");

            entity.HasIndex(e => e.CreateTime, "IX_Sys_Logs");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreateTime)
                .HasDefaultValueSql("(getdate())", "DF_Sys_LogRuntime_CreateTime")
                .HasColumnType("datetime");
            entity.Property(e => e.LogLevel).HasDefaultValue("", "DF_Sys_Logs_LogLevel");
            entity.Property(e => e.Logger).HasDefaultValue("", "DF_Sys_LogRuntime_Logger");
            entity.Property(e => e.OperateName).HasDefaultValue("", "DF_Sys_LogRuntime_OperateName");
            entity.Property(e => e.Operation).HasDefaultValue("", "DF_Sys_Logs_Operation");
            entity.Property(e => e.Reault).HasDefaultValue("", "DF_Sys_Logs_Reault");
            entity.Property(e => e.ThreadId).HasDefaultValue(0, "DF_Sys_LogRuntime_ThreadId");
            entity.Property(e => e.UserId).HasDefaultValue(0L, "DF_Sys_Logs_UserId");
            entity.Property(e => e.UserIp)
                .HasDefaultValue("", "DF_Sys_LogRuntime_UserIP")
                .HasColumnName("UserIP");
            entity.Property(e => e.UserName).HasDefaultValue("", "DF_Sys_Logs_UserName");
        });

        modelBuilder.Entity<SysMesAuthority>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Sys_MesAuthority");

            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Sys_MesAuthority_Code");
            entity.Property(e => e.Hicon)
                .HasMaxLength(500)
                .HasColumnName("HIcon");
            entity.Property(e => e.Htype)
                .HasMaxLength(50)
                .HasColumnName("HType");
            entity.Property(e => e.Hurl)
                .HasMaxLength(500)
                .HasColumnName("HUrl");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_Sys_MesAuthority_Name");
            entity.Property(e => e.Status).HasComment("1:正常验证，0：不验证了");
        });

        modelBuilder.Entity<SysMessage>(entity =>
        {
            entity.ToTable("Sys_Message");

            entity.Property(e => e.FromPkid).HasColumnName("FromPKId");
            entity.Property(e => e.FromTable)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Sys_Message_FromTable");
            entity.Property(e => e.MsgContent)
                .HasMaxLength(3500)
                .HasDefaultValue("", "DF_Sys_Message_MsgContent");
            entity.Property(e => e.MsgData).HasDefaultValue("");
            entity.Property(e => e.MsgType)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Table_1_Type");
            entity.Property(e => e.RecordTime)
                .HasDefaultValueSql("(getdate())", "DF_Sys_Message_RecordTime")
                .HasColumnType("datetime");
            entity.Property(e => e.SendStatus).HasComment("0未发送，1发送成功，2发送失败，3已撤回，4已读，5已确认，6已完成");
            entity.Property(e => e.SendTime)
                .HasDefaultValueSql("(getdate())", "DF_Sys_Message_SendTime")
                .HasColumnType("datetime");
            entity.Property(e => e.Title)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Sys_Message_Title");
        });

        modelBuilder.Entity<SysModule>(entity =>
        {
            entity.ToTable("Sys_Module");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Code)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Sys_Module_Code");
            entity.Property(e => e.CreateTime)
                .HasDefaultValueSql("(getdate())", "DF_Sys_Module_CreateTim")
                .HasColumnType("datetime");
            entity.Property(e => e.HotKey)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Sys_Module_HotKey");
            entity.Property(e => e.IconName)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Sys_Module_IconName");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Sys_Module_Name");
            entity.Property(e => e.NameEnUs)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Sys_Module_Name_en_us")
                .HasColumnName("Name_en_us");
            entity.Property(e => e.NameViVn)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Sys_Module_Name_vi_vn")
                .HasColumnName("Name_vi_vn");
            entity.Property(e => e.NameZhTw)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Sys_Module_Name_zh_tw")
                .HasColumnName("Name_zh_tw");
            entity.Property(e => e.Type).HasComment("菜单类型");
            entity.Property(e => e.Url)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Sys_Module_Url");
        });

        modelBuilder.Entity<SysModuleButton>(entity =>
        {
            entity.ToTable("Sys_ModuleButtons");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Class)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Sys_ModuleButtons_Class");
            entity.Property(e => e.Description)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Sys_ModuleButtons_Description");
            entity.Property(e => e.DomId)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Sys_ModuleButtons_DomId");
            entity.Property(e => e.ExtAttr)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Sys_ModuleButtons_ExtAttr");
            entity.Property(e => e.Icon)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Sys_ModuleButtons_Icon");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Sys_ModuleButtons_Name");
            entity.Property(e => e.ParentDomId)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Sys_ModuleButtons_Type");
            entity.Property(e => e.Script)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Sys_ModuleButtons_Script");
        });

        modelBuilder.Entity<SysOperation>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Sys_Operation");

            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Sys_Operation_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Sys_Operation_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Operation)
                .HasMaxLength(150)
                .HasComment("操作")
                .HasDefaultValue("", "DF_Table_1_Project");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
        });

        modelBuilder.Entity<SysOperationFlow>(entity =>
        {
            entity.HasKey(e => e.HinterId);

            entity.ToTable("Sys_OperationFlow");

            entity.Property(e => e.HinterId).HasColumnName("HInterID");
            entity.Property(e => e.HareaCode)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Sys_OperationFlow_HAreaCode")
                .HasColumnName("HAreaCode");
            entity.Property(e => e.Hname)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Sys_OperationFlow_HName")
                .HasColumnName("HName");
            entity.Property(e => e.Hnumber)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Sys_OperationFlow_HNumber")
                .HasColumnName("HNumber");
            entity.Property(e => e.Hstatus).HasColumnName("HStatus");
            entity.Property(e => e.Hwhcode)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Sys_OperationFlow_HWHCode")
                .HasColumnName("HWHCode");
        });

        modelBuilder.Entity<SysParam>(entity =>
        {
            entity.ToTable("Sys_Param");

            entity.Property(e => e.DataSourceExp)
                .HasMaxLength(1500)
                .HasDefaultValue("", "DF_Sys_Param_DataSourceExp");
            entity.Property(e => e.ExtAttr)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Sys_Param_ExtAttr");
            entity.Property(e => e.ParaName)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Sys_Param_ParaName");
            entity.Property(e => e.ParaText)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Table_1_ParaKey");
            entity.Property(e => e.ParaValue)
                .HasMaxLength(3500)
                .HasDefaultValue("", "DF_Sys_Param_ParaValue");
            entity.Property(e => e.PataNote)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Sys_Param_PataNote");
            entity.Property(e => e.RehExp)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Sys_Param_RehExp");
        });

        modelBuilder.Entity<SysPeriod>(entity =>
        {
            entity.ToTable("Sys_Period");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.HendDate).HasColumnName("HEndDate");
            entity.Property(e => e.Hmonth).HasColumnName("HMonth");
            entity.Property(e => e.HstartDate).HasColumnName("HStartDate");
        });

        modelBuilder.Entity<SysPosition>(entity =>
        {
            entity.ToTable("Sys_Position");

            entity.Property(e => e.ApprovalFlag).HasComment("部门审批终止点");
            entity.Property(e => e.CreateDate).HasDefaultValueSql("(getdate())", "DF_Sys_Position_CreateDate");
            entity.Property(e => e.CustomCode)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Sys_Position_CustomCode");
            entity.Property(e => e.Description)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Sys_Position_Description");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Sys_Position_LastUpdateDate");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Sys_Position_Name");
            entity.Property(e => e.PositionType)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Sys_Position_PositionType");
            entity.Property(e => e.Remark)
                .HasMaxLength(500)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Sys_Position_Remark");
        });

        modelBuilder.Entity<SysRelation>(entity =>
        {
            entity.ToTable("Sys_Relations");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.AppName)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Sys_Relations_AppName");
            entity.Property(e => e.CreateTime)
                .HasDefaultValueSql("(getdate())", "DF_Sys_Relations_CreateTime")
                .HasColumnType("datetime");
            entity.Property(e => e.Description)
                .HasMaxLength(100)
                .HasDefaultValue("", "DF_Sys_Relations_Description");
            entity.Property(e => e.RelationKey)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Sys_Relations_QueryKey");
        });

        modelBuilder.Entity<SysRole>(entity =>
        {
            entity.ToTable("Sys_Role");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.AppName)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Sys_Role_AppName");
            entity.Property(e => e.CreateTime)
                .HasDefaultValueSql("(getdate())", "DF_Sys_Role_CreateTime")
                .HasColumnType("datetime");
            entity.Property(e => e.Description)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Sys_Role_Description");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Sys_Role_Name");
        });

        modelBuilder.Entity<SysTableMain>(entity =>
        {
            entity.ToTable("Sys_TableMain");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.JsonData).HasColumnName("JSonData");
            entity.Property(e => e.LastUpdateDate).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.Remark).HasMaxLength(50);
        });

        modelBuilder.Entity<SysTableSub>(entity =>
        {
            entity.ToTable("Sys_TableSub");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.DefaultValue).HasMaxLength(50);
            entity.Property(e => e.ExeclColFlag).HasComment("是否导出");
            entity.Property(e => e.Explain)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Sys_TableSub_Explain");
            entity.Property(e => e.FieldName).HasMaxLength(50);
            entity.Property(e => e.FieldType).HasMaxLength(50);
            entity.Property(e => e.FromField).HasMaxLength(50);
            entity.Property(e => e.FromTable).HasMaxLength(50);
            entity.Property(e => e.LastUpdateDate).HasColumnType("datetime");
            entity.Property(e => e.No).HasComment("导出顺序");
            entity.Property(e => e.Remark).HasMaxLength(50);
        });

        modelBuilder.Entity<SysUser>(entity =>
        {
            entity.ToTable("Sys_User");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Account)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Sys_User_Account");
            entity.Property(e => e.ArrivalDate)
                .HasDefaultValueSql("(getdate())", "DF_Sys_User_ArrivalDate")
                .HasColumnType("datetime");
            entity.Property(e => e.Avatar)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Sys_User_Avatar");
            entity.Property(e => e.CreateTime)
                .HasDefaultValueSql("(getdate())", "DF_Sys_User_CreateTime")
                .HasColumnType("datetime");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Sys_User_Email");
            entity.Property(e => e.Htype)
                .HasDefaultValue("", "DF_Sys_User_HType")
                .HasColumnName("HType");
            entity.Property(e => e.Mobile)
                .HasMaxLength(20)
                .HasDefaultValue("", "DF_Sys_User_Mobile");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Sys_User_Name");
            entity.Property(e => e.Password)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Sys_User_Password");
            entity.Property(e => e.RegistrationId)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Sys_User_RegistrationId");
            entity.Property(e => e.Signature)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Sys_User_Signature");
            entity.Property(e => e.WareHouseId).HasComment("仓库ID");
            entity.Property(e => e.Whids)
                .HasDefaultValue("", "DF_Sys_User_WHIDs")
                .HasColumnName("WHIDs");
        });

        modelBuilder.Entity<SysUserFaceFeature>(entity =>
        {
            entity.ToTable("Sys_UserFaceFeature");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreateTime)
                .HasDefaultValueSql("(getdate())", "DF_Sys_UserFaceFeature_CreateTime")
                .HasColumnType("datetime");
            entity.Property(e => e.FaceContent)
                .HasDefaultValueSql("(0x00)", "DF_Sys_UserFaceFeature_FaceContent")
                .HasColumnType("image");
            entity.Property(e => e.FaceFeature)
                .HasMaxLength(400)
                .HasDefaultValue("", "DF_Sys_UserFaceFeature_FaceFeature");
        });

        modelBuilder.Entity<Sysdiagram>(entity =>
        {
            entity.HasKey(e => e.DiagramId).HasName("PK__sysdiagr__C2B05B613B445275");

            entity.ToTable("sysdiagrams");

            entity.HasIndex(e => new { e.PrincipalId, e.Name }, "UK_principal_name").IsUnique();

            entity.Property(e => e.DiagramId).HasColumnName("diagram_id");
            entity.Property(e => e.Definition).HasColumnName("definition");
            entity.Property(e => e.Name)
                .HasMaxLength(128)
                .HasColumnName("name");
            entity.Property(e => e.PrincipalId).HasColumnName("principal_id");
            entity.Property(e => e.Version).HasColumnName("version");
        });

        modelBuilder.Entity<SystemWebApiSetting>(entity =>
        {
            entity.ToTable("System_WebApiSetting");

            entity.Property(e => e.JsonColumn)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.JsonTable)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.RequestBoby)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.RequestHeader)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.SourceColumn)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.SourceTable)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.SyncCode)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_System_WebApiSetting_SyncCode");
            entity.Property(e => e.TableSubColumn)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.TableSubName)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.WebApiName)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasDefaultValue("", "DF_System_WebApiSetting_WebApiName");
            entity.Property(e => e.WebApiType)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.WebApiUrl)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("WebApiURL");
        });

        modelBuilder.Entity<TechnologyBom>(entity =>
        {
            entity.ToTable("Technology_BOM", tb => tb.HasComment("BOM信息"));

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.ActiveDate)
                .HasComment("生效时间")
                .HasDefaultValueSql("(getdate())", "DF_Technology_BOM_ActiveDate");
            entity.Property(e => e.BomVersion)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Technology_BOM_ParentBomVersion1");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Technology_BOM_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Technology_BOM_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Line)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Technology_BOM_Line");
            entity.Property(e => e.LossDate)
                .HasComment("失效时间")
                .HasDefaultValue(new DateOnly(9999, 12, 31), "DF_Technology_BOM_LossDate");
            entity.Property(e => e.LossQuantity)
                .HasComment("损耗")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.MaterialId).HasComment("物料ID");
            entity.Property(e => e.ParentBomVersion)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Technology_BOM_BomCode");
            entity.Property(e => e.ParentMaterialId).HasComment("父级ID");
            entity.Property(e => e.Quantity)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Technology_BOM_Remark");
            entity.Property(e => e.Stage)
                .HasMaxLength(150)
                .HasComment("阶段")
                .HasDefaultValue("", "DF_Technology_BOM_Stage");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
        });

        modelBuilder.Entity<TechnologyProcess>(entity =>
        {
            entity.ToTable("Technology_Process");

            entity.HasIndex(e => e.Hnumber, "IX_Technology_Process").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasComment("ID");
            entity.Property(e => e.HcreateDate)
                .HasComment("创建时间")
                .HasColumnType("datetime")
                .HasColumnName("HCreateDate");
            entity.Property(e => e.HcreateUserId)
                .HasComment("创建人ID")
                .HasColumnName("HCreateUserID");
            entity.Property(e => e.HlastUpdateDate)
                .HasComment("最后修改时间")
                .HasColumnType("datetime")
                .HasColumnName("HLastUpdateDate");
            entity.Property(e => e.HlastUpdateUserId)
                .HasComment("最后修改人ID")
                .HasColumnName("HLastUpdateUserID");
            entity.Property(e => e.Hname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("工序名称")
                .HasColumnName("HName");
            entity.Property(e => e.Hnumber)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasComment("工序编码")
                .HasColumnName("HNumber");
            entity.Property(e => e.Hremark)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasComment("备注")
                .HasColumnName("HRemark");
            entity.Property(e => e.Hstopflag)
                .HasComment("停用标识")
                .HasColumnName("HStopflag");
        });

        modelBuilder.Entity<TechnologyProcessFlowMain>(entity =>
        {
            entity.ToTable("Technology_ProcessFlowMain", tb => tb.HasComment("工艺流主表"));

            entity.Property(e => e.Id).HasComment("单据ID");
            entity.Property(e => e.BillCode)
                .HasMaxLength(500)
                .HasComment("单据编码")
                .HasDefaultValue("", "DF_Technology_ProcessFlowMain_BillCode");
            entity.Property(e => e.BillDate)
                .HasComment("单据日期")
                .HasDefaultValueSql("(getdate())", "DF_Technology_ProcessFlowMain_BillDate");
            entity.Property(e => e.BillName)
                .HasMaxLength(500)
                .HasComment("单据名称")
                .HasDefaultValue("", "DF_Technology_ProcessFlowMainBillName");
            entity.Property(e => e.BillTypeId).HasComment("单据分类ID");
            entity.Property(e => e.CreateDate)
                .HasComment("创建日期")
                .HasDefaultValueSql("(getdate())", "DF_Technology_ProcessFlowMain_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Technology_ProcessFlowMain_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Remark)
                .HasMaxLength(500)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Technology_ProcessFlowMain_Remark");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
        });

        modelBuilder.Entity<TechnologyProcessFlowMainZz>(entity =>
        {
            entity.ToTable("Technology_ProcessFlowMain_ZZ", tb => tb.HasComment("工艺流主表"));

            entity.Property(e => e.Id).HasComment("单据ID");
            entity.Property(e => e.BillCode)
                .HasMaxLength(500)
                .HasComment("单据编码")
                .HasDefaultValue("", "DF_Technology_ProcessFlowMain_ZZ_BillCode");
            entity.Property(e => e.BillDate)
                .HasComment("单据日期")
                .HasDefaultValueSql("(getdate())", "DF_Technology_ProcessFlowMain_ZZ_BillDate");
            entity.Property(e => e.BillName)
                .HasMaxLength(500)
                .HasComment("单据名称")
                .HasDefaultValue("", "DF_Technology_ProcessFlowMain_ZZBillName");
            entity.Property(e => e.BillTypeId).HasComment("单据分类ID");
            entity.Property(e => e.CreateDate)
                .HasComment("创建日期")
                .HasDefaultValueSql("(getdate())", "DF_Technology_ProcessFlowMain_ZZ_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Technology_ProcessFlowMain_ZZ_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Remark)
                .HasMaxLength(500)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Technology_ProcessFlowMain_ZZ_Remark");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
        });

        modelBuilder.Entity<TechnologyProcessFlowSub>(entity =>
        {
            entity.ToTable("Technology_ProcessFlowSub", tb => tb.HasComment("工艺流子表"));

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())")
                .HasComment("创建时间")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasDefaultValueSql("(getdate())")
                .HasComment("最后修改时间")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.MainId).HasComment("主表ID");
            entity.Property(e => e.ProcessId).HasComment("工序ID");
            entity.Property(e => e.Remark)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasComment("备注");
            entity.Property(e => e.Sort).HasComment("顺序号");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
        });

        modelBuilder.Entity<TechnologyProcessFlowSubZz>(entity =>
        {
            entity.ToTable("Technology_ProcessFlowSub_ZZ", tb => tb.HasComment("工艺流子表"));

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())")
                .HasComment("创建时间")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasDefaultValueSql("(getdate())")
                .HasComment("最后修改时间")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.MainId).HasComment("主表ID");
            entity.Property(e => e.ProcessId).HasComment("工序ID");
            entity.Property(e => e.Remark)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasDefaultValue("")
                .HasComment("备注");
            entity.Property(e => e.Sort).HasComment("顺序号");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
        });

        modelBuilder.Entity<TechnologyRouting>(entity =>
        {
            entity.ToTable("Technology_Routing");

            entity.HasIndex(e => e.HmaterialId, "IX_Technology_Routing").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasComment("ID");
            entity.Property(e => e.HcreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Technology_Routing_HCreateDate")
                .HasColumnType("datetime")
                .HasColumnName("HCreateDate");
            entity.Property(e => e.HcreateUserId)
                .HasComment("创建人ID")
                .HasDefaultValue(0L, "DF_Technology_Routing_HCreateUserID")
                .HasColumnName("HCreateUserID");
            entity.Property(e => e.HlastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Technology_Routing_HLastUpdateDate")
                .HasColumnType("datetime")
                .HasColumnName("HLastUpdateDate");
            entity.Property(e => e.HlastUpdateUserId)
                .HasComment("最后修改人ID")
                .HasDefaultValue(0L, "DF_Technology_Routing_HLastUpdateUserID")
                .HasColumnName("HLastUpdateUserID");
            entity.Property(e => e.HmaterialId)
                .HasComment("物料ID")
                .HasColumnName("HMaterialID");
            entity.Property(e => e.Hpiecetime)
                .HasDefaultValue(0m, "DF_Technology_Routing_HPiecetime")
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HPiecetime");
            entity.Property(e => e.Hremark)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasComment("备注")
                .HasColumnName("HRemark");
            entity.Property(e => e.Hstopflag)
                .HasComment("停用标识")
                .HasColumnName("HStopflag");
        });

        modelBuilder.Entity<TechnologyRoutingInfo>(entity =>
        {
            entity.HasKey(e => e.Id).HasFillFactor(85);

            entity.ToTable("Technology_RoutingInfo");

            entity.Property(e => e.ActiveDate)
                .HasDefaultValueSql("(getdate())", "DF_Technology_RoutingInfo_ActiveDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CloseDate)
                .HasDefaultValue(new DateTime(9999, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "DF_Technology_RoutingInfo_CloseDate")
                .HasColumnType("datetime");
            entity.Property(e => e.Color)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Technology_RoutingInfo_Color");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())", "DF_Technology_RoutingInfo_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.Diameter)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Technology_RoutingInfo_Diameter");
            entity.Property(e => e.DrawingNo)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Technology_RoutingInfo_DrawingNo_1");
            entity.Property(e => e.HalfPeelLength1)
                .HasComment("半剥长度A")
                .HasColumnType("decimal(18, 2)");
            entity.Property(e => e.HalfPeelLength2)
                .HasComment("半剥长度B")
                .HasColumnType("decimal(18, 2)");
            entity.Property(e => e.HeatShrinkTubeRemark1)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Technology_RoutingInfo_TubeRemark");
            entity.Property(e => e.HeatShrinkTubeRemark2)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Technology_RoutingInfo_TubeRemark11");
            entity.Property(e => e.LastUpdateDate)
                .HasDefaultValueSql("(getdate())", "DF_Technology_RoutingInfo_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.Length).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.MaterialArea)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Technology_RoutingInfo_MaterialArea");
            entity.Property(e => e.PeelingLength).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Process)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Technology_RoutingInfo_Process11");
            entity.Property(e => e.Process1)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Technology_RoutingInfo_Process1");
            entity.Property(e => e.Process2)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Technology_RoutingInfo_Process11_1");
            entity.Property(e => e.ProcessId).HasComment("¹¤Ðò");
            entity.Property(e => e.ProjectId).HasComment("库位");
            entity.Property(e => e.ProjectNo)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Technology_RoutingInfo_ProjectNo");
            entity.Property(e => e.Remark)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Technology_RoutingInfo_Remark");
            entity.Property(e => e.ShippingArea)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Technology_RoutingInfo_ShippingArea");
            entity.Property(e => e.StandardTime).HasColumnType("decimal(18, 3)");
            entity.Property(e => e.StripLength).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.StripLength1).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.StripLength2).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.StripLengthMax1).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.StripLengthMax2).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.WireType)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Technology_RoutingInfo_WireType");
        });

        modelBuilder.Entity<TechnologyRoutingInfoZz>(entity =>
        {
            entity.HasKey(e => e.Id).HasFillFactor(85);

            entity.ToTable("Technology_RoutingInfo_ZZ");

            entity.Property(e => e.ActiveDate)
                .HasDefaultValueSql("(getdate())", "DF_Technology_RoutingInfo_ZZ_ActiveDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CloseDate)
                .HasDefaultValue(new DateTime(9999, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "DF_Technology_RoutingInfo_ZZ_CloseDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())", "DF_Technology_RoutingInfo_ZZ_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateDate)
                .HasDefaultValueSql("(getdate())", "DF_Technology_RoutingInfo_ZZ_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.Remark)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Technology_RoutingInfo_ZZ_Remark");
        });

        modelBuilder.Entity<TechnologyRoutingLv>(entity =>
        {
            entity.ToTable("Technology_RoutingLV");

            entity.Property(e => e.ColorStd1)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Technology_RoutingLV_ColorStd1");
            entity.Property(e => e.ColorStd2)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Technology_RoutingLV_ColorStd2");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())", "DF_Technology_RoutingLV_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.FunctionPiece1)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Technology_RoutingLV_FunctionPiece1");
            entity.Property(e => e.FunctionPiece2)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Technology_RoutingLV_FunctionPiece11");
            entity.Property(e => e.LastUpdateDate)
                .HasDefaultValueSql("(getdate())", "DF_Technology_RoutingLV_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.Remark)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF__Technolog__Remar__137E8B4D");
            entity.Property(e => e.Resource1)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Technology_RoutingLV_Resource1");
            entity.Property(e => e.Resource2)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Technology_RoutingLV_Resource11");
            entity.Property(e => e.Rivet1)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Technology_RoutingLV_Rivet1");
            entity.Property(e => e.Rivet2)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Technology_RoutingLV_Rivet11");

            entity.HasOne(d => d.RoutingInfo).WithMany(p => p.TechnologyRoutingLvs)
                .HasForeignKey(d => d.RoutingInfoId)
                .HasConstraintName("FK_Technology_RoutingLV_RoutingInfoId");
        });

        modelBuilder.Entity<TechnologyRoutingRemark>(entity =>
        {
            entity.ToTable("Technology_RoutingRemark");

            entity.Property(e => e.Accessory1)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Technology_RoutingRemark_Accessory1Code01");
            entity.Property(e => e.Accessory1Code0)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Technology_RoutingRemark_Accessory1Code0");
            entity.Property(e => e.Accessory1Code1)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Technology_RoutingRemark_Accessory1Code02");
            entity.Property(e => e.Accessory1Code2)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Technology_RoutingRemark_Accessory1Code01_1");
            entity.Property(e => e.Accessory1Name0)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Technology_RoutingRemark_Accessory1Name0");
            entity.Property(e => e.Accessory1Name1)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Technology_RoutingRemark_Accessory1Name02");
            entity.Property(e => e.Accessory1Name2)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Technology_RoutingRemark_Accessory1Name01");
            entity.Property(e => e.Accessory2)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Technology_RoutingRemark_Accessory11");
            entity.Property(e => e.Accessory2Code0)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Technology_RoutingRemark_Accessory1Code01_2");
            entity.Property(e => e.Accessory2Code1)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Technology_RoutingRemark_Accessory1Code02_1");
            entity.Property(e => e.Accessory2Code2)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Technology_RoutingRemark_Accessory1Code03");
            entity.Property(e => e.Accessory2Name0)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Technology_RoutingRemark_Accessory1Name01_1");
            entity.Property(e => e.Accessory2Name1)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Technology_RoutingRemark_Accessory1Name02_1");
            entity.Property(e => e.Accessory2Name2)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Technology_RoutingRemark_Accessory1Name03");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())", "DF_Technology_RoutingRemark_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateDate)
                .HasDefaultValueSql("(getdate())", "DF_Technology_RoutingRemark_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.Remark)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Technology_RoutingRemark_Remark");
            entity.Property(e => e.Remark1)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Technology_RoutingRemark_Remark1");
            entity.Property(e => e.Remark2)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Technology_RoutingRemark_Remark11");

            entity.HasOne(d => d.RoutingInfo).WithMany(p => p.TechnologyRoutingRemarks)
                .HasForeignKey(d => d.RoutingInfoId)
                .HasConstraintName("FK__Technolog__Routi__2902ECC1");
        });

        modelBuilder.Entity<TechnologyRoutingSub>(entity =>
        {
            entity.ToTable("Technology_RoutingSub");

            entity.HasIndex(e => new { e.HsubNo, e.MainId }, "IX_Technology_RoutingSub").IsUnique();

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasComment("ID");
            entity.Property(e => e.HcreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Technology_RoutingSub_HCreateDate")
                .HasColumnType("datetime")
                .HasColumnName("HCreateDate");
            entity.Property(e => e.HcreateUserId)
                .HasComment("创建人ID")
                .HasDefaultValue(0L, "DF_Technology_RoutingSub_HCreateUserID")
                .HasColumnName("HCreateUserID");
            entity.Property(e => e.HlastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Technology_RoutingSub_HLastUpdateDate")
                .HasColumnType("datetime")
                .HasColumnName("HLastUpdateDate");
            entity.Property(e => e.HlastUpdateUserId)
                .HasComment("最后修改人ID")
                .HasDefaultValue(0L, "DF_Technology_RoutingSub_HLastUpdateUserID")
                .HasColumnName("HLastUpdateUserID");
            entity.Property(e => e.Hlink)
                .HasDefaultValue("", "DF_Technology_RoutingSub_HLink")
                .HasColumnName("HLink");
            entity.Property(e => e.HprocId)
                .HasComment("工序ID")
                .HasColumnName("HProcID");
            entity.Property(e => e.HprocType)
                .HasDefaultValue(0, "DF_Technology_RoutingSub_HProcType")
                .HasColumnName("HProcType");
            entity.Property(e => e.Hremark)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasComment("备注")
                .HasColumnName("HRemark");
            entity.Property(e => e.HsubNo)
                .HasComment("序号")
                .HasColumnName("HSubNo");
            entity.Property(e => e.MainId).HasComment("工序路线ID");
        });

        modelBuilder.Entity<TechnologyRoutingSubMaterial>(entity =>
        {
            entity.ToTable("Technology_RoutingSubMaterial");

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.HareaId)
                .HasDefaultValue(0L, "DF_Technology_RoutingSubMaterial_HAreaId")
                .HasColumnName("HAreaId");
            entity.Property(e => e.HcreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Technology_RoutingSubMaterial_HCreateDate")
                .HasColumnType("datetime")
                .HasColumnName("HCreateDate");
            entity.Property(e => e.HcreateUserId)
                .HasComment("创建人ID")
                .HasDefaultValue(0L, "DF_Technology_RoutingSubMaterial_HCreateUserID")
                .HasColumnName("HCreateUserID");
            entity.Property(e => e.HisKeyParts)
                .HasDefaultValue(0, "DF_Technology_RoutingSubMaterial_HIsKeyParts")
                .HasColumnName("HIsKeyParts");
            entity.Property(e => e.HlastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Technology_RoutingSubMaterial_HLastUpdateDate")
                .HasColumnType("datetime")
                .HasColumnName("HLastUpdateDate");
            entity.Property(e => e.HlastUpdateUserId)
                .HasComment("最后修改人ID")
                .HasDefaultValue(0L, "DF_Technology_RoutingSubMaterial_HLastUpdateUserID")
                .HasColumnName("HLastUpdateUserID");
            entity.Property(e => e.HmaterialId)
                .HasComment("物料ID")
                .HasColumnName("HMaterialID");
            entity.Property(e => e.HminQty)
                .HasDefaultValue(0m, "DF_Technology_RoutingSubMaterial_HMinQty")
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HMinQty");
            entity.Property(e => e.Hqty)
                .HasComment("用量")
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HQty");
            entity.Property(e => e.Hremark)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Technology_RoutingSubMaterial_HRemark")
                .HasColumnName("HRemark");
            entity.Property(e => e.HroutingSubId)
                .HasComment("工艺路线子表ID")
                .HasColumnName("HRoutingSubID");
            entity.Property(e => e.HsubNo)
                .HasComment("序号")
                .HasColumnName("HSubNo");
        });

        modelBuilder.Entity<TechnologyRoutingSubQc>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Technology_RoutingSubQCMain_1");

            entity.ToTable("Technology_RoutingSubQC");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Hacquisitionid).HasColumnName("HAcquisitionid");
            entity.Property(e => e.Hcondition)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasComment("检测描述")
                .HasDefaultValue("", "DF_Technology_RoutingSubQC_HCondition")
                .HasColumnName("HCondition");
            entity.Property(e => e.Hmax)
                .HasComment("小于等于")
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HMax");
            entity.Property(e => e.Hmin)
                .HasComment("大于等于")
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HMin");
            entity.Property(e => e.Hremark)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Technology_RoutingSubQC_HRemark")
                .HasColumnName("HRemark");
            entity.Property(e => e.HroutingSubId)
                .HasComment("工序子表ID")
                .HasColumnName("HRoutingSubID");
            entity.Property(e => e.HstdValue)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HStdValue");
            entity.Property(e => e.HsubNo)
                .HasComment("序号")
                .HasColumnName("HSubNo");
            entity.Property(e => e.HtestType)
                .HasComment("检测类型")
                .HasColumnName("HTestType");
            entity.Property(e => e.Htype).HasColumnName("HType");
            entity.Property(e => e.PictureKey)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Technology_RoutingSubQC_PictureKey");
            entity.Property(e => e.Unit)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Technology_RoutingSubQC_Unit");
        });

        modelBuilder.Entity<Temp>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("temp");

            entity.Property(e => e.BarCode)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.BarCodeBind)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.BatchNum).HasMaxLength(50);
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.LastUpdateDate).HasColumnType("datetime");
            entity.Property(e => e.LotNumber).HasMaxLength(500);
            entity.Property(e => e.MaterialCodeBind).HasMaxLength(300);
            entity.Property(e => e.MinPackage).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.PackingBarCode).HasMaxLength(300);
            entity.Property(e => e.Qcstatus).HasColumnName("QCStatus");
            entity.Property(e => e.QrbarCodeQty)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("QRBarCodeQty");
            entity.Property(e => e.Quantity).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.QuantityBind).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark).HasMaxLength(150);
            entity.Property(e => e.Stage)
                .HasMaxLength(150)
                .HasColumnName("stage");
            entity.Property(e => e.Template).HasMaxLength(150);
            entity.Property(e => e.TpbarCode)
                .HasMaxLength(300)
                .HasColumnName("TPBarCode");
            entity.Property(e => e.ValidityDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<TempImportCgdd>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Temp_Import_CGDD");

            entity.Property(e => e.Mtrid)
                .HasMaxLength(500)
                .HasColumnName("MTRID");
            entity.Property(e => e.Mtrname)
                .HasMaxLength(500)
                .HasColumnName("MTRname");
            entity.Property(e => e.Orderqty).HasColumnName("ORDERQTY");
        });

        modelBuilder.Entity<TempSynchronizeCgdd>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Temp_Synchronize_CGDD");

            entity.Property(e => e.Auditdate)
                .HasColumnType("datetime")
                .HasColumnName("AUDITDATE");
            entity.Property(e => e.Auditflag)
                .HasMaxLength(500)
                .HasColumnName("AUDITFLAG");
            entity.Property(e => e.Auditor)
                .HasMaxLength(500)
                .HasColumnName("AUDITOR");
            entity.Property(e => e.Buyshid)
                .HasMaxLength(500)
                .HasColumnName("BUYSHID");
            entity.Property(e => e.Chgqty).HasColumnName("CHGQTY");
            entity.Property(e => e.Completeqty).HasColumnName("COMPLETEQTY");
            entity.Property(e => e.Finishdate)
                .HasColumnType("datetime")
                .HasColumnName("FINISHDATE");
            entity.Property(e => e.Finishflag)
                .HasMaxLength(500)
                .HasColumnName("FINISHFLAG");
            entity.Property(e => e.Finishperson)
                .HasMaxLength(500)
                .HasColumnName("FINISHPERSON");
            entity.Property(e => e.Makedate)
                .HasColumnType("datetime")
                .HasColumnName("MAKEDATE");
            entity.Property(e => e.Mtrid)
                .HasMaxLength(500)
                .HasColumnName("MTRID");
            entity.Property(e => e.Orderid)
                .HasMaxLength(500)
                .HasColumnName("ORDERID");
            entity.Property(e => e.Orderqty).HasColumnName("ORDERQTY");
            entity.Property(e => e.Price).HasColumnName("PRICE");
            entity.Property(e => e.Remark)
                .HasMaxLength(500)
                .HasColumnName("REMARK");
            entity.Property(e => e.Sheetmaker)
                .HasMaxLength(500)
                .HasColumnName("SHEETMAKER");
            entity.Property(e => e.Sheetsender)
                .HasMaxLength(500)
                .HasColumnName("SHEETSENDER");
            entity.Property(e => e.Sheetsentdate)
                .HasColumnType("datetime")
                .HasColumnName("SHEETSENTDATE");
            entity.Property(e => e.Sheetsentflag)
                .HasMaxLength(500)
                .HasColumnName("SHEETSENTFLAG");
            entity.Property(e => e.Shipdate)
                .HasColumnType("datetime")
                .HasColumnName("SHIPDATE");
            entity.Property(e => e.Subfinishdate)
                .HasColumnType("datetime")
                .HasColumnName("SUBFINISHDATE");
            entity.Property(e => e.Subfinishflag)
                .HasMaxLength(500)
                .HasColumnName("SUBFINISHFLAG");
            entity.Property(e => e.Subfinishperson)
                .HasMaxLength(500)
                .HasColumnName("SUBFINISHPERSON");
            entity.Property(e => e.Subremark)
                .HasMaxLength(500)
                .HasColumnName("SUBREMARK");
            entity.Property(e => e.Venderid)
                .HasMaxLength(500)
                .HasColumnName("VENDERID");
        });

        modelBuilder.Entity<TempSynchronizeDepartment>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Temp_Synchronize_Department");

            entity.Property(e => e.Departmentid)
                .HasMaxLength(500)
                .HasColumnName("DEPARTMENTID");
            entity.Property(e => e.Departmentname)
                .HasMaxLength(500)
                .HasColumnName("DEPARTMENTNAME");
            entity.Property(e => e.Remark)
                .HasMaxLength(500)
                .HasColumnName("REMARK");
            entity.Property(e => e.Upperdepartment)
                .HasMaxLength(500)
                .HasColumnName("UPPERDEPARTMENT");
        });

        modelBuilder.Entity<TempSynchronizeMaterial>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Temp_Synchronize_Material");

            entity.Property(e => e.Aheaddays).HasColumnName("AHEADDAYS");
            entity.Property(e => e.Brightness)
                .HasMaxLength(500)
                .HasColumnName("BRIGHTNESS");
            entity.Property(e => e.Buyordye)
                .HasMaxLength(500)
                .HasColumnName("BUYORDYE");
            entity.Property(e => e.Chengfenpeibi)
                .HasMaxLength(500)
                .HasColumnName("CHENGFENPEIBI");
            entity.Property(e => e.Colorid)
                .HasMaxLength(500)
                .HasColumnName("COLORID");
            entity.Property(e => e.Colorname)
                .HasMaxLength(500)
                .HasColumnName("COLORNAME");
            entity.Property(e => e.Colorsort)
                .HasMaxLength(500)
                .HasColumnName("COLORSORT");
            entity.Property(e => e.Dnum)
                .HasMaxLength(500)
                .HasColumnName("DNUM");
            entity.Property(e => e.Dyemode)
                .HasMaxLength(500)
                .HasColumnName("DYEMODE");
            entity.Property(e => e.Factoryid)
                .HasMaxLength(500)
                .HasColumnName("FACTORYID");
            entity.Property(e => e.Fente)
                .HasMaxLength(500)
                .HasColumnName("FENTE");
            entity.Property(e => e.Fibrelength)
                .HasMaxLength(500)
                .HasColumnName("FIBRELENGTH");
            entity.Property(e => e.Fshu)
                .HasMaxLength(500)
                .HasColumnName("FSHU");
            entity.Property(e => e.Inputdate)
                .HasColumnType("datetime")
                .HasColumnName("INPUTDATE");
            entity.Property(e => e.Minstock).HasColumnName("MINSTOCK");
            entity.Property(e => e.Mixcolornum).HasColumnName("MIXCOLORNUM");
            entity.Property(e => e.Mtrattribute)
                .HasMaxLength(500)
                .HasColumnName("MTRATTRIBUTE");
            entity.Property(e => e.Mtrclassid)
                .HasMaxLength(500)
                .HasColumnName("MTRCLASSID");
            entity.Property(e => e.Mtrid)
                .HasMaxLength(500)
                .HasColumnName("MTRID");
            entity.Property(e => e.Mtrname)
                .HasMaxLength(500)
                .HasColumnName("MTRNAME");
            entity.Property(e => e.Mtrsort)
                .HasMaxLength(500)
                .HasColumnName("MTRSORT");
            entity.Property(e => e.Mtrtypename)
                .HasMaxLength(500)
                .HasColumnName("MTRTYPENAME");
            entity.Property(e => e.Oldmtrid)
                .HasMaxLength(500)
                .HasColumnName("OLDMTRID");
            entity.Property(e => e.Oldmtrname)
                .HasMaxLength(500)
                .HasColumnName("OLDMTRNAME");
            entity.Property(e => e.Qiangdu)
                .HasMaxLength(500)
                .HasColumnName("QIANGDU");
            entity.Property(e => e.Remark)
                .HasMaxLength(500)
                .HasColumnName("REMARK");
            entity.Property(e => e.Spinart)
                .HasMaxLength(500)
                .HasColumnName("SPINART");
            entity.Property(e => e.Spinmtrname)
                .HasMaxLength(500)
                .HasColumnName("SPINMTRNAME");
            entity.Property(e => e.Twistdegree)
                .HasMaxLength(500)
                .HasColumnName("TWISTDEGREE");
            entity.Property(e => e.Useclass)
                .HasMaxLength(500)
                .HasColumnName("USECLASS");
            entity.Property(e => e.Vendercolorid)
                .HasMaxLength(500)
                .HasColumnName("VENDERCOLORID");
            entity.Property(e => e.Whiteorhued)
                .HasMaxLength(500)
                .HasColumnName("WHITEORHUED");
        });

        modelBuilder.Entity<TempSynchronizeMtrvender>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Temp_Synchronize_MTRVENDER");

            entity.Property(e => e.Address)
                .HasMaxLength(500)
                .HasColumnName("ADDRESS");
            entity.Property(e => e.Andtraceperon)
                .HasMaxLength(500)
                .HasColumnName("ANDTRACEPERON");
            entity.Property(e => e.Artificalperson)
                .HasMaxLength(500)
                .HasColumnName("ARTIFICALPERSON");
            entity.Property(e => e.Begindate)
                .HasColumnType("datetime")
                .HasColumnName("BEGINDATE");
            entity.Property(e => e.Buytraceperon)
                .HasMaxLength(500)
                .HasColumnName("BUYTRACEPERON");
            entity.Property(e => e.Dyetraceperon)
                .HasMaxLength(500)
                .HasColumnName("DYETRACEPERON");
            entity.Property(e => e.Email)
                .HasMaxLength(500)
                .HasColumnName("EMAIL");
            entity.Property(e => e.Evaluation)
                .HasMaxLength(500)
                .HasColumnName("EVALUATION");
            entity.Property(e => e.Fax)
                .HasMaxLength(500)
                .HasColumnName("FAX");
            entity.Property(e => e.Linkman)
                .HasMaxLength(500)
                .HasColumnName("LINKMAN");
            entity.Property(e => e.Postalcode)
                .HasMaxLength(500)
                .HasColumnName("POSTALCODE");
            entity.Property(e => e.Remark)
                .HasMaxLength(500)
                .HasColumnName("REMARK");
            entity.Property(e => e.Taxpayer)
                .HasMaxLength(500)
                .HasColumnName("TAXPAYER");
            entity.Property(e => e.Telephone)
                .HasMaxLength(500)
                .HasColumnName("TELEPHONE");
            entity.Property(e => e.Venderid)
                .HasMaxLength(500)
                .HasColumnName("VENDERID");
            entity.Property(e => e.Vendername)
                .HasMaxLength(500)
                .HasColumnName("VENDERNAME");
            entity.Property(e => e.Website)
                .HasMaxLength(500)
                .HasColumnName("WEBSITE");
        });

        modelBuilder.Entity<TempSynchronizePrdOrdermtrneed>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Temp_Synchronize_PRD_ORDERMTRNEED");

            entity.Property(e => e.Auditdate)
                .HasColumnType("datetime")
                .HasColumnName("AUDITDATE");
            entity.Property(e => e.Auditflag)
                .HasMaxLength(500)
                .HasColumnName("AUDITFLAG");
            entity.Property(e => e.Auditor)
                .HasMaxLength(500)
                .HasColumnName("AUDITOR");
            entity.Property(e => e.Begindate)
                .HasColumnType("datetime")
                .HasColumnName("BEGINDATE");
            entity.Property(e => e.Computedate)
                .HasColumnType("datetime")
                .HasColumnName("COMPUTEDATE");
            entity.Property(e => e.Enddate)
                .HasColumnType("datetime")
                .HasColumnName("ENDDATE");
            entity.Property(e => e.Inputperson)
                .HasMaxLength(500)
                .HasColumnName("INPUTPERSON");
            entity.Property(e => e.Materialid)
                .HasMaxLength(500)
                .HasColumnName("MATERIALID");
            entity.Property(e => e.Mtrflag)
                .HasMaxLength(500)
                .HasColumnName("MTRFLAG");
            entity.Property(e => e.Mtrneedremark)
                .HasMaxLength(500)
                .HasColumnName("MTRNEEDREMARK");
            entity.Property(e => e.Needmtrquantity).HasColumnName("NEEDMTRQUANTITY");
            entity.Property(e => e.Orderid)
                .HasMaxLength(500)
                .HasColumnName("ORDERID");
            entity.Property(e => e.Processdate)
                .HasColumnType("datetime")
                .HasColumnName("PROCESSDATE");
            entity.Property(e => e.Processflag)
                .HasMaxLength(500)
                .HasColumnName("PROCESSFLAG");
            entity.Property(e => e.Processperson)
                .HasMaxLength(500)
                .HasColumnName("PROCESSPERSON");
            entity.Property(e => e.Productid)
                .HasMaxLength(500)
                .HasColumnName("PRODUCTID");
            entity.Property(e => e.Productquantity).HasColumnName("PRODUCTQUANTITY");
            entity.Property(e => e.Serialnum).HasColumnName("SERIALNUM");
            entity.Property(e => e.Timenum).HasColumnName("TIMENUM");
        });

        modelBuilder.Entity<TempSynchronizePrdOrderproduceinfo>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Temp_Synchronize_PRD_ORDERPRODUCEINFO");

            entity.Property(e => e.Deliverydate)
                .HasColumnType("datetime")
                .HasColumnName("DELIVERYDATE");
            entity.Property(e => e.Earlyweavedate)
                .HasColumnType("datetime")
                .HasColumnName("EARLYWEAVEDATE");
            entity.Property(e => e.Lateweavedate)
                .HasColumnType("datetime")
                .HasColumnName("LATEWEAVEDATE");
            entity.Property(e => e.Mtrcomputedate)
                .HasColumnType("datetime")
                .HasColumnName("MTRCOMPUTEDATE");
            entity.Property(e => e.Mtrcomputeflag)
                .HasMaxLength(500)
                .HasColumnName("MTRCOMPUTEFLAG");
            entity.Property(e => e.Needplanquantity).HasColumnName("NEEDPLANQUANTITY");
            entity.Property(e => e.Noticedquantity).HasColumnName("NOTICEDQUANTITY");
            entity.Property(e => e.Noticedrollnum).HasColumnName("NOTICEDROLLNUM");
            entity.Property(e => e.Orderid)
                .HasMaxLength(500)
                .HasColumnName("ORDERID");
            entity.Property(e => e.Planedquantity).HasColumnName("PLANEDQUANTITY");
            entity.Property(e => e.Planedrollnum).HasColumnName("PLANEDROLLNUM");
            entity.Property(e => e.Producetype)
                .HasMaxLength(500)
                .HasColumnName("PRODUCETYPE");
            entity.Property(e => e.Productid)
                .HasMaxLength(500)
                .HasColumnName("PRODUCTID");
            entity.Property(e => e.Scdclass)
                .HasMaxLength(500)
                .HasColumnName("SCDCLASS");
            entity.Property(e => e.Scdremark)
                .HasMaxLength(500)
                .HasColumnName("SCDREMARK");
            entity.Property(e => e.Scdweaveplace)
                .HasMaxLength(500)
                .HasColumnName("SCDWEAVEPLACE");
        });

        modelBuilder.Entity<TempSynchronizePrdOutprdleadmtr>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Temp_Synchronize_PRD_OUTPRDLEADMTR");

            entity.Property(e => e.Factleadquantity).HasColumnName("FACTLEADQUANTITY");
            entity.Property(e => e.Leadremark)
                .HasMaxLength(500)
                .HasColumnName("LEADREMARK");
            entity.Property(e => e.Materialid)
                .HasMaxLength(500)
                .HasColumnName("MATERIALID");
            entity.Property(e => e.Outprdshid)
                .HasMaxLength(500)
                .HasColumnName("OUTPRDSHID");
            entity.Property(e => e.Requiremtrquantity).HasColumnName("REQUIREMTRQUANTITY");
        });

        modelBuilder.Entity<TempSynchronizePrdOutprdsh>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Temp_Synchronize_PRD_OUTPRDSH");

            entity.Property(e => e.Assigneddate)
                .HasColumnType("datetime")
                .HasColumnName("ASSIGNEDDATE");
            entity.Property(e => e.Deliverydate)
                .HasColumnType("datetime")
                .HasColumnName("DELIVERYDATE");
            entity.Property(e => e.Finishdate)
                .HasColumnType("datetime")
                .HasColumnName("FINISHDATE");
            entity.Property(e => e.Finishflag)
                .HasMaxLength(500)
                .HasColumnName("FINISHFLAG");
            entity.Property(e => e.Finishperson)
                .HasMaxLength(500)
                .HasColumnName("FINISHPERSON");
            entity.Property(e => e.Finishquantity).HasColumnName("FINISHQUANTITY");
            entity.Property(e => e.Finishrollnum).HasColumnName("FINISHROLLNUM");
            entity.Property(e => e.Orderid)
                .HasMaxLength(500)
                .HasColumnName("ORDERID");
            entity.Property(e => e.Outpfactoryid)
                .HasMaxLength(500)
                .HasColumnName("OUTPFACTORYID");
            entity.Property(e => e.Outprdplanid)
                .HasMaxLength(500)
                .HasColumnName("OUTPRDPLANID");
            entity.Property(e => e.Outprdshid)
                .HasMaxLength(500)
                .HasColumnName("OUTPRDSHID");
            entity.Property(e => e.Outproductid)
                .HasMaxLength(500)
                .HasColumnName("OUTPRODUCTID");
            entity.Property(e => e.Planquantity).HasColumnName("PLANQUANTITY");
            entity.Property(e => e.Planrollnum).HasColumnName("PLANROLLNUM");
            entity.Property(e => e.Prdmoney).HasColumnName("PRDMONEY");
            entity.Property(e => e.Prdprice).HasColumnName("PRDPRICE");
            entity.Property(e => e.Productid)
                .HasMaxLength(500)
                .HasColumnName("PRODUCTID");
            entity.Property(e => e.Remark)
                .HasMaxLength(500)
                .HasColumnName("REMARK");
            entity.Property(e => e.Sheetsentdate)
                .HasColumnType("datetime")
                .HasColumnName("SHEETSENTDATE");
            entity.Property(e => e.Sheetsentflag)
                .HasMaxLength(500)
                .HasColumnName("SHEETSENTFLAG");
        });

        modelBuilder.Entity<TempSynchronizePrdTaskleadmtr>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Temp_Synchronize_PRD_TASKLEADMTR");

            entity.Property(e => e.Factleadquantity).HasColumnName("FACTLEADQUANTITY");
            entity.Property(e => e.Materialid)
                .HasMaxLength(500)
                .HasColumnName("MATERIALID");
            entity.Property(e => e.Requiremtrquantity).HasColumnName("REQUIREMTRQUANTITY");
            entity.Property(e => e.Weavingtaskid)
                .HasMaxLength(500)
                .HasColumnName("WEAVINGTASKID");
        });

        modelBuilder.Entity<TempSynchronizePrdWarpleadmtr>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Temp_Synchronize_PRD_WARPLEADMTR");

            entity.Property(e => e.Factleadquantity).HasColumnName("FACTLEADQUANTITY");
            entity.Property(e => e.Materialid)
                .HasMaxLength(500)
                .HasColumnName("MATERIALID");
            entity.Property(e => e.Requiremtrquantity).HasColumnName("REQUIREMTRQUANTITY");
            entity.Property(e => e.Warpplanid)
                .HasMaxLength(500)
                .HasColumnName("WARPPLANID");
        });

        modelBuilder.Entity<TempSynchronizePrdWarpplan>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Temp_Synchronize_PRD_WARPPLAN");

            entity.Property(e => e.Existquantity).HasColumnName("EXISTQUANTITY");
            entity.Property(e => e.Finishquantity).HasColumnName("FINISHQUANTITY");
            entity.Property(e => e.Makedate)
                .HasColumnType("datetime")
                .HasColumnName("MAKEDATE");
            entity.Property(e => e.Outwarpfactory)
                .HasMaxLength(500)
                .HasColumnName("OUTWARPFACTORY");
            entity.Property(e => e.Outweavefactory)
                .HasMaxLength(500)
                .HasColumnName("OUTWEAVEFACTORY");
            entity.Property(e => e.Planedquantity).HasColumnName("PLANEDQUANTITY");
            entity.Property(e => e.Planengrossquantity).HasColumnName("PLANENGROSSQUANTITY");
            entity.Property(e => e.Planwarpdate)
                .HasColumnType("datetime")
                .HasColumnName("PLANWARPDATE");
            entity.Property(e => e.Totalwarpnumber).HasColumnName("TOTALWARPNUMBER");
            entity.Property(e => e.Warpaxisflag)
                .HasMaxLength(500)
                .HasColumnName("WARPAXISFLAG");
            entity.Property(e => e.Warpaxistypeid)
                .HasMaxLength(500)
                .HasColumnName("WARPAXISTYPEID");
            entity.Property(e => e.Warpdeviceid)
                .HasMaxLength(500)
                .HasColumnName("WARPDEVICEID");
            entity.Property(e => e.Warpenddate)
                .HasColumnType("datetime")
                .HasColumnName("WARPENDDATE");
            entity.Property(e => e.Warpendflag)
                .HasMaxLength(500)
                .HasColumnName("WARPENDFLAG");
            entity.Property(e => e.Warpendperson)
                .HasMaxLength(500)
                .HasColumnName("WARPENDPERSON");
            entity.Property(e => e.Warpplanid)
                .HasMaxLength(500)
                .HasColumnName("WARPPLANID");
            entity.Property(e => e.Warpremark)
                .HasMaxLength(500)
                .HasColumnName("WARPREMARK");
            entity.Property(e => e.Warpsheetsentdate)
                .HasColumnType("datetime")
                .HasColumnName("WARPSHEETSENTDATE");
            entity.Property(e => e.Warpsheetsentflag)
                .HasMaxLength(500)
                .HasColumnName("WARPSHEETSENTFLAG");
            entity.Property(e => e.Warpsheetsentperson)
                .HasMaxLength(500)
                .HasColumnName("WARPSHEETSENTPERSON");
            entity.Property(e => e.Warpway)
                .HasMaxLength(500)
                .HasColumnName("WARPWAY");
            entity.Property(e => e.Weavedate)
                .HasColumnType("datetime")
                .HasColumnName("WEAVEDATE");
            entity.Property(e => e.Weavedeviceid)
                .HasMaxLength(500)
                .HasColumnName("WEAVEDEVICEID");
            entity.Property(e => e.Weaveenddate)
                .HasColumnType("datetime")
                .HasColumnName("WEAVEENDDATE");
            entity.Property(e => e.Weaveendflag)
                .HasMaxLength(500)
                .HasColumnName("WEAVEENDFLAG");
            entity.Property(e => e.Weaveendperson)
                .HasMaxLength(500)
                .HasColumnName("WEAVEENDPERSON");
            entity.Property(e => e.Weavesheetsentdate)
                .HasColumnType("datetime")
                .HasColumnName("WEAVESHEETSENTDATE");
            entity.Property(e => e.Weavesheetsentflag)
                .HasMaxLength(500)
                .HasColumnName("WEAVESHEETSENTFLAG");
            entity.Property(e => e.Weavesheetsentperson)
                .HasMaxLength(500)
                .HasColumnName("WEAVESHEETSENTPERSON");
            entity.Property(e => e.Weaveway)
                .HasMaxLength(500)
                .HasColumnName("WEAVEWAY");
        });

        modelBuilder.Entity<TempSynchronizePrdWeavingplan>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Temp_Synchronize_PRD_WEAVINGPLAN");

            entity.Property(e => e.Assignedwarplength1).HasColumnName("ASSIGNEDWARPLENGTH1");
            entity.Property(e => e.Assignedwarplength2).HasColumnName("ASSIGNEDWARPLENGTH2");
            entity.Property(e => e.Beginproducedate)
                .HasColumnType("datetime")
                .HasColumnName("BEGINPRODUCEDATE");
            entity.Property(e => e.Endproducedate)
                .HasColumnType("datetime")
                .HasColumnName("ENDPRODUCEDATE");
            entity.Property(e => e.Fulfilquantity).HasColumnName("FULFILQUANTITY");
            entity.Property(e => e.Fulfilrollnumber).HasColumnName("FULFILROLLNUMBER");
            entity.Property(e => e.Mtrcomputeflag)
                .HasMaxLength(500)
                .HasColumnName("MTRCOMPUTEFLAG");
            entity.Property(e => e.Orderid)
                .HasMaxLength(500)
                .HasColumnName("ORDERID");
            entity.Property(e => e.Plandate)
                .HasColumnType("datetime")
                .HasColumnName("PLANDATE");
            entity.Property(e => e.Planid)
                .HasMaxLength(500)
                .HasColumnName("PLANID");
            entity.Property(e => e.Planremark)
                .HasMaxLength(500)
                .HasColumnName("PLANREMARK");
            entity.Property(e => e.Planweaveplace)
                .HasMaxLength(500)
                .HasColumnName("PLANWEAVEPLACE");
            entity.Property(e => e.Productid)
                .HasMaxLength(500)
                .HasColumnName("PRODUCTID");
            entity.Property(e => e.Quantity).HasColumnName("QUANTITY");
            entity.Property(e => e.Rollnumber).HasColumnName("ROLLNUMBER");
        });

        modelBuilder.Entity<TempSynchronizePrdWeavingtask>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Temp_Synchronize_PRD_WEAVINGTASK");

            entity.Property(e => e.Finishquantity).HasColumnName("FINISHQUANTITY");
            entity.Property(e => e.Finishrollnum).HasColumnName("FINISHROLLNUM");
            entity.Property(e => e.Orderid)
                .HasMaxLength(500)
                .HasColumnName("ORDERID");
            entity.Property(e => e.Outweaveprice).HasColumnName("OUTWEAVEPRICE");
            entity.Property(e => e.Planedenddate)
                .HasColumnType("datetime")
                .HasColumnName("PLANEDENDDATE");
            entity.Property(e => e.Productid)
                .HasMaxLength(500)
                .HasColumnName("PRODUCTID");
            entity.Property(e => e.Productquantity).HasColumnName("PRODUCTQUANTITY");
            entity.Property(e => e.Productrollnum).HasColumnName("PRODUCTROLLNUM");
            entity.Property(e => e.Sheetsentdate)
                .HasColumnType("datetime")
                .HasColumnName("SHEETSENTDATE");
            entity.Property(e => e.Sheetsentflag)
                .HasMaxLength(500)
                .HasColumnName("SHEETSENTFLAG");
            entity.Property(e => e.Taskenddate)
                .HasColumnType("datetime")
                .HasColumnName("TASKENDDATE");
            entity.Property(e => e.Taskendflag)
                .HasMaxLength(500)
                .HasColumnName("TASKENDFLAG");
            entity.Property(e => e.Taskendperson)
                .HasMaxLength(500)
                .HasColumnName("TASKENDPERSON");
            entity.Property(e => e.Taskmakedate)
                .HasColumnType("datetime")
                .HasColumnName("TASKMAKEDATE");
            entity.Property(e => e.Taskremark)
                .HasMaxLength(500)
                .HasColumnName("TASKREMARK");
            entity.Property(e => e.Warpaxislength).HasColumnName("WARPAXISLENGTH");
            entity.Property(e => e.Warpplanid)
                .HasMaxLength(500)
                .HasColumnName("WARPPLANID");
            entity.Property(e => e.Weavingplanid)
                .HasMaxLength(500)
                .HasColumnName("WEAVINGPLANID");
            entity.Property(e => e.Weavingtaskid)
                .HasMaxLength(500)
                .HasColumnName("WEAVINGTASKID");
        });

        modelBuilder.Entity<TempSynchronizeSupplier>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Temp_Synchronize_Supplier");

            entity.Property(e => e.Address)
                .HasMaxLength(500)
                .HasColumnName("ADDRESS");
            entity.Property(e => e.Andtraceperon)
                .HasMaxLength(500)
                .HasColumnName("ANDTRACEPERON");
            entity.Property(e => e.Artificalperson)
                .HasMaxLength(500)
                .HasColumnName("ARTIFICALPERSON");
            entity.Property(e => e.Begindate)
                .HasColumnType("datetime")
                .HasColumnName("BEGINDATE");
            entity.Property(e => e.Buytraceperon)
                .HasMaxLength(500)
                .HasColumnName("BUYTRACEPERON");
            entity.Property(e => e.Dyetraceperon)
                .HasMaxLength(500)
                .HasColumnName("DYETRACEPERON");
            entity.Property(e => e.Email)
                .HasMaxLength(500)
                .HasColumnName("EMAIL");
            entity.Property(e => e.Evaluation)
                .HasMaxLength(500)
                .HasColumnName("EVALUATION");
            entity.Property(e => e.Fax)
                .HasMaxLength(500)
                .HasColumnName("FAX");
            entity.Property(e => e.Linkman)
                .HasMaxLength(500)
                .HasColumnName("LINKMAN");
            entity.Property(e => e.Postalcode)
                .HasMaxLength(500)
                .HasColumnName("POSTALCODE");
            entity.Property(e => e.Remark)
                .HasMaxLength(500)
                .HasColumnName("REMARK");
            entity.Property(e => e.Sourse)
                .HasMaxLength(500)
                .HasColumnName("SOURSE");
            entity.Property(e => e.Taxpayer)
                .HasMaxLength(500)
                .HasColumnName("TAXPAYER");
            entity.Property(e => e.Telephone)
                .HasMaxLength(500)
                .HasColumnName("TELEPHONE");
            entity.Property(e => e.Venderid)
                .HasMaxLength(500)
                .HasColumnName("VENDERID");
            entity.Property(e => e.Vendername)
                .HasMaxLength(500)
                .HasColumnName("VENDERNAME");
            entity.Property(e => e.Website)
                .HasMaxLength(500)
                .HasColumnName("WEBSITE");
        });

        modelBuilder.Entity<TempTpnew>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tempTPNew");

            entity.Property(e => e.BarCode)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.IfnullTp)
                .HasMaxLength(8)
                .IsUnicode(false)
                .HasColumnName("IFNullTP");
        });

        modelBuilder.Entity<VBarcodeInventory>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_BarcodeInventory");

            entity.Property(e => e.HareaId).HasColumnName("HAreaID");
            entity.Property(e => e.Hbarcode)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("HBarcode");
            entity.Property(e => e.HbatchNum)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HBatchNum");
            entity.Property(e => e.HmaterialId).HasColumnName("HMaterialID");
            entity.Property(e => e.Hqty)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HQty");
            entity.Property(e => e.HwhpositionId).HasColumnName("HWHPositionID");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialModel)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.MaterialName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Wacode)
                .HasMaxLength(50)
                .HasColumnName("WACode");
            entity.Property(e => e.Waname)
                .HasMaxLength(150)
                .HasColumnName("WAName");
            entity.Property(e => e.Whcode)
                .HasMaxLength(50)
                .HasColumnName("WHCode");
            entity.Property(e => e.Whname)
                .HasMaxLength(150)
                .HasColumnName("WHName");
        });

        modelBuilder.Entity<VBasicChallengeMain>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_Basic_ChallengeMain");

            entity.Property(e => e.Aqualified).HasColumnName("AQualified");
            entity.Property(e => e.BarCode).HasMaxLength(150);
            entity.Property(e => e.Hmodel)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("HModel");
            entity.Property(e => e.Hname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HName");
            entity.Property(e => e.Hnumber)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HNumber");
            entity.Property(e => e.HworkCenterId).HasColumnName("HWorkCenterID");
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.MaterialId).HasColumnName("MaterialID");
            entity.Property(e => e.ProcCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ProcId).HasColumnName("ProcID");
            entity.Property(e => e.ProcName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Qualified)
                .HasMaxLength(6)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VBasicChallengeSub>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_Basic_ChallengeSub");

            entity.Property(e => e.HlastUpdateDate)
                .HasColumnType("datetime")
                .HasColumnName("HLastUpdateDate");
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.MaxValue).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.MinValue).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.ParamValue).HasMaxLength(150);
            entity.Property(e => e.Parameter).HasMaxLength(150);
            entity.Property(e => e.Process)
                .HasMaxLength(102)
                .IsUnicode(false);
            entity.Property(e => e.Qcode)
                .HasMaxLength(50)
                .HasColumnName("QCode");
            entity.Property(e => e.Qhqcname)
                .HasMaxLength(150)
                .HasColumnName("QHQCName");
            entity.Property(e => e.Remark).HasMaxLength(150);
            entity.Property(e => e.ResourceCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ResourceName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.StdValue).HasColumnType("decimal(18, 6)");
        });

        modelBuilder.Entity<VBasicClass>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_Basic_Class");

            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<VBasicParametersub>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_Basic_Parametersub");

            entity.Property(e => e.HlastUpdateDate)
                .HasColumnType("datetime")
                .HasColumnName("HLastUpdateDate");
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.MainId).HasColumnName("MainID");
            entity.Property(e => e.MaterialId).HasColumnName("MaterialID");
            entity.Property(e => e.MaxValue).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.MinValue).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Name).HasMaxLength(150);
            entity.Property(e => e.ParamValue).HasMaxLength(150);
            entity.Property(e => e.Parameter).HasMaxLength(202);
            entity.Property(e => e.ProcId).HasColumnName("ProcID");
            entity.Property(e => e.Process)
                .HasMaxLength(102)
                .IsUnicode(false);
            entity.Property(e => e.Remark).HasMaxLength(150);
            entity.Property(e => e.StdValue).HasColumnType("decimal(18, 6)");
        });

        modelBuilder.Entity<VBasicProductionTemplateSub>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_Basic_ProductionTemplateSub");

            entity.Property(e => e.Aremark)
                .HasMaxLength(150)
                .HasColumnName("ARemark");
            entity.Property(e => e.HlastUpdateDate)
                .HasColumnType("datetime")
                .HasColumnName("HLastUpdateDate");
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.MainId).HasColumnName("MainID");
            entity.Property(e => e.MaxValue).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.MinValue).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Name).HasMaxLength(150);
            entity.Property(e => e.ParamValue).HasMaxLength(150);
            entity.Property(e => e.Parameter).HasMaxLength(202);
            entity.Property(e => e.ProcId).HasColumnName("ProcID");
            entity.Property(e => e.Process)
                .HasMaxLength(102)
                .IsUnicode(false);
            entity.Property(e => e.Remark).HasMaxLength(150);
            entity.Property(e => e.Result)
                .HasMaxLength(4)
                .IsUnicode(false);
            entity.Property(e => e.StdValue).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.WorkCenterId).HasColumnName("WorkCenterID");
        });

        modelBuilder.Entity<VBasicTeamMain>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_Basic_TeamMain");

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Name).HasMaxLength(20);
            entity.Property(e => e.TeamLeaderCode).HasMaxLength(50);
            entity.Property(e => e.TeamLeaderId).HasColumnName("TeamLeaderID");
            entity.Property(e => e.TeamLeaderName).HasMaxLength(50);
        });

        modelBuilder.Entity<VBasicTeamSub>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_Basic_TeamSub");

            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.UserId).HasColumnName("UserID");
        });

        modelBuilder.Entity<VHmwcssaleOut>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_HMWCSSaleOut");

            entity.Property(e => e.ArrivalBoxsQuantity).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.ArrivalQuantity).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Barcode)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.BatchNum)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.BoxsQuantity).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.CustomerCode).HasMaxLength(150);
            entity.Property(e => e.LastUpdateDate).HasColumnType("datetime");
            entity.Property(e => e.MinPackage).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Quantity).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark).HasMaxLength(150);
            entity.Property(e => e.Template).HasMaxLength(150);
        });

        modelBuilder.Entity<VMaterialInventory>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_MaterialInventory");

            entity.Property(e => e.HareaId).HasColumnName("HAreaID");
            entity.Property(e => e.HbatchNum)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HBatchNum");
            entity.Property(e => e.HmaterialId).HasColumnName("HMaterialID");
            entity.Property(e => e.Hqty)
                .HasColumnType("decimal(38, 6)")
                .HasColumnName("HQty");
            entity.Property(e => e.HwhpositionId).HasColumnName("HWHPositionID");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.MaterialModel)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.MaterialName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Wacode)
                .HasMaxLength(50)
                .HasColumnName("WACode");
            entity.Property(e => e.Waname)
                .HasMaxLength(150)
                .HasColumnName("WAName");
            entity.Property(e => e.Whcode)
                .HasMaxLength(50)
                .HasColumnName("WHCode");
            entity.Property(e => e.Whname)
                .HasMaxLength(150)
                .HasColumnName("WHName");
        });

        modelBuilder.Entity<VMaterialProject>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_MaterialProject");

            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.Project)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VProductionBarcodeInfo>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_Production_BarcodeInfo");

            entity.Property(e => e.Hbarcode)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("HBarcode");
            entity.Property(e => e.HbillId).HasColumnName("HBillID");
            entity.Property(e => e.HbillType).HasColumnName("HBillType");
            entity.Property(e => e.HcustomerBarcode)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("HCustomerBarcode");
            entity.Property(e => e.HdateTime)
                .HasColumnType("datetime")
                .HasColumnName("HDateTime");
            entity.Property(e => e.Hmodel)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("HModel");
            entity.Property(e => e.Hname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HName");
            entity.Property(e => e.Hnumber)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HNumber");
            entity.Property(e => e.HprocId).HasColumnName("HProcID");
            entity.Property(e => e.HproductBatch)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HProductBatch");
            entity.Property(e => e.Hqty)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HQty");
            entity.Property(e => e.Hstatus).HasColumnName("HStatus");
            entity.Property(e => e.HtagNumber)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("HTagNumber");
            entity.Property(e => e.ProcCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ProcName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VProductionBarcodeInfo2>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_Production_BarcodeInfo2");

            entity.Property(e => e.产线描述)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.产线编码)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.参数值)
                .HasMaxLength(57)
                .IsUnicode(false);
            entity.Property(e => e.工序)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.工序编码)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.成品条码)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.操作时间).HasColumnType("datetime");
            entity.Property(e => e.条码)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.检验项目).HasMaxLength(150);
            entity.Property(e => e.生产订单号)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.设备名称).HasMaxLength(50);
            entity.Property(e => e.设备编码).HasMaxLength(50);
        });

        modelBuilder.Entity<VProductionBarcodePack>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_Production_BarcodePack");

            entity.Property(e => e.Hbarcode)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("HBarcode");
            entity.Property(e => e.HbillId).HasColumnName("HBillID");
            entity.Property(e => e.HbillType).HasColumnName("HBillType");
            entity.Property(e => e.HcustomerBarcode)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("HCustomerBarcode");
            entity.Property(e => e.HdateTime)
                .HasColumnType("datetime")
                .HasColumnName("HDateTime");
            entity.Property(e => e.HmaterialId).HasColumnName("HMaterialID");
            entity.Property(e => e.Hmodel)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("HModel");
            entity.Property(e => e.Hname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HName");
            entity.Property(e => e.Hnumber)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HNumber");
            entity.Property(e => e.HprocId).HasColumnName("HProcID");
            entity.Property(e => e.HproductBatch)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HProductBatch");
            entity.Property(e => e.Hqty)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HQty");
            entity.Property(e => e.Hstatus).HasColumnName("HStatus");
            entity.Property(e => e.HtagNumber)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("HTagNumber");
            entity.Property(e => e.ProcCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ProcName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VProductionGood>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_ProductionGood");

            entity.Property(e => e.不良数).HasColumnType("decimal(38, 6)");
            entity.Property(e => e.产品描述)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.产品编码)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.产线描述)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.产线编码)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.合格数).HasColumnType("decimal(38, 6)");
            entity.Property(e => e.合格率).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.工序描述)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.工序编码)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VProductionOfflineRate>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_ProductionOfflineRate");

            entity.Property(e => e.上线数).HasColumnType("decimal(38, 6)");
            entity.Property(e => e.下线数).HasColumnType("decimal(38, 6)");
            entity.Property(e => e.下线率).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.产品描述)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.产品编码)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.产线描述)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.产线编码)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.日期)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VProductionTaskBill>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_Production_TaskBill");

            entity.Property(e => e.HcreateDate)
                .HasColumnType("datetime")
                .HasColumnName("HCreateDate");
            entity.Property(e => e.HcreateUserId).HasColumnName("HCreateUserID");
            entity.Property(e => e.Hdate)
                .HasColumnType("datetime")
                .HasColumnName("HDate");
            entity.Property(e => e.HlastUpdateDate)
                .HasColumnType("datetime")
                .HasColumnName("HLastUpdateDate");
            entity.Property(e => e.HlastUpdateUserId).HasColumnName("HLastUpdateUserID");
            entity.Property(e => e.HmaterialId).HasColumnName("HMaterialID");
            entity.Property(e => e.HmaterialModel)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("HMaterialModel");
            entity.Property(e => e.HmaterialName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HMaterialName");
            entity.Property(e => e.HmaterialNumber)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HMaterialNumber");
            entity.Property(e => e.Hminpackage)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("HMinpackage");
            entity.Property(e => e.Hname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HName");
            entity.Property(e => e.Hnumber)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HNumber");
            entity.Property(e => e.HproductBatch)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HProductBatch");
            entity.Property(e => e.Hqty)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HQty");
            entity.Property(e => e.Hremark)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("HRemark");
            entity.Property(e => e.HreportQty)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HReportQty");
            entity.Property(e => e.Hstatus).HasColumnName("HStatus");
            entity.Property(e => e.HstatusText)
                .HasMaxLength(6)
                .IsUnicode(false)
                .HasColumnName("HStatusText");
            entity.Property(e => e.HsubReportQty)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HSubReportQty");
            entity.Property(e => e.HtaskBillNo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HTaskBillNo");
            entity.Property(e => e.HworkCenterId).HasColumnName("HWorkCenterID");
            entity.Property(e => e.SurplusQty).HasColumnType("decimal(19, 6)");
        });

        modelBuilder.Entity<VProductionTaskBillSub>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_Production_TaskBillSub");

            entity.Property(e => e.HbadQty)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HBadQty");
            entity.Property(e => e.HgoodQty)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HGoodQty");
            entity.Property(e => e.Hname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HName");
            entity.Property(e => e.Hnumber)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HNumber");
            entity.Property(e => e.HprocId).HasColumnName("HProcID");
            entity.Property(e => e.HsubNo).HasColumnName("HSubNo");
            entity.Property(e => e.HtaskBillId).HasColumnName("HTaskBillID");
        });

        modelBuilder.Entity<VProductionTeamRecordSubEmployee>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_Production_TeamRecordSub_Employee");

            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.UserId).HasColumnName("UserID");
        });

        modelBuilder.Entity<VTaskCancel>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_task_cancel");

            entity.Property(e => e.OperatorId).HasMaxLength(50);
            entity.Property(e => e.TaskId).HasMaxLength(50);
            entity.Property(e => e.TaskTime).HasColumnType("datetime");
            entity.Property(e => e.Tpbarcode)
                .HasMaxLength(50)
                .HasColumnName("TPbarcode");
            entity.Property(e => e.WhCode).HasMaxLength(50);
        });

        modelBuilder.Entity<VTaskInbound>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_task_inbound");

            entity.Property(e => e.BeginPoint).HasMaxLength(50);
            entity.Property(e => e.TaskId).HasMaxLength(50);
            entity.Property(e => e.Tpbarcode)
                .HasMaxLength(50)
                .HasColumnName("TPbarcode");
            entity.Property(e => e.WhCode).HasMaxLength(50);
        });

        modelBuilder.Entity<VTaskOutbound>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_task_outbound");

            entity.Property(e => e.EndPoint).HasMaxLength(50);
            entity.Property(e => e.TaskId).HasMaxLength(50);
            entity.Property(e => e.Tpbarcode)
                .HasMaxLength(50)
                .HasColumnName("TPbarcode");
            entity.Property(e => e.WhCode).HasMaxLength(50);
        });

        modelBuilder.Entity<VTaskSearch>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_task_search");

            entity.Property(e => e.TaskId).HasMaxLength(50);
            entity.Property(e => e.Tpbarcode)
                .HasMaxLength(50)
                .HasColumnName("TPbarcode");
            entity.Property(e => e.WhCode).HasMaxLength(50);
        });

        modelBuilder.Entity<VTechnologyRoutingSub>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_Technology_RoutingSub");

            entity.Property(e => e.工序名称)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.物料id).HasColumnName("物料ID");
            entity.Property(e => e.物料名称)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.物料编码)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VWmsSaleSubActual>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_WMS_SaleSubActual");

            entity.Property(e => e.Quantity)
                .HasColumnType("decimal(38, 6)")
                .HasColumnName("quantity");
            entity.Property(e => e.Stage)
                .HasMaxLength(150)
                .HasColumnName("stage");
            entity.Property(e => e.Subid).HasColumnName("subid");
        });

        modelBuilder.Entity<WarehouseShelfConfig>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Warehous__3214EC077AA7D110");

            entity.ToTable("Warehouse_Shelf_Config", tb => tb.HasComment("仓库货架配置表，用于管理仓库、货架和出货口的对应关系"));

            entity.HasIndex(e => e.ShelfNumber, "IX_WarehouseShelfConfig_ShelfNumber");

            entity.HasIndex(e => e.ShippingPort, "IX_WarehouseShelfConfig_ShippingPort");

            entity.HasIndex(e => e.WarehouseCode, "IX_WarehouseShelfConfig_WarehouseCode");

            entity.Property(e => e.Id).HasComment("主键ID，自增");
            entity.Property(e => e.IsFrontShipping)
                .HasDefaultValue(true)
                .HasComment("前后出货标识：1-前出货，0-后出货");
            entity.Property(e => e.Remark).HasMaxLength(500);
            entity.Property(e => e.ShelfNumber)
                .HasMaxLength(50)
                .HasComment("货架号");
            entity.Property(e => e.ShippingPort)
                .HasMaxLength(50)
                .HasComment("出货口编号");
            entity.Property(e => e.WarehouseCode)
                .HasMaxLength(50)
                .HasComment("仓库编码");
        });

        modelBuilder.Entity<WfBillTypeReplaceUser>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Basic_BillTypeReplaceUser");

            entity.ToTable("Wf_BillTypeReplaceUser");

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.BillTypeId).HasComment("单据类型");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_BillTypeReplaceUser_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_Basic_BillTypeReplaceUser_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Basic_BillTypeReplaceUser_Remark");
            entity.Property(e => e.ReplaceUserId).HasComment("代理人");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
            entity.Property(e => e.UserId).HasComment("被代理人");
        });

        modelBuilder.Entity<WfFlowInstance>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Wf_FlowI__3214EC078F857222");

            entity.ToTable("Wf_FlowInstance");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreateTime)
                .HasDefaultValueSql("(getdate())", "DF__Wf_FlowIn__Creat__10216507")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserName)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Wf_FlowInstance_CreateUserName");
            entity.Property(e => e.CurrentStepName)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF__Wf_FlowIn__Curre__11158940");
            entity.Property(e => e.Description)
                .HasMaxLength(1500)
                .HasDefaultValue("", "DF__Wf_FlowIn__Descr__15DA3E5D");
            entity.Property(e => e.ExtenedData).HasDefaultValue("", "DF_Wf_FlowInstance_ExtenedData");
            entity.Property(e => e.FinishTime)
                .HasDefaultValueSql("(getdate())", "DF_Wf_FlowInstance_FinishTime")
                .HasColumnType("datetime");
            entity.Property(e => e.Name)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Wf_FlowInstance_Name");
            entity.Property(e => e.ReceiverIds)
                .HasMaxLength(1500)
                .HasDefaultValue("", "DF__Wf_FlowIn__Recei__0F2D40CE");
            entity.Property(e => e.ReceiverNames)
                .HasMaxLength(2500)
                .HasDefaultValue("", "DF__Wf_FlowIn__Recei__17C286CF");
        });

        modelBuilder.Entity<WfFlowInstanceHistory>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Wf_FlowInstanceHistory");

            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.LastUpdateDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<WfFlowInstanceStep>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Wf_FlowInstanceStep");

            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.FormField).HasMaxLength(150);
            entity.Property(e => e.LastUpdateDate).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(150);
            entity.Property(e => e.Position).HasMaxLength(150);
            entity.Property(e => e.Remark).HasMaxLength(150);
            entity.Property(e => e.Role).HasMaxLength(150);
            entity.Property(e => e.StepNumber).HasMaxLength(150);
            entity.Property(e => e.StepType).HasMaxLength(150);
        });

        modelBuilder.Entity<WfFlowInstanceStepTo>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Wf_FlowInstanceStepTo");

            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.LastUpdateDate).HasColumnType("datetime");
            entity.Property(e => e.Remark).HasMaxLength(150);
        });

        modelBuilder.Entity<WfFlowTemp>(entity =>
        {
            entity.ToTable("Wf_FlowTemp");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Code)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Wf_FlowTemp_Code");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())", "DF_Wf_FlowTemp_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.JsonData)
                .HasDefaultValue("")
                .HasColumnName("JSonData");
            entity.Property(e => e.LastUpdateDate)
                .HasDefaultValueSql("(getdate())", "DF_Wf_FlowTemp_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Wf_FlowTemp_Name");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Wf_FlowTemp_Remark");
            entity.Property(e => e.Version)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Wf_FlowTemp_Version");
        });

        modelBuilder.Entity<WfFlowTempStep>(entity =>
        {
            entity.ToTable("Wf_FlowTempStep");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())", "DF_Wf_FlowTempStep_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.FormField).HasMaxLength(150);
            entity.Property(e => e.LastUpdateDate)
                .HasDefaultValueSql("(getdate())", "DF_Wf_FlowTempStep_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Wf_FlowTempStep_Name");
            entity.Property(e => e.Position)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Wf_FlowTempStep_Position");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Wf_FlowTempStep_Remark");
            entity.Property(e => e.Role)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Wf_FlowTempStep_Role");
            entity.Property(e => e.StepNumber)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Wf_FlowTempStep_StepNumber");
            entity.Property(e => e.StepType)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Wf_FlowTempStep_StepType");
        });

        modelBuilder.Entity<WfFlowTempStepTo>(entity =>
        {
            entity.ToTable("Wf_FlowTempStepTo");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())", "DF_Wf_FlowTempStepTo_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateDate)
                .HasDefaultValueSql("(getdate())", "DF_Wf_FlowTempStepTo_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Wf_FlowTempStepTo_Remark");
        });

        modelBuilder.Entity<WfFlowType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Wf_FlowT__3214EC07D2F519D6");

            entity.ToTable("Wf_FlowType");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreateTime)
                .HasDefaultValueSql("(getdate())", "DF__Wf_FlowTy__Creat__44952D46")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(150);
            entity.Property(e => e.TypeName).HasMaxLength(50);
        });

        modelBuilder.Entity<WfForm>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Wf_Form__3214EC07963F93B5");

            entity.ToTable("Wf_Form");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreateTime)
                .HasDefaultValueSql("(getdate())", "DF__Wf_Form__CreateT__4B422AD5")
                .HasColumnType("datetime");
            entity.Property(e => e.Description)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF__Wf_Form__Descrip__4959E263");
            entity.Property(e => e.ExpireTime).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<WfForm1>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.TempId });

            entity.ToTable("Wf_Forms");

            entity.Property(e => e.BillNo)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Wf_Forms_BillNo");
            entity.Property(e => e.Column1)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column1");
            entity.Property(e => e.Column10)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column10");
            entity.Property(e => e.Column11)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column11");
            entity.Property(e => e.Column12)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column111");
            entity.Property(e => e.Column13)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column121");
            entity.Property(e => e.Column14)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column121_1");
            entity.Property(e => e.Column15)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column121_2");
            entity.Property(e => e.Column16)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column121_3");
            entity.Property(e => e.Column17)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column121_4");
            entity.Property(e => e.Column18)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column121_5");
            entity.Property(e => e.Column19)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column121_6");
            entity.Property(e => e.Column2)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column2");
            entity.Property(e => e.Column20)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column121_7");
            entity.Property(e => e.Column21)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column21");
            entity.Property(e => e.Column22)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column22");
            entity.Property(e => e.Column23)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column23");
            entity.Property(e => e.Column24)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column24");
            entity.Property(e => e.Column25)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column25");
            entity.Property(e => e.Column26)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column26");
            entity.Property(e => e.Column27)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column27");
            entity.Property(e => e.Column28)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column28");
            entity.Property(e => e.Column29)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column29");
            entity.Property(e => e.Column3)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column3");
            entity.Property(e => e.Column30)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column31");
            entity.Property(e => e.Column31)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column31_1");
            entity.Property(e => e.Column32)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column32");
            entity.Property(e => e.Column33)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column33");
            entity.Property(e => e.Column34)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column34");
            entity.Property(e => e.Column35)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column35");
            entity.Property(e => e.Column36)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column36");
            entity.Property(e => e.Column37)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column37");
            entity.Property(e => e.Column38)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column38");
            entity.Property(e => e.Column39)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column39");
            entity.Property(e => e.Column4)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column4");
            entity.Property(e => e.Column40)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column41");
            entity.Property(e => e.Column41)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column41_1");
            entity.Property(e => e.Column42)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column42");
            entity.Property(e => e.Column43)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column43");
            entity.Property(e => e.Column44)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column44");
            entity.Property(e => e.Column45)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column45");
            entity.Property(e => e.Column46)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column46");
            entity.Property(e => e.Column47)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column47");
            entity.Property(e => e.Column48)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column48");
            entity.Property(e => e.Column49)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column49");
            entity.Property(e => e.Column5)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column5");
            entity.Property(e => e.Column50)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column410");
            entity.Property(e => e.Column6)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column6");
            entity.Property(e => e.Column7)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column7");
            entity.Property(e => e.Column8)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column8");
            entity.Property(e => e.Column9)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF_Wf_Forms_Column9");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())", "DF_Wf_Forms_CreateDate")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<WfFormTemp>(entity =>
        {
            entity.ToTable("Wf_FormTemp");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.AfterSql).HasDefaultValue("");
            entity.Property(e => e.BeforeSql).HasDefaultValue("");
            entity.Property(e => e.CreateTime).HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.ListSql).HasDefaultValue("");
            entity.Property(e => e.Name).HasMaxLength(200);
        });

        modelBuilder.Entity<WfFormTempButton>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Wf_FormTempButton");

            entity.Property(e => e.BtnClass)
                .HasMaxLength(100)
                .HasDefaultValue("", "DF_Wf_FormTempButton_BtnClass");
            entity.Property(e => e.BtnSql).HasDefaultValue("", "DF_Wf_FormTempButton_BtnSql");
            entity.Property(e => e.BtnType)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Wf_FormTempButton_BtnType");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Wf_FormTempButton_Code");
            entity.Property(e => e.DisableFilter)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Wf_FormTempButton_DisableFilter");
            entity.Property(e => e.HiddenFilter)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Wf_FormTempButton_HiddenFilter");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_Wf_FormTempButton_Name");
        });

        modelBuilder.Entity<WfFormTempField>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Wf_FormTempField");

            entity.Property(e => e.Attribute)
                .HasMaxLength(1500)
                .HasDefaultValue("", "DF_Wf_FormTempField_Attribute");
            entity.Property(e => e.CalculationFormula)
                .HasMaxLength(1500)
                .HasDefaultValue("", "DF_Wf_FormTempField_CalculationFormula_1");
            entity.Property(e => e.Color)
                .HasMaxLength(100)
                .HasDefaultValue("", "DF__Wf_FormTe__Color__45619652");
            entity.Property(e => e.DateTimeDateType).HasMaxLength(50);
            entity.Property(e => e.DateTimeFormat).HasMaxLength(50);
            entity.Property(e => e.DisabledCondition)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Wf_FormTempField_DisabledCondition_1");
            entity.Property(e => e.FieldColumn).HasMaxLength(50);
            entity.Property(e => e.FieldDefault).HasMaxLength(50);
            entity.Property(e => e.FieldId)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_Wf_FormTempField_FieldId");
            entity.Property(e => e.FieldLabel).HasMaxLength(50);
            entity.Property(e => e.FieldType).HasMaxLength(50);
            entity.Property(e => e.FontSize)
                .HasDefaultValue(16m, "DF__Wf_FormTe__FontS__4749DEC4")
                .HasColumnType("decimal(18, 2)");
            entity.Property(e => e.HideCondition)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Wf_FormTempField_HideCondition_1");
            entity.Property(e => e.InputType)
                .HasMaxLength(20)
                .HasDefaultValue("", "DF_Wf_FormTempField_InputType_1");
            entity.Property(e => e.Options).HasMaxLength(2000);
            entity.Property(e => e.Placeholder).HasMaxLength(50);
            entity.Property(e => e.ReadonlyCondition)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Wf_FormTempField_ReadonlyCondition_1");
            entity.Property(e => e.RemoteDicType).HasMaxLength(50);
            entity.Property(e => e.RemoteView).HasMaxLength(50);
            entity.Property(e => e.RemoteViewLabel).HasMaxLength(50);
            entity.Property(e => e.RemoteViewValue).HasMaxLength(50);
            entity.Property(e => e.RequiredCondition)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_Wf_FormTempField_RequiredCondition_1");
            entity.Property(e => e.SwitchActiveLabel).HasMaxLength(50);
            entity.Property(e => e.SwitchActiveValue).HasMaxLength(50);
            entity.Property(e => e.SwitchOffLabel).HasMaxLength(50);
            entity.Property(e => e.SwitchOffValue).HasMaxLength(50);
            entity.Property(e => e.TabData)
                .HasMaxLength(1000)
                .HasDefaultValue("", "DF__Wf_FormTe__TabDa__3D572B8D");
            entity.Property(e => e.TabId)
                .HasMaxLength(100)
                .HasDefaultValue("", "DF__Wf_FormTe__TabId__3B6EE31B");
            entity.Property(e => e.TableCols).HasDefaultValue("", "DF__Wf_FormTe__Table__446D7219");
            entity.Property(e => e.TableSelectSql)
                .HasMaxLength(2000)
                .HasDefaultValue("", "DF__Wf_FormTe__Table__43794DE0");
            entity.Property(e => e.TableSelectType)
                .HasMaxLength(200)
                .HasDefaultValue("radio", "DF_Wf_FormTempField_TableSelectSql1");
            entity.Property(e => e.TextAlign)
                .HasMaxLength(100)
                .HasDefaultValue("", "DF__Wf_FormTe__TextA__483E02FD");
            entity.Property(e => e.VerifyPattern).HasMaxLength(50);
            entity.Property(e => e.WaesBind)
                .HasMaxLength(100)
                .HasDefaultValue("", "DF__Wf_FormTe__WAES___3EB498C3")
                .HasColumnName("WAES_Bind");
            entity.Property(e => e.Width).HasMaxLength(50);
        });

        modelBuilder.Entity<WmsBarCodeDiscernDetail>(entity =>
        {
            entity.ToTable("WMS_BarCodeDiscernDetail");

            entity.Property(e => e.ActualValue).HasMaxLength(50);
            entity.Property(e => e.BarCode).HasMaxLength(100);
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_BarCodeDiscernDetail_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.FieldName).HasComment("顺序");
            entity.Property(e => e.FieldType).HasComment("字段类型");
            entity.Property(e => e.Formate)
                .HasMaxLength(50)
                .HasComment("日期时间格式化");
            entity.Property(e => e.FromField)
                .HasMaxLength(50)
                .HasComment("OData字段");
            entity.Property(e => e.FromTable)
                .HasMaxLength(50)
                .HasComment("OData表");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_BarCodeDiscernDetail_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Length).HasComment("长度");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_BarCodeDiscernDetail_Remark");
            entity.Property(e => e.Status).HasComment("单据状态");
            entity.Property(e => e.TheoryValue).HasMaxLength(50);
        });

        modelBuilder.Entity<WmsBarCodeGroupSupportMain>(entity =>
        {
            entity.ToTable("WMS_BarCodeGroupSupportMain");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BarCode)
                .HasMaxLength(500)
                .HasComment("新生成Code")
                .HasDefaultValue("", "DF_WMS_BarCodeGroupSupportMain_BarCode");
            entity.Property(e => e.BillCode)
                .HasMaxLength(500)
                .HasComment("单据编码")
                .HasDefaultValue("", "DF_WMS_BarCodeGroupSupportMain_BillCode");
            entity.Property(e => e.BillDate)
                .HasComment("单据日期")
                .HasDefaultValueSql("(getdate())", "DF_WMS_BarCodeGroupSupportMain_BillDate");
            entity.Property(e => e.BillTypeId).HasComment("单据类型");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_BarCodeGroupSupportMain_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.DeptId).HasComment("部门");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_BarCodeGroupSupportMain_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("bigint");
            entity.Property(e => e.MaterialId).HasComment("物料id");
            entity.Property(e => e.Quantity)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.RecordId).HasComment("记录id");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_BarCodeGroupSupportMain_Remark");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.WareHouseId).HasComment("入库仓库ID");
        });

        modelBuilder.Entity<WmsBarCodeGroupSupportSub>(entity =>
        {
            entity.ToTable("WMS_BarCodeGroupSupportSub");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BarCode)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasComment("条码编码")
                .HasDefaultValue("", "DF_WMS_BarCodeGroupSupportSub_BarCode");
            entity.Property(e => e.BatchNum)
                .HasMaxLength(50)
                .HasComment("批次")
                .HasDefaultValue("", "DF_WMS_BarCodeGroupSupportSub_BatchNum");
            entity.Property(e => e.BillId).HasComment("单据id");
            entity.Property(e => e.BillSubId).HasComment("单据明细id");
            entity.Property(e => e.BillTypeId).HasComment("单据类型");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_BarCodeGroupSupportSub_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.CustomerId).HasComment("客户");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_BarCodeGroupSupportSub_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人");
            entity.Property(e => e.Level).HasComment("优先号");
            entity.Property(e => e.MainId).HasComment("主表id");
            entity.Property(e => e.MaterialId).HasComment("物料id");
            entity.Property(e => e.MinPackage)
                .HasComment("包装数")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Quantity)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_BarCodeGroupSupportSub_Remark");
            entity.Property(e => e.SourceBarCode)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasComment("源条码")
                .HasDefaultValue("’‘", "DF_WMS_BarCodeGroupSupportSub_SourceBarCode");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.SupplierId).HasComment("供应商");
            entity.Property(e => e.Template)
                .HasMaxLength(150)
                .HasComment("打印模板")
                .HasDefaultValue("", "DF_WMS_BarCodeGroupSupportSub_Template");
            entity.Property(e => e.WorkCenterId).HasComment("产线");
        });

        modelBuilder.Entity<WmsBarCodeInfoCp>(entity =>
        {
            entity.HasKey(e => e.Hbarcode).HasName("PK_Sc_BarCodeInfo_CP");

            entity.ToTable("WMS_BarCodeInfo_CP");

            entity.Property(e => e.Hbarcode)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("HBarcode");
            entity.Property(e => e.HbatchNum)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HBatchNum");
            entity.Property(e => e.HdateTime)
                .HasDefaultValueSql("(getdate())", "DF_Sc_BarCodeInfo_CP_HDateTime")
                .HasColumnType("datetime")
                .HasColumnName("HDateTime");
            entity.Property(e => e.HinterId)
                .ValueGeneratedOnAdd()
                .HasColumnName("HInterID");
            entity.Property(e => e.HitemId).HasColumnName("HItemID");
            entity.Property(e => e.Hmaker)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("HMaker");
            entity.Property(e => e.Hqty).HasColumnName("HQty");
            entity.Property(e => e.HsparesBarCode)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HSparesBarCode");
            entity.Property(e => e.HsparesTypeId).HasColumnName("HSparesTypeID");
            entity.Property(e => e.Hstatus)
                .HasComment("S,P,E(建立，在制，结束)")
                .HasColumnName("HStatus");
            entity.Property(e => e.Hwmsstatus).HasColumnName("HWMSstatus");
        });

        modelBuilder.Entity<WmsBarCodeMergeMain>(entity =>
        {
            entity.ToTable("WMS_BarCodeMergeMain");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BarCode)
                .HasMaxLength(500)
                .HasComment("新生成Code")
                .HasDefaultValue("", "DF_WMS_BarCodeMergeMain_BillCode1");
            entity.Property(e => e.BillCode)
                .HasMaxLength(500)
                .HasComment("单据编码")
                .HasDefaultValue("", "DF_WMS_BarCodeMergeMain_BillCode");
            entity.Property(e => e.BillDate)
                .HasComment("单据日期")
                .HasDefaultValueSql("(getdate())", "DF_WMS_BarCodeMergeMain_BillDate");
            entity.Property(e => e.BillTypeId).HasComment("单据类型");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_BarCodeMergeMain_CreateDate");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.DeptId).HasComment("部门");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_BarCodeMergeMain_LastUpdateDate");
            entity.Property(e => e.LastUpdateUserId).HasComment("bigint");
            entity.Property(e => e.MaterialId).HasComment("物料id");
            entity.Property(e => e.Quantity)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.RecordId).HasComment("记录id");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_BarCodeMergeMain_Remark");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.WareHouseId).HasComment("入库仓库ID");
        });

        modelBuilder.Entity<WmsBarCodeMergeSub>(entity =>
        {
            entity.ToTable("WMS_BarCodeMergeSub");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BarCode)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasComment("条码编码")
                .HasDefaultValue("", "DF_WMS_BarCodeMergeSub_BarCode");
            entity.Property(e => e.BatchNum)
                .HasMaxLength(50)
                .HasComment("批次")
                .HasDefaultValue("", "DF_WMS_BarCodeMergeSub_BatchNum");
            entity.Property(e => e.BillId).HasComment("单据id");
            entity.Property(e => e.BillSubId).HasComment("单据明细id");
            entity.Property(e => e.BillTypeId).HasComment("单据类型");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_BarCodeMergeSub_CreateDate");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.CustomerId).HasComment("客户");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_BarCodeMergeSub_LastUpdateDate");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人");
            entity.Property(e => e.Level).HasComment("优先号");
            entity.Property(e => e.MainId).HasComment("主表id");
            entity.Property(e => e.MaterialId).HasComment("物料id");
            entity.Property(e => e.MinPackage)
                .HasComment("包装数")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Quantity)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_BarCodeMergeSub_Remark");
            entity.Property(e => e.SourceBarCode)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasComment("源条码")
                .HasDefaultValue("’‘", "DF_WMS_BarCodeMergeSub_SourceBarCode");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.SupplierId).HasComment("供应商");
            entity.Property(e => e.Template)
                .HasMaxLength(150)
                .HasComment("打印模板")
                .HasDefaultValue("", "DF_WMS_BarCodeMergeSub_Template");
            entity.Property(e => e.WorkCenterId).HasComment("产线");
        });

        modelBuilder.Entity<WmsBarcodeInfo>(entity =>
        {
            entity.ToTable("WMS_BarcodeInfo", tb => tb.HasComment("条码信息表"));

            entity.HasIndex(e => e.BarCode, "uni_Barcode").IsUnique();

            entity.Property(e => e.BarCode)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasComment("条码")
                .HasDefaultValue("", "DF_WMS_BarcodeInfo_BarCode");
            entity.Property(e => e.BarCodeBind)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasComment("条码")
                .HasDefaultValue("", "DF_WMS_BarcodeInfo_BarCode1");
            entity.Property(e => e.BatchNum)
                .HasMaxLength(50)
                .HasComment("批次")
                .HasDefaultValue("", "DF_WMS_BarcodeInfo_BatchNum");
            entity.Property(e => e.BillId).HasComment("单据ID");
            entity.Property(e => e.BillSubId).HasComment("单据明细Id");
            entity.Property(e => e.BillTypeId).HasComment("单据类型");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_BarcodeInfo_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.CustomerId).HasComment("客户");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_BarcodeInfo_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Level).HasComment("优先号");
            entity.Property(e => e.LotNumber)
                .HasMaxLength(500)
                .HasComment("缸号")
                .HasDefaultValue("", "DF_WMS_BarcodeInfo_LotNumber");
            entity.Property(e => e.MaterialCodeBind)
                .HasMaxLength(300)
                .HasComment("物料Id")
                .HasDefaultValue("", "DF_WMS_BarcodeInfo_MaterialId1");
            entity.Property(e => e.MaterialId).HasComment("物料Id");
            entity.Property(e => e.MinPackage)
                .HasComment("包装量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.PackingBarCode)
                .HasMaxLength(300)
                .HasDefaultValue("", "DF_WMS_BarcodeInfo_TPBarCode1");
            entity.Property(e => e.Qcstatus)
                .HasComment("装箱标签")
                .HasColumnName("QCStatus");
            entity.Property(e => e.QrbarCodeQty)
                .HasComment("条码打印数量")
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("QRBarCodeQty");
            entity.Property(e => e.Quantity)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.QuantityBind)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_BarcodeInfo_Remark");
            entity.Property(e => e.Stage)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_BarcodeInfo_stage")
                .HasColumnName("stage");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.SupplierId).HasComment("供应商ID");
            entity.Property(e => e.Template)
                .HasMaxLength(150)
                .HasComment("打印模板")
                .HasDefaultValue("", "DF_WMS_BarcodeInfo_Template");
            entity.Property(e => e.TpbarCode)
                .HasMaxLength(300)
                .HasDefaultValue("", "DF_WMS_BarcodeInfo_TPBarCode")
                .HasColumnName("TPBarCode");
            entity.Property(e => e.ValidityDate)
                .HasDefaultValueSql("(getdate())", "DF_WMS_BarcodeInfo_ValidityDate")
                .HasColumnType("datetime");
            entity.Property(e => e.WorkCenterId).HasComment("产线");
        });

        modelBuilder.Entity<WmsBarcodeQuan>(entity =>
        {
            entity.ToTable("WMS_BarcodeQuan", tb => tb.HasComment("条码状态表"));

            entity.HasIndex(e => e.BarCode, "IX_WMS_BarcodeQuan_Barcode");

            entity.HasIndex(e => e.BarCode, "IX_WMS_BarcodeQuan_MaterialId");

            entity.HasIndex(e => e.WareAreaId, "IX_WMS_BarcodeQuan_WareAreaID");

            entity.HasIndex(e => e.WareHouseId, "IX_WMS_BarcodeQuan_WareHouseId");

            entity.HasIndex(e => e.BarCode, "uni_Barcode").IsUnique();

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.BarCode)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasComment("条码")
                .HasDefaultValue("", "DF_WMS_BarcodeQuan_BarCode");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_BarcodeQuan_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_BarcodeQuan_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.MaterialId).HasComment("物料ID");
            entity.Property(e => e.Qcstatus)
                .HasComment("加急状态")
                .HasColumnName("QCStatus");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_BarcodeQuan_Remark");
            entity.Property(e => e.ResourceId).HasComment("机台ID");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.WareAreaId).HasComment("库位ID");
            entity.Property(e => e.WareHouseId).HasComment("仓库ID");
        });

        modelBuilder.Entity<WmsBarcodeTransfer>(entity =>
        {
            entity.ToTable("WMS_BarcodeTransfer", tb => tb.HasComment("条码事务表"));

            entity.Property(e => e.BarCode)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasComment("条码")
                .HasDefaultValue("", "DF_WMS_BarcodeTransfer_BarCode");
            entity.Property(e => e.BatchNum)
                .HasMaxLength(50)
                .HasComment("批次")
                .HasDefaultValue("", "DF_WMS_BarcodeTransfer_BatchNum");
            entity.Property(e => e.BillId).HasComment("单据ID");
            entity.Property(e => e.BillSubId).HasComment("单据明细Id");
            entity.Property(e => e.BillTypeId).HasComment("单据类型");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_BarcodeTransfer_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.CustomerId).HasComment("客户");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_BarcodeTransfer_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.MaterialId).HasComment("物料Id");
            entity.Property(e => e.PackingBarCode)
                .HasMaxLength(300)
                .HasDefaultValue("", "DF_WMS_BarcodeTransfer_PackingBarCode");
            entity.Property(e => e.Quantity)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_BarcodeTransfer_Remark");
            entity.Property(e => e.ResourceId).HasComment("机台ID");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.SupplierId).HasComment("供应商ID");
            entity.Property(e => e.TransferId).HasComment("事务ID");
            entity.Property(e => e.WareAreaId).HasComment("库位ID");
            entity.Property(e => e.WareHouseId).HasComment("仓库ID");
            entity.Property(e => e.WorkCenterId).HasComment("产线");
        });

        modelBuilder.Entity<WmsBarcodecombineMain>(entity =>
        {
            entity.ToTable("WMS_BarcodecombineMain");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("ID");
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.LastUpdateDate).HasColumnType("datetime");
            entity.Property(e => e.Remark).HasMaxLength(150);
            entity.Property(e => e.SourceBarCode).HasMaxLength(500);
        });

        modelBuilder.Entity<WmsBarcodesplitMain>(entity =>
        {
            entity.ToTable("WMS_BarcodesplitMain");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BillCode)
                .HasMaxLength(500)
                .HasComment("单据编码")
                .HasDefaultValue("", "DF_WMS_BarcodesplitMain_BillCode");
            entity.Property(e => e.BillDate)
                .HasComment("单据日期")
                .HasDefaultValueSql("(getdate())", "DF_WMS_BarcodesplitMain_BillDate");
            entity.Property(e => e.BillTypeId).HasComment("单据类型");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_BarcodesplitMain_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.DeptId).HasComment("部门");
            entity.Property(e => e.LackQty)
                .HasComment("拆分包数")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_BarcodesplitMain_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人");
            entity.Property(e => e.MaterialId).HasComment("物料ID");
            entity.Property(e => e.MinPackage).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.OutWareHouseId).HasComment("库位ID");
            entity.Property(e => e.Quantity).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Recovery)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_BarcodesplitMain_Recovery");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_BarcodesplitMain_Remark");
            entity.Property(e => e.SourceBarCode)
                .HasMaxLength(500)
                .HasComment("源条码")
                .HasDefaultValue("", "DF_WMS_BarcodesplitMain_SourceBarCode");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.Type).HasComment("拆分类型");
            entity.Property(e => e.Unpack)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_BarcodesplitMain_Unpack");
            entity.Property(e => e.WareHouseId).HasComment("库位ID");
        });

        modelBuilder.Entity<WmsBarcodesplitSub>(entity =>
        {
            entity.ToTable("WMS_BarcodesplitSub");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BarCode)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasComment("条码编码")
                .HasDefaultValue("", "DF_WMS_BarcodesplitSub_BarCode");
            entity.Property(e => e.BatchNum)
                .HasMaxLength(50)
                .HasComment("批次")
                .HasDefaultValue("", "DF_WMS_BarcodesplitSub_BatchNum");
            entity.Property(e => e.BillId).HasComment("单据id");
            entity.Property(e => e.BillSubId).HasComment("单据明细id");
            entity.Property(e => e.BillTypeId).HasComment("单据类型");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_BarcodesplitSub_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.CustomerId).HasComment("客户");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_BarcodesplitSub_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人");
            entity.Property(e => e.Level).HasComment("优先号");
            entity.Property(e => e.MainId).HasComment("主表id");
            entity.Property(e => e.MaterialId).HasComment("物料id");
            entity.Property(e => e.MinPackage)
                .HasComment("包装数")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Pdatemplate)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_BarcodesplitSub_PDATemplate")
                .HasColumnName("PDATemplate");
            entity.Property(e => e.Quantity)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_BarcodesplitSub_Remark");
            entity.Property(e => e.SourceBarCode)
                .HasMaxLength(500)
                .HasComment("源条码")
                .HasDefaultValue("", "DF_WMS_BarcodesplitSub_SourceBarCode");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.SupplierId).HasComment("供应商");
            entity.Property(e => e.Template)
                .HasMaxLength(150)
                .HasComment("打印模板")
                .HasDefaultValue("", "DF_WMS_BarcodesplitSub_Template");
            entity.Property(e => e.WorkCenterId).HasComment("产线");
        });

        modelBuilder.Entity<WmsBillBarCodeCreateRecord>(entity =>
        {
            entity.ToTable("WMS_BillBarCodeCreateRecord");

            entity.HasIndex(e => e.MaterialId, "IX_WMS_BillBarCodeCreateRecord");

            entity.HasIndex(e => e.MaterialPrintTemplateId, "IX_WMS_BillBarCodeCreateRecord_1");

            entity.HasIndex(e => e.SupplierId, "IX_WMS_BillBarCodeCreateRecord_2");

            entity.HasIndex(e => e.WorkCenterId, "IX_WMS_BillBarCodeCreateRecord_3");

            entity.HasIndex(e => e.CustomerId, "IX_WMS_BillBarCodeCreateRecord_4");

            entity.HasIndex(e => e.BillId, "IX_WMS_BillBarCodeCreateRecord_5");

            entity.HasIndex(e => e.BillSubId, "IX_WMS_BillBarCodeCreateRecord_6");

            entity.HasIndex(e => e.BillTypeId, "IX_WMS_BillBarCodeCreateRecord_7");

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.BatchNum)
                .HasMaxLength(50)
                .HasComment("批次")
                .HasDefaultValue("", "DF_WMS_BillBarCodeCreateRecord_BatchNum");
            entity.Property(e => e.BillDate)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_WMS_BillBarCodeCreateRecord_BillDate");
            entity.Property(e => e.BillId).HasComment("单据Id");
            entity.Property(e => e.BillSubId).HasComment("单据明细Id");
            entity.Property(e => e.BillTypeId).HasComment("单据类型");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_BillBarCodeCreateRecord_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.CustomerId).HasComment("客户");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_BillBarCodeCreateRecord_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.MaterialId).HasComment("物料ID");
            entity.Property(e => e.MaterialPrintTemplateId).HasComment("物料标签ID");
            entity.Property(e => e.MinPackage)
                .HasComment("包装量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Quantity)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
            entity.Property(e => e.SupplierId).HasComment("供应商ID");
            entity.Property(e => e.WorkCenterId).HasComment("产线ID");
        });

        modelBuilder.Entity<WmsCircularPackaging>(entity =>
        {
            entity.ToTable("WMS_CircularPackaging");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_CircularPackaging_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_CircularPackaging_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.PackageQuantity)
                .HasComment("备注")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.RecycledPackagingMaterial)
                .HasMaxLength(150)
                .HasComment("单据编码")
                .HasDefaultValue("", "DF_Table_1_Code_1");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_CircularPackaging_Remark");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
            entity.Property(e => e.UnclassifiedStores)
                .HasMaxLength(150)
                .HasComment("单据名称")
                .HasDefaultValue("", "DF_Table_1_Name");
        });

        modelBuilder.Entity<WmsDefectRegistrationInterface>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("WMS_DefectRegistrationInterface");

            entity.Property(e => e.DefectCode).HasMaxLength(150);
            entity.Property(e => e.DefectEnd).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.DefectName).HasMaxLength(150);
            entity.Property(e => e.DefectStart).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Describe).HasMaxLength(150);
            entity.Property(e => e.Grid)
                .HasMaxLength(150)
                .HasColumnName("GRid");
            entity.Property(e => e.ProductionOrder).HasMaxLength(150);
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("");
            entity.Property(e => e.Roll).HasMaxLength(150);
            entity.Property(e => e.Severity).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<WmsDisassembleInMain>(entity =>
        {
            entity.ToTable("WMS_DisassembleInMain");

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.BillCode)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_DisassembleInMain_BillCode");
            entity.Property(e => e.BillDate)
                .HasDefaultValueSql("(getdate())", "DF_WMS_DisassembleInMain_BillDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_DisassembleInMain_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_DisassembleInMain_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Quantity).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.RcvPerson)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Table_1_Remark1_3");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_DisassembleInMain_Remark");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
            entity.Property(e => e.SyncNo)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_DisassembleInMain_SyncNo");
            entity.Property(e => e.SyncRemark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_DisassembleInMain_SyncRemark");
        });

        modelBuilder.Entity<WmsDisassembleInSub>(entity =>
        {
            entity.ToTable("WMS_DisassembleInSub");

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_DisassembleInSub_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_DisassembleInSub_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Ngquantity)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NGQuantity");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_DisassembleInSub_Remark");
            entity.Property(e => e.Stage)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_DisassembleInSub_Stage");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
            entity.Property(e => e.SubQuantity).HasColumnType("decimal(18, 6)");
        });

        modelBuilder.Entity<WmsDisassembleMain>(entity =>
        {
            entity.ToTable("WMS_DisassembleMain");

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.BillCode)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_DisassembleMain_BillCode");
            entity.Property(e => e.BillDate)
                .HasDefaultValueSql("(getdate())", "DF_WMS_DisassembleMain_BillDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_DisassembleMain_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_DisassembleMain_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.PlanEndDate)
                .HasDefaultValueSql("(getdate())", "DF_WMS_DisassembleMain_PlanEndDate")
                .HasColumnType("datetime");
            entity.Property(e => e.PlanStartDate)
                .HasDefaultValueSql("(getdate())", "DF_WMS_DisassembleMain_PlanStartDate")
                .HasColumnType("datetime");
            entity.Property(e => e.Quantity).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_DisassembleMain_Remark");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
        });

        modelBuilder.Entity<WmsDisassembleSub>(entity =>
        {
            entity.ToTable("WMS_DisassembleSub");

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_DisassembleSub_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_DisassembleSub_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Ngquantity)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NGQuantity");
            entity.Property(e => e.Okquantity)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("OKQuantity");
            entity.Property(e => e.Quantity).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_DisassembleSub_Remark");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
            entity.Property(e => e.UseQuantity).HasColumnType("decimal(18, 6)");
        });

        modelBuilder.Entity<WmsDisassembleSubActual>(entity =>
        {
            entity.ToTable("WMS_DisassembleSubActual");

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.ActualDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_Table_1_CreateDate1")
                .HasColumnType("datetime");
            entity.Property(e => e.ActualQuantity).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_DisassembleSubActual_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_DisassembleSubActual_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Quantity).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_DisassembleSubActual_Remark");
            entity.Property(e => e.Stage)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Table_1_Remark1_2");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
        });

        modelBuilder.Entity<WmsErpPurchaseMain>(entity =>
        {
            entity.ToTable("WMS_ERP_PurchaseMain");

            entity.Property(e => e.BillCode)
                .HasMaxLength(150)
                .HasComment("单据编号")
                .HasDefaultValue("", "DF_WMS_ERP_PurchaseMain_BillCode");
            entity.Property(e => e.BillDate)
                .HasComment("单据时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_ERP_PurchaseMain_BillDate");
            entity.Property(e => e.BillTypeId).HasComment("单据类型");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_ERP_PurchaseMain_CreateDate");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.DeptId).HasComment("部门");
            entity.Property(e => e.EmployeeId).HasComment("人员");
            entity.Property(e => e.Erpid)
                .HasComment("erpid")
                .HasColumnName("ERPId");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_ERP_PurchaseMain_LastUpdateDate");
            entity.Property(e => e.LastUpdateUserId).HasComment("修改人");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_ERP_PurchaseMain_Remark");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.SupplierId).HasComment("供应商");
            entity.Property(e => e.WareHouseId).HasComment("入库仓库");
        });

        modelBuilder.Entity<WmsErpPurchaseSub>(entity =>
        {
            entity.ToTable("WMS_ERP_PurchaseSub");

            entity.Property(e => e.BatchNum)
                .HasMaxLength(200)
                .HasComment("批号")
                .HasDefaultValue("", "DF_WMS_ERP_PurchaseSub_BatchNum");
            entity.Property(e => e.BoxsQuantity)
                .HasComment("退货箱数")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_ERP_PurchaseSub_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.Erpid)
                .HasComment("ERPId")
                .HasColumnName("ERPId");
            entity.Property(e => e.Erpsubid)
                .HasComment("ERPsubid")
                .HasColumnName("ERPsubid");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_ERP_PurchaseSub_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("修改人");
            entity.Property(e => e.MainId).HasComment("采购入库/出库主表ID");
            entity.Property(e => e.MaterialId).HasComment("物料ID");
            entity.Property(e => e.Money)
                .HasComment("金额")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.PackQuantity)
                .HasComment("单包数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Price)
                .HasComment("单价")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Quantity)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Reason)
                .HasMaxLength(150)
                .HasComment("退货原因")
                .HasDefaultValue("", "DF_WMS_ERP_PurchaseSub_Reason");
            entity.Property(e => e.ReceiveBoxsQuantity)
                .HasComment("接收箱数")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.ReceiveQuantity)
                .HasComment("接收数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_ERP_PurchaseSub_Remark");
            entity.Property(e => e.SourceMainId).HasComment("源单主表ID");
            entity.Property(e => e.SourceSubId).HasComment("源单子表ID");
            entity.Property(e => e.SourceTypeId).HasComment("源单类型");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.TaxRate)
                .HasComment("税率")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.WareHouseId).HasComment("入库仓库");
        });

        modelBuilder.Entity<WmsInventoryBarcode>(entity =>
        {
            entity.ToTable("WMS_InventoryBarcode", tb => tb.HasComment("条码信息表"));

            entity.Property(e => e.BarCode)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasComment("条码")
                .HasDefaultValue("", "DF_WMS_InventoryBarcode_BarCode");
            entity.Property(e => e.BatchNum)
                .HasMaxLength(50)
                .HasComment("批次")
                .HasDefaultValue("", "DF_WMS_InventoryBarcode_BatchNum");
            entity.Property(e => e.BillId).HasComment("单据ID");
            entity.Property(e => e.BillSubId).HasComment("单据明细Id");
            entity.Property(e => e.BillTypeId).HasComment("单据类型");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_InventoryBarcode_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.CustomerId).HasComment("客户");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_InventoryBarcode_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Level).HasComment("优先号");
            entity.Property(e => e.MaterialId).HasComment("物料Id");
            entity.Property(e => e.MinPackage)
                .HasComment("包装量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Quantity)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_InventoryBarcode_Remark");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.SupplierId).HasComment("供应商ID");
            entity.Property(e => e.Template)
                .HasMaxLength(150)
                .HasComment("打印模板")
                .HasDefaultValue("", "DF_WMS_InventoryBarcode_Template");
            entity.Property(e => e.WorkCenterId).HasComment("产线");
        });

        modelBuilder.Entity<WmsInventoryMain>(entity =>
        {
            entity.ToTable("WMS_InventoryMain", tb => tb.HasComment("盘点单"));

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.BillCode)
                .HasMaxLength(150)
                .HasComment("单据编码")
                .HasDefaultValue("", "DF_WMS_InventoryMain_BillCode");
            entity.Property(e => e.BillDate)
                .HasComment("单据日期")
                .HasDefaultValueSql("(getdate())", "DF_WMS_InventoryMain_BillDate");
            entity.Property(e => e.BillTypeId).HasComment("单据类型ID");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_InventoryMain_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_InventoryMain_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_InventoryMain_Remark");
            entity.Property(e => e.Status).HasComment("单据状态");
            entity.Property(e => e.WareHouseId).HasComment("仓库id");
        });

        modelBuilder.Entity<WmsInventoryMaterial>(entity =>
        {
            entity.ToTable("WMS_InventoryMaterial");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasComment("ID");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_InventoryMaterial_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.InventoryMainId)
                .HasComment("盘点单主表id")
                .HasDefaultValueSql("('')", "DF_Table_1_BarCode")
                .HasColumnName("InventoryMainID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_InventoryMaterial_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.MaterialId).HasComment("物料ID");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_InventoryMaterial_Remark");
            entity.Property(e => e.Status).HasComment("状态");
        });

        modelBuilder.Entity<WmsInventorySub>(entity =>
        {
            entity.ToTable("WMS_InventorySub", tb => tb.HasComment("采购订单子表"));

            entity.Property(e => e.Id).HasComment("Id");
            entity.Property(e => e.AreaId)
                .HasComment("库位ID")
                .HasColumnName("AreaID");
            entity.Property(e => e.BarCode)
                .HasMaxLength(500)
                .HasComment("条码")
                .HasDefaultValue("’‘", "DF_WMS_InventorySub_BarCode");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_InventorySub_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_InventorySub_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.MainId).HasComment("采购订单主表ID");
            entity.Property(e => e.MaterialId).HasComment("物料ID");
            entity.Property(e => e.Quantity)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_InventorySub_Remark");
            entity.Property(e => e.Status).HasComment("单据状态");
            entity.Property(e => e.Type)
                .HasComment("盘点类型")
                .HasColumnName("type");
        });

        modelBuilder.Entity<WmsInventorySubActual>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("WMS_InventorySubActual");

            entity.Property(e => e.Barcode)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasComment("物料条码");
            entity.Property(e => e.BatchNum)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("批次");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_ProductionOrderSubActual_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.Id).HasComment("主键");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_ProductionOrderSubActual_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Level).HasComment("条码层级");
            entity.Property(e => e.MainId).HasComment("收获单Id");
            entity.Property(e => e.MaterialId).HasComment("物料id");
            entity.Property(e => e.MinPackage)
                .HasComment("包装量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Quantity)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.SubId).HasComment("收货单子表ID");
            entity.Property(e => e.Template)
                .HasMaxLength(150)
                .HasComment("打印模板")
                .HasDefaultValue("", "DF_WMS_ProductionOrderSubActual_Template");
            entity.Property(e => e.WareHouseId).HasComment("仓库");
        });

        modelBuilder.Entity<WmsInventoryWareArea>(entity =>
        {
            entity.ToTable("WMS_InventoryWareArea");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_InventoryWareArea_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.InventoryMainId)
                .HasComment("盘点单主表id")
                .HasColumnName("InventoryMainID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_InventoryWareArea_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Table_1_Remark1");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.WareAreaId)
                .HasComment("库位id")
                .HasColumnName("WareAreaID");
        });

        modelBuilder.Entity<WmsJobhmwcsout>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("WMS_JOBHMWCSOut");
        });

        modelBuilder.Entity<WmsLineCutting>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("WMS_LineCutting");

            entity.Property(e => e.BarCode)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasComment("条码")
                .HasDefaultValue("", "DF_WMS_LineCutting_BarCode");
            entity.Property(e => e.BatchNum)
                .HasMaxLength(50)
                .HasComment("批次")
                .HasDefaultValue("", "DF_WMS_LineCutting_BatchNum");
            entity.Property(e => e.BillCode)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_LineCutting_BillCode");
            entity.Property(e => e.BillDate)
                .HasComment("单据日期")
                .HasDefaultValueSql("(getdate())", "DF_WMS_LineCutting_BillDate");
            entity.Property(e => e.BillTypeId).HasComment("单据类型");
            entity.Property(e => e.CreateDate)
                .HasComment("创建日期")
                .HasDefaultValueSql("(getdate())", "DF_WMS_LineCutting_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后更新时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_LineCutting_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后更新人");
            entity.Property(e => e.MaterialId).HasComment("物料");
            entity.Property(e => e.Quantity)
                .HasComment("领用套数")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.ReasonId).HasComment("领用类型");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_LineCutting_Remark");
            entity.Property(e => e.Stage)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_LineCutting_Stage");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.Template).HasComment("模板ID");
            entity.Property(e => e.WareHouseId).HasComment("仓库");
        });

        modelBuilder.Entity<WmsLineCuttingSub>(entity =>
        {
            entity.ToTable("WMS_LineCuttingSub");

            entity.Property(e => e.BarCode)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasComment("条码")
                .HasDefaultValue("", "DF_WMS_LineCuttingSub_BarCode");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())", "DF_WMS_LineCuttingSub_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateDate)
                .HasDefaultValueSql("(getdate())", "DF_WMS_LineCuttingSub_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.MinPackage)
                .HasComment("最小包装量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Quantity)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_LineCuttingSub_Remark");
        });

        modelBuilder.Entity<WmsLineReturnMain>(entity =>
        {
            entity.ToTable("WMS_LineReturnMain");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BillCode)
                .HasMaxLength(150)
                .HasDefaultValue("");
            entity.Property(e => e.BillDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("");
        });

        modelBuilder.Entity<WmsLineReturnSub>(entity =>
        {
            entity.ToTable("WMS_LineReturnSub");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ActualQuantity).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.LotNumber)
                .HasMaxLength(500)
                .HasDefaultValue("")
                .HasComment("缸号");
            entity.Property(e => e.Quantity).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("");
        });

        modelBuilder.Entity<WmsLineReturnSubActual>(entity =>
        {
            entity.ToTable("WMS_LineReturnSubActual");

            entity.Property(e => e.BarCode)
                .HasMaxLength(150)
                .HasDefaultValue("");
            entity.Property(e => e.Batch)
                .HasMaxLength(150)
                .HasDefaultValue("");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Quantity).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("");
        });

        modelBuilder.Entity<WmsManualMaterialReturnMain>(entity =>
        {
            entity.ToTable("WMS_ManualMaterialReturnMain");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BillCode)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_ManualMaterialReturnMain_BillCode");
            entity.Property(e => e.BillDate)
                .HasComment("单据日期")
                .HasDefaultValueSql("(getdate())", "DF_WMS_ManualMaterialReturnMain_BillDate");
            entity.Property(e => e.BillTypeId).HasComment("单据类型");
            entity.Property(e => e.CreateDate)
                .HasComment("创建日期")
                .HasDefaultValueSql("(getdate())", "DF_WMS_ManualMaterialReturnMain_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后更新时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_ManualMaterialReturnMain_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后更新人");
            entity.Property(e => e.OutWareHouseId).HasComment("出库仓库");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_ManualMaterialReturnMain_Remark");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.SupplierId).HasComment("供应商ID");
            entity.Property(e => e.SyncNo)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_ManualMaterialReturnMain_SyncNo");
            entity.Property(e => e.SyncRemark).HasDefaultValue("", "DF_WMS_ManualMaterialReturnMain_SyncRemark");
        });

        modelBuilder.Entity<WmsManualMaterialReturnSub>(entity =>
        {
            entity.ToTable("WMS_ManualMaterialReturnSub");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ActualQuantity)
                .HasComment("实际数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_ManualMaterialReturnSub_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后更新时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_ManualMaterialReturnSub_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后更新人");
            entity.Property(e => e.MaterialId).HasComment("物料ID");
            entity.Property(e => e.PurchaseMainId).HasComment("源单主表ID");
            entity.Property(e => e.PurchaseSubId).HasComment("源单子表ID");
            entity.Property(e => e.RefundDeductionQty)
                .HasComment("退货扣款数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.RejectedQty)
                .HasComment("拒收数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_ManualMaterialReturnSub_Remark");
            entity.Property(e => e.ReturnAndReplenishmentQty)
                .HasComment("退货补货数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Rkqty)
                .HasComment("入库数量")
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("RKQty");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.UnitId).HasComment("接收数量");
        });

        modelBuilder.Entity<WmsManualMaterialReturnSubActual>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("WMS_ManualMaterialReturnSubActual");

            entity.Property(e => e.ActualQuantity)
                .HasComment("实际数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Barcode)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasComment("物料条码");
            entity.Property(e => e.BatchNum)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("批次");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_ManualMaterialReturnSubActual_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.Id).HasComment("主键");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_ManualMaterialReturnSubActual_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.MainId).HasComment("收获单Id");
            entity.Property(e => e.MaterialId).HasComment("物料id");
            entity.Property(e => e.Quantity)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_ManualMaterialReturnSubActual_Remark");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.SubId).HasComment("收货单子表ID");
            entity.Property(e => e.SupplierId).HasComment("供应商ID");
            entity.Property(e => e.WareHouseId).HasComment("仓库");
        });

        modelBuilder.Entity<WmsMesintoPurchase>(entity =>
        {
            entity.ToTable("WMS_MESIntoPurchase");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BarCode)
                .HasMaxLength(500)
                .HasComment("条码")
                .HasDefaultValue("", "DF_WMS_MESIntoPurchase_BarCode");
            entity.Property(e => e.BarCodeFlag).HasComment("是否有条码（0否1是）");
            entity.Property(e => e.BillDate)
                .HasComment("单据日期")
                .HasDefaultValueSql("(getdate())", "DF_WMS_MESIntoPurchase_BillDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CompleteDate)
                .HasDefaultValueSql("(getdate())", "DF_WMS_MESIntoPurchase_completeDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())", "DF_WMS_MESIntoPurchase_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.DeductFlag).HasComment("是否倒扣料（0否1是）");
            entity.Property(e => e.LastUpdateDate)
                .HasDefaultValueSql("(getdate())", "DF_WMS_MESIntoPurchase_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.MaterialId).HasComment("物料ID");
            entity.Property(e => e.MeslotNo)
                .HasMaxLength(500)
                .HasComment("MES批号")
                .HasDefaultValue("", "DF_WMS_MESIntoPurchase_MESLotNO")
                .HasColumnName("MESLotNO");
            entity.Property(e => e.ProductionBillCode)
                .HasMaxLength(500)
                .HasComment("入库单号")
                .HasDefaultValue("‘’", "DF_WMS_MESIntoPurchase_PurchaseNO");
            entity.Property(e => e.ProductionOrderMainId).HasComment("生产订单id");
            entity.Property(e => e.Quantity)
                .HasComment("0")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_MESIntoPurchase_Remark");
            entity.Property(e => e.Stage)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_MESIntoPurchase_Stage");
            entity.Property(e => e.StartDate)
                .HasDefaultValueSql("(getdate())", "DF_WMS_MESIntoPurchase_startDate")
                .HasColumnType("datetime");
            entity.Property(e => e.UtensilBarCode)
                .HasMaxLength(500)
                .HasComment("器具条码")
                .HasDefaultValue("", "DF_WMS_MESIntoPurchase_UtensilBarCode");
        });

        modelBuilder.Entity<WmsMoveMain>(entity =>
        {
            entity.ToTable("WMS_MoveMain", tb => tb.HasComment("调拨单"));

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.BillCode)
                .HasMaxLength(150)
                .HasComment("单据编码")
                .HasDefaultValue("", "DF_WMS_MoveMain_BillCode");
            entity.Property(e => e.BillDate)
                .HasComment("单据日期")
                .HasDefaultValueSql("(getdate())", "DF_WMS_MoveMain_BillDate");
            entity.Property(e => e.BillTypeId).HasComment("单据类型ID");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_MoveMain_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_MoveMain_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_MoveMain_Remark");
            entity.Property(e => e.Status).HasComment("单据状态");
        });

        modelBuilder.Entity<WmsMoveSub>(entity =>
        {
            entity.ToTable("WMS_MoveSub", tb => tb.HasComment("结算表"));

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.BillCode)
                .HasMaxLength(150)
                .HasComment("单据编码")
                .HasDefaultValue("", "DF_WMS_MoveSub_BillCode");
            entity.Property(e => e.BillDate)
                .HasComment("单据日期")
                .HasDefaultValueSql("(getdate())", "DF_WMS_MoveSub_BillDate");
            entity.Property(e => e.BillTypeId).HasComment("单据类型ID");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_MoveSub_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.DeptId).HasComment("采购部门ID");
            entity.Property(e => e.EmployId).HasComment("结算人ID");
            entity.Property(e => e.ExpressNumber)
                .HasMaxLength(150)
                .HasComment("快递单号")
                .HasDefaultValue("", "DF_WMS_MoveSub_ExpressNumber");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_MoveSub_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Line).HasComment("行号");
            entity.Property(e => e.MaterialId).HasComment("物料ID");
            entity.Property(e => e.Quantity)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_MoveSub_Remark");
            entity.Property(e => e.Status).HasComment("单据状态");
            entity.Property(e => e.SupplierId).HasComment("供应商ID");
        });

        modelBuilder.Entity<WmsNoBarcodeTransfer>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_WMS_NoBarcodeTransferr");

            entity.ToTable("WMS_NoBarcodeTransfer");

            entity.Property(e => e.BatchNum)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_WMS_NoBarcodeTransfer_BatchNum");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())", "DF_WMS_NoBarcodeTransfer_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateDate)
                .HasDefaultValueSql("(getdate())", "DF_WMS_NoBarcodeTransfer_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.Quantity).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_NoBarcodeTransfer_Remark");
        });

        modelBuilder.Entity<WmsNonBarcodeInfo>(entity =>
        {
            entity.ToTable("WMS_NonBarcodeInfo");

            entity.Property(e => e.BatchNum)
                .HasMaxLength(50)
                .HasDefaultValue("", "DF_WMS_NonBarcodeInfo_BatchNum");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())", "DF_WMS_NonBarcodeInfo_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateDate)
                .HasDefaultValueSql("(getdate())", "DF_WMS_NonBarcodeInfo_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.Quantity).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_NonBarcodeInfo_Remark");
            entity.Property(e => e.Stage)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_NonBarcodeInfo_Stage");
            entity.Property(e => e.Type).HasComment("(0 原料 ，1成品)");
        });

        modelBuilder.Entity<WmsOrderDetail>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("WMS_Order_details");

            entity.Property(e => e.BNo)
                .HasMaxLength(150)
                .HasColumnName("b_no");
            entity.Property(e => e.Content1)
                .HasMaxLength(150)
                .HasColumnName("CONTENT_1");
            entity.Property(e => e.CountryOfOrigin)
                .HasMaxLength(150)
                .HasColumnName("Country_of_origin");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())")
                .HasComment("创建时间")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.DefectBig)
                .HasMaxLength(150)
                .HasColumnName("Defect_big");
            entity.Property(e => e.DefectSmall)
                .HasMaxLength(150)
                .HasColumnName("Defect_Small");
            entity.Property(e => e.Design)
                .HasMaxLength(150)
                .HasColumnName("design");
            entity.Property(e => e.DyeLot)
                .HasMaxLength(150)
                .HasColumnName("Dye_lot");
            entity.Property(e => e.EachLength)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Each_length");
            entity.Property(e => e.FabricName)
                .HasMaxLength(150)
                .HasColumnName("Fabric_name");
            entity.Property(e => e.GrossWeight)
                .HasMaxLength(150)
                .HasColumnName("gross_weight");
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.LastUpdateDate)
                .HasDefaultValueSql("(getdate())")
                .HasComment("最后修改时间")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.LotRol)
                .HasMaxLength(150)
                .HasColumnName("Lot_Rol");
            entity.Property(e => e.Ltem)
                .HasMaxLength(150)
                .HasColumnName("ltem");
            entity.Property(e => e.ManufacturingDate).HasColumnName("Manufacturing_Date");
            entity.Property(e => e.MillNo)
                .HasMaxLength(150)
                .HasColumnName("mill_no");
            entity.Property(e => e.NameGoods)
                .HasMaxLength(150)
                .HasColumnName("Name_goods");
            entity.Property(e => e.NameOfVendor)
                .HasMaxLength(150)
                .HasColumnName("Name_of_vendor");
            entity.Property(e => e.Net)
                .HasMaxLength(150)
                .HasColumnName("net");
            entity.Property(e => e.ProductionOrder).HasMaxLength(150);
            entity.Property(e => e.QtyM)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Qty_m");
            entity.Property(e => e.Remark).HasMaxLength(150);
            entity.Property(e => e.Remark1)
                .HasMaxLength(150)
                .HasColumnName("Remark_1");
            entity.Property(e => e.Remark10)
                .HasMaxLength(150)
                .HasColumnName("Remark_10");
            entity.Property(e => e.Remark2)
                .HasMaxLength(150)
                .HasColumnName("Remark_2");
            entity.Property(e => e.Remark3)
                .HasMaxLength(150)
                .HasColumnName("Remark_3");
            entity.Property(e => e.Remark4)
                .HasMaxLength(150)
                .HasColumnName("Remark_4");
            entity.Property(e => e.Remark5)
                .HasMaxLength(150)
                .HasColumnName("Remark_5");
            entity.Property(e => e.Remark6)
                .HasMaxLength(150)
                .HasColumnName("Remark_6");
            entity.Property(e => e.Remark7)
                .HasMaxLength(150)
                .HasColumnName("Remark_7");
            entity.Property(e => e.Remark8)
                .HasMaxLength(150)
                .HasColumnName("Remark_8");
            entity.Property(e => e.Remark9)
                .HasMaxLength(150)
                .HasColumnName("Remark_9");
            entity.Property(e => e.Roll).HasMaxLength(150);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(150)
                .HasColumnName("Roll_number");
            entity.Property(e => e.Status).HasComment("单据状态");
            entity.Property(e => e.SumLen)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Sum_len");
            entity.Property(e => e.Width)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("width");
            entity.Property(e => e.Yardage).HasMaxLength(150);
        });

        modelBuilder.Entity<WmsOtherMain>(entity =>
        {
            entity.ToTable("WMS_OtherMain", tb => tb.HasComment("结算表"));

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.BillCode)
                .HasMaxLength(150)
                .HasComment("单据编码")
                .HasDefaultValue("", "DF_WMS_OtherMain_BillCode");
            entity.Property(e => e.BillDate)
                .HasComment("单据日期")
                .HasDefaultValueSql("(getdate())", "DF_WMS_OtherMain_BillDate");
            entity.Property(e => e.BillTypeId).HasComment("单据类型ID");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_OtherMain_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.DeptId).HasComment("领用部门ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_OtherMain_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.ProductionMainid).HasComment("生产订单ID");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_OtherMain_Remark");
            entity.Property(e => e.SourceType).HasComment("来源类型（0：后台，1：app）");
            entity.Property(e => e.Status).HasComment("单据状态");
            entity.Property(e => e.SyncNo).HasMaxLength(150);
            entity.Property(e => e.SyncRemark).HasDefaultValue("", "DF_WMS_OtherMain_SyncRemark");
            entity.Property(e => e.Tpye).HasComment("费用领用类型");
        });

        modelBuilder.Entity<WmsOtherSub>(entity =>
        {
            entity.ToTable("WMS_OtherSub", tb => tb.HasComment("采购订单子表"));

            entity.Property(e => e.Id).HasComment("Id");
            entity.Property(e => e.ActualBoxsQuantity)
                .HasComment("实际箱数")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.ActualQuantity)
                .HasComment("实际数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_OtherSub_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_OtherSub_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.MainId).HasComment("采购订单主表ID");
            entity.Property(e => e.MaterialId).HasComment("物料ID");
            entity.Property(e => e.Quantity)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_OtherSub_Remark");
            entity.Property(e => e.Status).HasComment("单据状态");
        });

        modelBuilder.Entity<WmsOtherSubActual>(entity =>
        {
            entity.ToTable("WMS_OtherSubActual");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasComment("主键");
            entity.Property(e => e.ActualQuantity)
                .HasComment("实际数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Barcode)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasComment("物料条码");
            entity.Property(e => e.BatchNum)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("批次");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_OtherSubActual_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_OtherSubActual_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Level).HasComment("条码层级");
            entity.Property(e => e.MainId).HasComment("收获单Id");
            entity.Property(e => e.MaterialId).HasComment("物料id");
            entity.Property(e => e.MinPackage)
                .HasComment("包装量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Quantity)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.ReceivedQuantity)
                .HasComment("接收数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.SubId).HasComment("收货单子表ID");
            entity.Property(e => e.SupplierId).HasComment("供应商ID");
            entity.Property(e => e.Template)
                .HasMaxLength(150)
                .HasComment("打印模板")
                .HasDefaultValue("", "DF_WMS_OtherSubActual_Template");
            entity.Property(e => e.WareHouseId).HasComment("仓库");
        });

        modelBuilder.Entity<WmsPickMain>(entity =>
        {
            entity.ToTable("WMS_PickMain", tb => tb.HasComment("生产领料/退料/委外领料"));

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.BillCode)
                .HasMaxLength(150)
                .HasComment("单据编码")
                .HasDefaultValue("", "DF_WMS_PickMain_BillCode");
            entity.Property(e => e.BillDate)
                .HasComment("单据日期")
                .HasDefaultValueSql("(getdate())", "DF_WMS_PickMain_BillDate");
            entity.Property(e => e.BillTypeId).HasComment("单据类型ID");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_PickMain_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.DeptId).HasComment("部门ID");
            entity.Property(e => e.EmployeeId).HasComment("入库人");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_PickMain_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_PickMain_Remark");
            entity.Property(e => e.Status).HasComment("单据状态");
            entity.Property(e => e.WareHouseId).HasComment("仓库ID");
        });

        modelBuilder.Entity<WmsPickSub>(entity =>
        {
            entity.ToTable("WMS_PickSub", tb => tb.HasComment("生产领料退料子表"));

            entity.Property(e => e.Id).HasComment("Id");
            entity.Property(e => e.BatchNum)
                .HasMaxLength(50)
                .HasComment("批次")
                .HasDefaultValue("", "DF_WMS_PickSub_BatchNum");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_PickSub_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_PickSub_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.MainId).HasComment("采购订单主表ID");
            entity.Property(e => e.MaterialId).HasComment("物料ID");
            entity.Property(e => e.Quantity)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_PickSub_Remark");
            entity.Property(e => e.Status).HasComment("单据状态");
        });

        modelBuilder.Entity<WmsPickingMain>(entity =>
        {
            entity.ToTable("WMS_PickingMain");

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.BillCode)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_PickingMain_BillCode");
            entity.Property(e => e.BillDate)
                .HasDefaultValueSql("(getdate())", "DF_WMS_PickingMain_BillDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_PickingMain_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_PickingMain_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_PickingMain_Remark");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
            entity.Property(e => e.SyncNo)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_PickingMain_SyncNo");
            entity.Property(e => e.SyncRemark).HasDefaultValue("", "DF_WMS_PickingMain_SyncRemark");
        });

        modelBuilder.Entity<WmsPickingSub>(entity =>
        {
            entity.ToTable("WMS_PickingSub");

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.ActualQuantity).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_PickingSub_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_PickingSub_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.LotNumber)
                .HasMaxLength(500)
                .HasDefaultValue("")
                .HasComment("缸号");
            entity.Property(e => e.ProductionMainId).HasComment("生产入库单主表ID");
            entity.Property(e => e.ProductionPpbomMainId)
                .HasComment("用料清单主表ID")
                .HasColumnName("ProductionPPbomMainId");
            entity.Property(e => e.ProductionPpbomSubId)
                .HasComment("用料清单子表ID")
                .HasColumnName("ProductionPPbomSubId");
            entity.Property(e => e.ProductionSubId).HasComment("生产入库单子表ID");
            entity.Property(e => e.Quantity).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_PickingSub_Remark");
            entity.Property(e => e.Station)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_Table_1_Remark1_4");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
        });

        modelBuilder.Entity<WmsPickingSubActual>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_WMS_PickingsubActual");

            entity.ToTable("WMS_PickingSubActual");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasComment("主键");
            entity.Property(e => e.Barcode)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasComment("物料条码");
            entity.Property(e => e.BatchNum)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("批次");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_PickingsubActual_CreateDate");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_PickingsubActual_LastUpdateDate");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.LotNumber)
                .HasMaxLength(500)
                .HasDefaultValue("")
                .HasComment("缸号");
            entity.Property(e => e.MainId).HasComment("收获单Id");
            entity.Property(e => e.MaterialId).HasComment("物料id");
            entity.Property(e => e.MinPackage)
                .HasComment("包装量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Quantity)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_PickingSubActual_Remark");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.SubId).HasComment("收货单子表ID");
            entity.Property(e => e.Template)
                .HasMaxLength(150)
                .HasComment("打印模板")
                .HasDefaultValue("", "DF_WMS_PickingsubActual_Template");
            entity.Property(e => e.WareHouseId).HasComment("仓库");
        });

        modelBuilder.Entity<WmsProcessPlanBillMesWeld>(entity =>
        {
            entity.HasKey(e => e.HinterId);

            entity.ToTable("WMS_ProcessPlanBill_MES_Weld");

            entity.Property(e => e.HinterId).HasColumnName("HInterID");
            entity.Property(e => e.Hdate)
                .HasColumnType("datetime")
                .HasColumnName("HDate");
            entity.Property(e => e.Hhour)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("HHour");
            entity.Property(e => e.HmakeDate)
                .HasColumnType("datetime")
                .HasColumnName("HMakeDate");
            entity.Property(e => e.Hmaker)
                .HasMaxLength(20)
                .HasColumnName("HMaker");
            entity.Property(e => e.Hno).HasColumnName("HNo");
            entity.Property(e => e.HplanId).HasColumnName("HPlanID");
            entity.Property(e => e.Hqty)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("HQty");
            entity.Property(e => e.Hremark)
                .HasMaxLength(500)
                .HasColumnName("HRemark");
            entity.Property(e => e.HreportQty)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("HReportQty");
            entity.Property(e => e.HresourceId).HasColumnName("HResourceID");
            entity.Property(e => e.Hstatus).HasColumnName("HStatus");
            entity.Property(e => e.HweldInformationId).HasColumnName("HWeldInformationID");
        });

        modelBuilder.Entity<WmsProductionMain>(entity =>
        {
            entity.ToTable("WMS_ProductionMain", tb => tb.HasComment("结算表"));

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.BillCode)
                .HasMaxLength(150)
                .HasComment("单据编码")
                .HasDefaultValue("", "DF_WMS_ProductionMain_BillCode");
            entity.Property(e => e.BillDate)
                .HasComment("单据日期")
                .HasDefaultValueSql("(getdate())", "DF_WMS_ProductionMain_BillDate");
            entity.Property(e => e.BillTypeId).HasComment("单据类型ID");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_ProductionMain_CreateDate");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_ProductionMain_LastUpdateDate");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_ProductionMain_Remark");
            entity.Property(e => e.SourceOrderId).HasComment("生产订单ID");
            entity.Property(e => e.Status).HasComment("单据状态");
            entity.Property(e => e.SyncNo)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_ProductionMain_SyncNo");
            entity.Property(e => e.SyncRemark).HasDefaultValue("", "DF_WMS_ProductionMain_SyncRemark");
            entity.Property(e => e.Urgent)
                .HasComment("是否加急")
                .HasDefaultValueSql("('')", "DF_WMS_ProductionMain_Urgent_1");
        });

        modelBuilder.Entity<WmsProductionOrderMain>(entity =>
        {
            entity.ToTable("WMS_ProductionOrderMain");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BillCode)
                .HasMaxLength(150)
                .HasComment("单据编码")
                .HasDefaultValue("", "DF_WMS_ProductionOrderMain_BillCode");
            entity.Property(e => e.BillDate)
                .HasComment("单据日期")
                .HasDefaultValueSql("(getdate())", "DF_WMS_ProductionOrderMain_BillDate");
            entity.Property(e => e.BillTypeClassifyId).HasComment("订单类型");
            entity.Property(e => e.BillTypeId).HasComment("单据类型");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_ProductionOrderMain_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.DeptId).HasComment("部门ID");
            entity.Property(e => e.Erpid)
                .HasComment("ERPID")
                .HasColumnName("ERPId");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后更新时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_ProductionOrderMain_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后更新人");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_ProductionOrderMain_Remark");
            entity.Property(e => e.Stage)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_ProductionOrderMain_Stage");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.WorkCenterId).HasComment("工作中心");
        });

        modelBuilder.Entity<WmsProductionOrderSub>(entity =>
        {
            entity.ToTable("WMS_ProductionOrderSub");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ArrivalQuantity)
                .HasComment("到货数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.CheckStatus).HasComment("勾选状态");
            entity.Property(e => e.CollectingQuantity)
                .HasComment("已领数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.CreateDate)
                .HasComment("创建日期")
                .HasDefaultValueSql("(getdate())", "DF_WMS_ProductionOrderSub_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.Erpid)
                .HasComment("ERPID")
                .HasColumnName("ERPId");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后更新日期")
                .HasDefaultValueSql("(getdate())", "DF_WMS_ProductionOrderSub_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后更新人ID");
            entity.Property(e => e.Line).HasComment("行号");
            entity.Property(e => e.MainId).HasComment("主表ID");
            entity.Property(e => e.MaterialId).HasComment("物料ID");
            entity.Property(e => e.PackQuantity)
                .HasDefaultValue(1m, "DF_WMS_ProductionOrderSub_PackQuantity_1")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Quantity)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_ProductionOrderSub_Remark");
            entity.Property(e => e.Status).HasComment("状态");
        });

        modelBuilder.Entity<WmsProductionPpbomMain>(entity =>
        {
            entity.ToTable("WMS_ProductionPPbomMain");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BillCode)
                .HasMaxLength(150)
                .HasComment("单据编码")
                .HasDefaultValue("", "DF_WMS_ProductionPPbomMain_BillCode");
            entity.Property(e => e.BillDate)
                .HasComment("单据日期")
                .HasDefaultValueSql("(getdate())", "DF_WMS_ProductionPPbomMain_BillDate");
            entity.Property(e => e.BillTypeId).HasComment("单据类型");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_ProductionPPbomMain_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.Erpid)
                .HasComment("ERPID")
                .HasColumnName("ERPId");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后更新时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_ProductionPPbomMain_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后更新人");
            entity.Property(e => e.OrderQuantity).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.ProductionMaterialId).HasComment("成品ID");
            entity.Property(e => e.ProductionOrderMainId)
                .HasComment("生产订单子表ID")
                .HasColumnName("ProductionOrderMainID");
            entity.Property(e => e.ProductionOrderSubId)
                .HasComment("生产订单子表ID")
                .HasColumnName("ProductionOrderSubID");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_ProductionPPbomMain_Remark");
            entity.Property(e => e.Status).HasComment("状态");
        });

        modelBuilder.Entity<WmsProductionPpbomSub>(entity =>
        {
            entity.ToTable("WMS_ProductionPPbomSub");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BadQuantity)
                .HasComment("不良数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.CreateDate)
                .HasComment("创建日期")
                .HasDefaultValueSql("(getdate())", "DF_WMS_ProductionPPbomSub_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.Erpid)
                .HasComment("ERPID")
                .HasColumnName("ERPId");
            entity.Property(e => e.Erpsubid).HasColumnName("ERPsubid");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后更新日期")
                .HasDefaultValueSql("(getdate())", "DF_WMS_ProductionPPbomSub_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后更新人ID");
            entity.Property(e => e.Line).HasComment("行号");
            entity.Property(e => e.LossRate).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.LotNumber)
                .HasMaxLength(500)
                .HasDefaultValue("")
                .HasComment("缸号");
            entity.Property(e => e.MainId).HasComment("主表ID");
            entity.Property(e => e.MaterialId).HasComment("物料ID");
            entity.Property(e => e.OutWareHouseId).HasComment("出库仓库");
            entity.Property(e => e.PickQuantity)
                .HasComment("领料数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.PracticalQuantity)
                .HasComment("实际用量")
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("practicalQuantity");
            entity.Property(e => e.Quantity)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_ProductionPPbomSub_Remark");
            entity.Property(e => e.ReturnQuantity)
                .HasComment("退回数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.StdQuantity).HasColumnType("decimal(18, 6)");
        });

        modelBuilder.Entity<WmsProductionSub>(entity =>
        {
            entity.ToTable("WMS_ProductionSub", tb => tb.HasComment("采购订单子表"));

            entity.Property(e => e.Id).HasComment("Id");
            entity.Property(e => e.BatchNum)
                .HasMaxLength(100)
                .HasComment("批次")
                .HasDefaultValue("", "DF_WMS_ProductionSub_BatchNum");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_ProductionSub_CreateDate");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_ProductionSub_LastUpdateDate");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.MainId).HasComment("采购订单主表ID");
            entity.Property(e => e.MaterialId).HasComment("物料ID");
            entity.Property(e => e.Quantity)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_ProductionSub_Remark");
            entity.Property(e => e.SourceOrderId).HasComment("生产订单ID");
            entity.Property(e => e.SourceOrderSubId).HasComment("生产订单子表ID");
            entity.Property(e => e.Status).HasComment("单据状态");
        });

        modelBuilder.Entity<WmsProductionSubActual>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("WMS_ProductionSubActual");

            entity.Property(e => e.Barcode)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasComment("物料条码");
            entity.Property(e => e.BatchNum)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("批次");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_ProductionSubActual_CreateDate");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.Id).HasComment("主键");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_ProductionSubActual_LastUpdateDate");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Level).HasComment("条码层级");
            entity.Property(e => e.MainId).HasComment("收获单Id");
            entity.Property(e => e.MaterialId).HasComment("物料id");
            entity.Property(e => e.MinPackage)
                .HasComment("包装量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Quantity)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.SubId).HasComment("收货单子表ID");
            entity.Property(e => e.SupplierId).HasComment("供应商ID");
            entity.Property(e => e.Template)
                .HasMaxLength(150)
                .HasComment("打印模板")
                .HasDefaultValue("", "DF_WMS_ProductionSubActual_Template");
            entity.Property(e => e.WareHouseId).HasComment("仓库");
            entity.Property(e => e.WorkCenterId).HasComment("工作重心ID");
        });

        modelBuilder.Entity<WmsPurchaseMain>(entity =>
        {
            entity.ToTable("WMS_PurchaseMain", tb => tb.HasComment("采购出/入库"));

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.AttachmentFile)
                .HasComment("拍照图片")
                .HasDefaultValue("", "DF_WMS_PurchaseMain_AttachmentFile");
            entity.Property(e => e.BillCode)
                .HasMaxLength(150)
                .HasComment("单据编码")
                .HasDefaultValue("", "DF_WMS_PurchaseMain_BillCode");
            entity.Property(e => e.BillDate)
                .HasComment("单据日期")
                .HasDefaultValueSql("(getdate())", "DF_WMS_PurchaseMain_BillDate");
            entity.Property(e => e.BillTypeId).HasComment("单据类型ID");
            entity.Property(e => e.Cause)
                .HasMaxLength(500)
                .HasComment("退货原因")
                .HasDefaultValue("", "DF_WMS_PurchaseMain_Cause");
            entity.Property(e => e.Contact)
                .HasMaxLength(150)
                .HasComment("联系方式")
                .HasDefaultValue("", "DF_WMS_PurchaseMain_Contact");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_PurchaseMain_CreateDate");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.DeptId).HasComment("部门Id");
            entity.Property(e => e.EmployeeId).HasComment("采购人Id");
            entity.Property(e => e.Erpid)
                .HasComment("ERPId")
                .HasColumnName("ERPId");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_PurchaseMain_LastUpdateDate");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.LogisticsInfo)
                .HasMaxLength(150)
                .HasComment("物流信息")
                .HasDefaultValue("", "DF_WMS_PurchaseMain_LogisticsInfo");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_PurchaseMain_Remark");
            entity.Property(e => e.Status).HasComment("单据状态");
            entity.Property(e => e.SupplierAddressId).HasComment("供应商地址ID");
            entity.Property(e => e.SupplierId).HasComment("供应商Id");
            entity.Property(e => e.SyncNo)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_PurchaseMain_SyncNo");
            entity.Property(e => e.SyncRemark).HasDefaultValue("", "DF_WMS_PurchaseMain_SyncRemark");
            entity.Property(e => e.WareHouseId).HasComment("入库仓库ID");
        });

        modelBuilder.Entity<WmsPurchaseOrderMain>(entity =>
        {
            entity.ToTable("WMS_PurchaseOrderMain", tb => tb.HasComment("采购订单主表"));

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.AddressId).HasComment("交货地点");
            entity.Property(e => e.BillCode)
                .HasMaxLength(150)
                .HasComment("单据编码")
                .HasDefaultValue("", "DF_WMS_PurchaseOrderMain_BillCode");
            entity.Property(e => e.BillDate)
                .HasComment("单据日期")
                .HasDefaultValueSql("(getdate())", "DF_WMS_PurchaseOrderMain_BillDate");
            entity.Property(e => e.BillTypeClassifyId).HasComment("单据类型");
            entity.Property(e => e.BillTypeId).HasComment("单据类型ID");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_PurchaseOrderMain_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.DeliveryDate)
                .HasComment("预计到货时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_PurchaseOrderMain_DeliveryDate");
            entity.Property(e => e.DeptId).HasComment("采购部门ID");
            entity.Property(e => e.EmployeeId).HasComment("采购人ID");
            entity.Property(e => e.Erpid)
                .HasComment("ERPId")
                .HasColumnName("ERPId");
            entity.Property(e => e.FlowTempId).HasDefaultValue(0L, "DF_WMS_PurchaseOrderMain_FlowTempId");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_PurchaseOrderMain_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_PurchaseOrderMain_Remark");
            entity.Property(e => e.Status).HasComment("单据状态");
            entity.Property(e => e.SupplierId).HasComment("供应商ID");
            entity.Property(e => e.ThisDeliveryDate)
                .HasComment("本次到货时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_PurchaseOrderMain_DeliveryDate1");
        });

        modelBuilder.Entity<WmsPurchaseOrderSub>(entity =>
        {
            entity.ToTable("WMS_PurchaseOrderSub", tb => tb.HasComment("采购订单子表"));

            entity.Property(e => e.Id).HasComment("Id");
            entity.Property(e => e.BadQuantity)
                .HasComment("不良数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_PurchaseOrderSub_CreateDate");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.DeliveryDate).HasDefaultValueSql("(getdate())", "DF_WMS_PurchaseOrderSub_DeliveryDate");
            entity.Property(e => e.DeliveryPlanQuantity)
                .HasComment("交货计划数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.DeliveryQuantity)
                .HasComment("送货数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Erpid)
                .HasComment("ERPId")
                .HasColumnName("ERPId");
            entity.Property(e => e.InStorageQuantity)
                .HasComment("入库数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_PurchaseOrderSub_LastUpdateDate");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Line).HasComment("行号");
            entity.Property(e => e.MainId).HasComment("采购订单主表ID");
            entity.Property(e => e.MaterialId).HasComment("物料ID");
            entity.Property(e => e.Money)
                .HasComment("金额")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.PackQuantity)
                .HasComment("包装数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Price)
                .HasComment("单价")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Quantity)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.ReceivedQuantity)
                .HasComment("接收数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_PurchaseOrderSub_Remark");
            entity.Property(e => e.ReturnQty).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Status).HasComment("单据状态");
            entity.Property(e => e.TaxRate)
                .HasComment("税率")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.ThisQuantity)
                .HasComment("本次交货数量")
                .HasColumnType("decimal(18, 6)");
        });

        modelBuilder.Entity<WmsPurchaseSub>(entity =>
        {
            entity.ToTable("WMS_PurchaseSub", tb => tb.HasComment("采购入库/出库子表"));

            entity.Property(e => e.Id).HasComment("Id");
            entity.Property(e => e.BatchNum)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("批次")
                .HasDefaultValue("", "DF_WMS_PurchaseSub_BatchNum_1");
            entity.Property(e => e.BoxsQuantity)
                .HasComment("退货箱数")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_PurchaseSub_CreateDate");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.Erpid)
                .HasComment("ERPId")
                .HasColumnName("ERPId");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_PurchaseSub_LastUpdateDate");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.MainId).HasComment("采购入库/出库主表ID");
            entity.Property(e => e.MaterialId).HasComment("物料ID");
            entity.Property(e => e.Money)
                .HasComment("金额")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Price)
                .HasComment("单价")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Quantity)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Reason)
                .HasMaxLength(150)
                .HasComment("退货原因")
                .HasDefaultValue("", "DF_WMS_PurchaseSub_Reason");
            entity.Property(e => e.ReceiveBoxsQuantity)
                .HasComment("接收箱数")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.ReceiveQuantity)
                .HasComment("接收数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_PurchaseSub_Remark");
            entity.Property(e => e.SourceMainId).HasComment("源单主表ID");
            entity.Property(e => e.SourceSubId).HasComment("源单子表ID");
            entity.Property(e => e.SourceTypeId).HasComment("源单类型");
            entity.Property(e => e.Status).HasComment("单据状态");
            entity.Property(e => e.TaxRate)
                .HasComment("税率")
                .HasColumnType("decimal(18, 6)");
        });

        modelBuilder.Entity<WmsPurchaseSubActual>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("WMS_PurchaseSubActual");

            entity.Property(e => e.Barcode)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasComment("物料条码");
            entity.Property(e => e.BatchNum)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("批次");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_PurchaseSubActual_CreateDate");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.Id).HasComment("主键");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_PurchaseSubActual_LastUpdateDate");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Level).HasComment("条码层级");
            entity.Property(e => e.MainId).HasComment("收获单Id");
            entity.Property(e => e.MaterialId).HasComment("物料id");
            entity.Property(e => e.MinPackage)
                .HasComment("包装量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Quantity)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.SubId).HasComment("收货单子表ID");
            entity.Property(e => e.SupplierId).HasComment("供应商ID");
            entity.Property(e => e.Template)
                .HasMaxLength(150)
                .HasComment("打印模板")
                .HasDefaultValue("", "DF_WMS_PurchaseSubActual_Template");
            entity.Property(e => e.WareHouseId).HasComment("仓库");
        });

        modelBuilder.Entity<WmsQmstoWmsmain>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("WMS_QMSToWMSMain");

            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.LastUpdateDate).HasColumnType("datetime");
            entity.Property(e => e.Ngquantity)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("NGQuantity");
            entity.Property(e => e.Okquantity)
                .HasColumnType("decimal(18, 6)")
                .HasColumnName("OKQuantity");
            entity.Property(e => e.PurchaseBillCode).HasMaxLength(150);
            entity.Property(e => e.QcbillCode)
                .HasMaxLength(150)
                .HasColumnName("QCBillCode");
            entity.Property(e => e.Qcdate)
                .HasColumnType("datetime")
                .HasColumnName("QCDate");
            entity.Property(e => e.Qcstatus).HasColumnName("QCStatus");
            entity.Property(e => e.Remark).HasMaxLength(150);
            entity.Property(e => e.WmsbillCode)
                .HasMaxLength(150)
                .HasColumnName("WMSBillCode");
        });

        modelBuilder.Entity<WmsQmstoWmssub>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("WMS_QMSToWMSSub");

            entity.Property(e => e.BarCode).HasMaxLength(150);
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.LastUpdateDate).HasColumnType("datetime");
            entity.Property(e => e.Remark).HasMaxLength(150);
        });

        modelBuilder.Entity<WmsQueryDateNo>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("WMS_QueryDateNo");

            entity.Property(e => e.QuDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<WmsQueryStnWlinfo>(entity =>
        {
            entity.ToTable("WMS_QueryStnWLInfo");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BarCode)
                .HasMaxLength(500)
                .HasComment("新生成Code")
                .HasDefaultValue("", "DF_WMS_QueryStnWLInfo_BillCode1");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_QueryStnWLInfo_CreateDate");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_QueryStnWLInfo_LastUpdateDate");
            entity.Property(e => e.LastUpdateUserId).HasComment("bigint");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_QueryStnWLInfo_Remark");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.WareAreaCode)
                .HasMaxLength(150)
                .HasComment("入库仓库ID")
                .HasDefaultValueSql("((0))", "DF_WMS_QueryStnWLInfo_WareHouseId");
            entity.Property(e => e.Weight).HasColumnType("decimal(18, 0)");
        });

        modelBuilder.Entity<WmsRollMarkingInformation>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("WMS_ROLL_marking_information");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Interval).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Position).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ProductionOrder).HasMaxLength(150);
            entity.Property(e => e.Roll).HasMaxLength(150);
        });

        modelBuilder.Entity<WmsSaleMain>(entity =>
        {
            entity.ToTable("WMS_SaleMain", tb => tb.HasComment("销售发货/退货"));

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.AttachmentFile).HasDefaultValue("", "DF_WMS_SaleMain_AttachmentFile");
            entity.Property(e => e.BillCode)
                .HasMaxLength(150)
                .HasComment("单据编码")
                .HasDefaultValue("", "DF_WMS_SaleMain_BillCode");
            entity.Property(e => e.BillDate)
                .HasComment("单据日期")
                .HasDefaultValueSql("(getdate())", "DF_WMS_SaleMain_BillDate");
            entity.Property(e => e.BillTypeId).HasComment("单据类型ID");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_SaleMain_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.CustomerAddress)
                .HasMaxLength(150)
                .HasComment("客户地址")
                .HasDefaultValue("", "DF_WMS_SaleMain_CustomerAddress");
            entity.Property(e => e.Customerid).HasComment("客户ID");
            entity.Property(e => e.Employee)
                .HasMaxLength(150)
                .HasComment("收货人")
                .HasDefaultValue("", "DF_WMS_SaleMain_EmployeeId");
            entity.Property(e => e.EmployeePhone)
                .HasMaxLength(150)
                .HasComment("收货人电话")
                .HasDefaultValue("", "DF_WMS_SaleMain_EmployeePhone");
            entity.Property(e => e.Inspect)
                .HasComment("是否检验")
                .HasColumnName("inspect");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_SaleMain_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_SaleMain_Remark");
            entity.Property(e => e.Status).HasComment("单据状态");
            entity.Property(e => e.SyncNo)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_SaleMain_SyncNo");
            entity.Property(e => e.SyncRemark).HasDefaultValue("", "DF_WMS_SaleMain_SyncRemark");
        });

        modelBuilder.Entity<WmsSaleOrderMain>(entity =>
        {
            entity.ToTable("WMS_SaleOrderMain", tb => tb.HasComment("采购订单主表"));

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.BillCode)
                .HasMaxLength(150)
                .HasComment("单据编码")
                .HasDefaultValue("", "DF_WMS_SaleOrderMain_BillCode");
            entity.Property(e => e.BillDate)
                .HasComment("单据日期")
                .HasDefaultValueSql("(getdate())", "DF_WMS_SaleOrderMain_BillDate");
            entity.Property(e => e.BillTypeId).HasComment("单据类型ID");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_SaleOrderMain_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.CustomerAddress)
                .HasMaxLength(150)
                .HasComment("客户地址")
                .HasDefaultValue("", "DF_WMS_SaleOrderMain_SupplierId1");
            entity.Property(e => e.CustomerId).HasComment("客户ID");
            entity.Property(e => e.CustomerSalesOrder)
                .HasMaxLength(150)
                .HasComment("客户销售订单号")
                .HasDefaultValue("", "DF_WMS_SaleOrderMain_BillCode1");
            entity.Property(e => e.DeliveryDate)
                .HasComment("预计到货时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_SaleOrderMain_DeliveryDate");
            entity.Property(e => e.DeptId).HasComment("采购部门ID");
            entity.Property(e => e.EmployeeId).HasComment("采购人ID");
            entity.Property(e => e.Erpid)
                .HasComment("ERPId")
                .HasColumnName("ERPId");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_SaleOrderMain_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_SaleOrderMain_Remark");
            entity.Property(e => e.Status).HasComment("单据状态");
            entity.Property(e => e.ThisDeliveryDate)
                .HasComment("本次到货时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_SaleOrderMain_DeliveryDate1");
        });

        modelBuilder.Entity<WmsSaleOrderSub>(entity =>
        {
            entity.ToTable("WMS_SaleOrderSub", tb => tb.HasComment("采购订单子表"));

            entity.Property(e => e.Id).HasComment("Id");
            entity.Property(e => e.BadQuantity)
                .HasComment("不良数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_SaleOrderSub_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.DeliveryPlanQuantity)
                .HasComment("交货计划数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.DeliveryQuantity)
                .HasComment("送货数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Erpid)
                .HasComment("ERPId")
                .HasColumnName("ERPId");
            entity.Property(e => e.InStorageQuantity)
                .HasComment("入库数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_SaleOrderSub_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Line).HasComment("行号");
            entity.Property(e => e.MainId).HasComment("采购订单主表ID");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_SaleOrderSub_MaterialCode");
            entity.Property(e => e.MaterialId).HasComment("物料ID");
            entity.Property(e => e.Money)
                .HasComment("金额")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.PackQuantity)
                .HasComment("包装数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Price)
                .HasComment("单价")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Quantity)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.ReceivedQuantity)
                .HasComment("接收数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_SaleOrderSub_Remark");
            entity.Property(e => e.Status).HasComment("单据状态");
            entity.Property(e => e.TaxRate)
                .HasComment("税率")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.ThisQuantity)
                .HasComment("本次交货数量")
                .HasColumnType("decimal(18, 6)");
        });

        modelBuilder.Entity<WmsSaleSub>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_WMS_Salesub");

            entity.ToTable("WMS_SaleSub", tb => tb.HasComment("送货单子表"));

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.ArrivalBoxsQuantity)
                .HasComment("到货箱数")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.ArrivalQuantity)
                .HasComment("到货数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Asnnumber)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_SaleSub_MaterialCode1")
                .HasColumnName("ASNNumber");
            entity.Property(e => e.BoxsQuantity)
                .HasComment("交货箱数")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_Salesub_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.FirstFlag).HasComment("是否首次交付,0否,1是");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_Salesub_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.MainId).HasComment("发货单主表ID");
            entity.Property(e => e.MaterialCode)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_SaleSub_MaterialCode");
            entity.Property(e => e.MaterialId).HasComment("物料ID");
            entity.Property(e => e.MinQuantity)
                .HasComment("最小包装")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.PackInfo)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasComment("包装方式")
                .HasDefaultValue("", "DF_WMS_Salesub_PackInfo");
            entity.Property(e => e.PurchaseOrderMainId).HasComment("订单主表ID");
            entity.Property(e => e.PurchaseOrderNumber)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_SaleSub_MaterialCode2");
            entity.Property(e => e.PurchaseOrderSubId).HasComment("订单子表ID");
            entity.Property(e => e.Quantity)
                .HasComment("交货数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_Salesub_Remark");
            entity.Property(e => e.ReturnBoxsQuantity)
                .HasComment("退库箱数")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.ReturnQuantity)
                .HasComment("到货数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.SourceOrderId).HasComment("源单主表ID");
            entity.Property(e => e.Status).HasComment("单据状态");
        });

        modelBuilder.Entity<WmsSaleSubActual>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("WMS_SaleSubActual");

            entity.Property(e => e.ArrivalBoxsQuantity)
                .HasComment("到货箱数")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.ArrivalQuantity)
                .HasComment("到货数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Barcode)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasComment("物料条码");
            entity.Property(e => e.BatchNum)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("批次");
            entity.Property(e => e.BoxsQuantity)
                .HasComment("交货箱数")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_SaleSubActual_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.CustomerCode)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_SaleSubActual_CustomerC");
            entity.Property(e => e.Id).HasComment("主键");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_SaleSubActual_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Level).HasComment("条码层级");
            entity.Property(e => e.MainId).HasComment("收获单Id");
            entity.Property(e => e.MaterialId).HasComment("物料id");
            entity.Property(e => e.MinPackage)
                .HasComment("包装量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Quantity)
                .HasComment("交货数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_SaleSubActual_Remark");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.SubId).HasComment("收货单子表ID");
            entity.Property(e => e.Template)
                .HasMaxLength(150)
                .HasComment("打印模板")
                .HasDefaultValue("", "DF_WMS_SaleSubActual_Template");
            entity.Property(e => e.WareHouseId).HasComment("仓库");
        });

        modelBuilder.Entity<WmsSaleTransferMain>(entity =>
        {
            entity.ToTable("WMS_SaleTransferMain");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BillCode)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_SaleTransferMain_BillCode");
            entity.Property(e => e.BillDate)
                .HasComment("单据日期")
                .HasDefaultValueSql("(getdate())", "DF_WMS_SaleTransferMain_BillDate");
            entity.Property(e => e.BillTypeId).HasComment("单据类型");
            entity.Property(e => e.CreateDate)
                .HasComment("创建日期")
                .HasDefaultValueSql("(getdate())", "DF_WMS_SaleTransferMain_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.DeptId).HasComment("部门");
            entity.Property(e => e.InWareHouseId).HasComment("入库仓库");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后更新时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_SaleTransferMain_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后更新人");
            entity.Property(e => e.OutWareHouseId).HasComment("出库仓库");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_SaleTransferMain_Remark");
            entity.Property(e => e.SourceType).HasComment("来源类型（0：后台，1：app）");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.SyncNo)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_SaleTransferMain_SyncNo");
            entity.Property(e => e.SyncRemark).HasDefaultValue("", "DF_WMS_SaleTransferMain_SyncRemark");
            entity.Property(e => e.Type).HasComment("类型（0 一步法 1 两步法）");
        });

        modelBuilder.Entity<WmsSaleTransferSub>(entity =>
        {
            entity.ToTable("WMS_SaleTransferSub");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ActualBoxsQuantity)
                .HasComment("实际箱数")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.ActualQuantity)
                .HasComment("实际数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_SaleTransferSub_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后更新时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_SaleTransferSub_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后更新人");
            entity.Property(e => e.MaterialId).HasComment("物料ID");
            entity.Property(e => e.Quantity)
                .HasComment("需求数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.ReceivedBoxsQuantity)
                .HasComment("接收箱数")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.ReceivedQuantity)
                .HasComment("接收数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_SaleTransferSub_Remark");
            entity.Property(e => e.SourceMainId).HasComment("源单主表ID");
            entity.Property(e => e.SourceSubId).HasComment("源单子表Id");
            entity.Property(e => e.SourceTypeId).HasComment("源单类型");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.Stituteline).HasComment("替代料行");
        });

        modelBuilder.Entity<WmsSaleTransferSubActual>(entity =>
        {
            entity.ToTable("WMS_SaleTransferSubActual");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasComment("主键");
            entity.Property(e => e.ActualQuantity)
                .HasComment("实际数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Barcode)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasComment("物料条码");
            entity.Property(e => e.BatchNum)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("批次");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_SaleTransferSubActual_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_SaleTransferSubActual_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Level).HasComment("条码层级");
            entity.Property(e => e.MainId).HasComment("收获单Id");
            entity.Property(e => e.MaterialId).HasComment("物料id");
            entity.Property(e => e.MinPackage)
                .HasComment("包装量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Quantity)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.ReceivedQuantity)
                .HasComment("接收数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.SubId).HasComment("收货单子表ID");
            entity.Property(e => e.SupplierId).HasComment("供应商ID");
            entity.Property(e => e.Template)
                .HasMaxLength(150)
                .HasComment("打印模板")
                .HasDefaultValue("", "DF_WMS_SaleTransferSubActual_Template");
            entity.Property(e => e.WareHouseId).HasComment("仓库");
        });

        modelBuilder.Entity<WmsSparePartsInOutMain>(entity =>
        {
            entity.HasKey(e => e.InOutMainId);

            entity.ToTable("WMS_SparePartsInOutMain");

            entity.Property(e => e.InOutMainId).ValueGeneratedNever();
            entity.Property(e => e.BillCode)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.BillNum)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Checker)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CloseMan)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Harea)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HArea");
            entity.Property(e => e.Hcheck1)
                .HasDefaultValue(false, "DF_WMS_SparePartsInOutMain_HCheck1")
                .HasColumnName("HCheck1");
            entity.Property(e => e.Hcheck10)
                .HasDefaultValue(false, "DF_WMS_SparePartsInOutMain_HCheck10")
                .HasColumnName("HCheck10");
            entity.Property(e => e.Hcheck11)
                .HasDefaultValue(false, "DF_WMS_SparePartsInOutMain_HCheck11")
                .HasColumnName("HCheck11");
            entity.Property(e => e.Hcheck12)
                .HasDefaultValue(false, "DF_WMS_SparePartsInOutMain_HCheck12")
                .HasColumnName("HCheck12");
            entity.Property(e => e.Hcheck13)
                .HasDefaultValue(false, "DF_WMS_SparePartsInOutMain_HCheck13")
                .HasColumnName("HCheck13");
            entity.Property(e => e.Hcheck14)
                .HasDefaultValue(false, "DF_WMS_SparePartsInOutMain_HCheck14")
                .HasColumnName("HCheck14");
            entity.Property(e => e.Hcheck15)
                .HasDefaultValue(false, "DF_WMS_SparePartsInOutMain_HCheck15")
                .HasColumnName("HCheck15");
            entity.Property(e => e.Hcheck16)
                .HasDefaultValue(false, "DF_WMS_SparePartsInOutMain_HCheck16")
                .HasColumnName("HCheck16");
            entity.Property(e => e.Hcheck17)
                .HasDefaultValue(false, "DF_WMS_SparePartsInOutMain_HCheck17")
                .HasColumnName("HCheck17");
            entity.Property(e => e.Hcheck18)
                .HasDefaultValue(false, "DF_WMS_SparePartsInOutMain_HCheck18")
                .HasColumnName("HCheck18");
            entity.Property(e => e.Hcheck19)
                .HasDefaultValue(false, "DF_WMS_SparePartsInOutMain_HCheck19")
                .HasColumnName("HCheck19");
            entity.Property(e => e.Hcheck2)
                .HasDefaultValue(false, "DF_WMS_SparePartsInOutMain_HCheck2")
                .HasColumnName("HCheck2");
            entity.Property(e => e.Hcheck20)
                .HasDefaultValue(false, "DF_WMS_SparePartsInOutMain_HCheck20")
                .HasColumnName("HCheck20");
            entity.Property(e => e.Hcheck21)
                .HasDefaultValue(false, "DF_WMS_SparePartsInOutMain_HCheck21")
                .HasColumnName("HCheck21");
            entity.Property(e => e.Hcheck22)
                .HasDefaultValue(false, "DF_WMS_SparePartsInOutMain_HCheck22")
                .HasColumnName("HCheck22");
            entity.Property(e => e.Hcheck23)
                .HasDefaultValue(false, "DF_WMS_SparePartsInOutMain_HCheck23")
                .HasColumnName("HCheck23");
            entity.Property(e => e.Hcheck24)
                .HasDefaultValue(false, "DF_WMS_SparePartsInOutMain_HCheck24")
                .HasColumnName("HCheck24");
            entity.Property(e => e.Hcheck25)
                .HasDefaultValue(false, "DF_WMS_SparePartsInOutMain_HCheck25")
                .HasColumnName("HCheck25");
            entity.Property(e => e.Hcheck26)
                .HasDefaultValue(false, "DF_WMS_SparePartsInOutMain_HCheck26")
                .HasColumnName("HCheck26");
            entity.Property(e => e.Hcheck27)
                .HasDefaultValue(false, "DF_WMS_SparePartsInOutMain_HCheck27")
                .HasColumnName("HCheck27");
            entity.Property(e => e.Hcheck28)
                .HasDefaultValue(false, "DF_WMS_SparePartsInOutMain_HCheck28")
                .HasColumnName("HCheck28");
            entity.Property(e => e.Hcheck29)
                .HasDefaultValue(false, "DF_WMS_SparePartsInOutMain_HCheck29")
                .HasColumnName("HCheck29");
            entity.Property(e => e.Hcheck3)
                .HasDefaultValue(false, "DF_WMS_SparePartsInOutMain_HCheck3")
                .HasColumnName("HCheck3");
            entity.Property(e => e.Hcheck30)
                .HasDefaultValue(false, "DF_WMS_SparePartsInOutMain_HCheck30")
                .HasColumnName("HCheck30");
            entity.Property(e => e.Hcheck31)
                .HasDefaultValue(false, "DF_WMS_SparePartsInOutMain_HCheck31")
                .HasColumnName("HCheck31");
            entity.Property(e => e.Hcheck4)
                .HasDefaultValue(false, "DF_WMS_SparePartsInOutMain_HCheck4")
                .HasColumnName("HCheck4");
            entity.Property(e => e.Hcheck5)
                .HasDefaultValue(false, "DF_WMS_SparePartsInOutMain_HCheck5")
                .HasColumnName("HCheck5");
            entity.Property(e => e.Hcheck6)
                .HasDefaultValue(false, "DF_WMS_SparePartsInOutMain_HCheck6")
                .HasColumnName("HCheck6");
            entity.Property(e => e.Hcheck7)
                .HasDefaultValue(false, "DF_WMS_SparePartsInOutMain_HCheck7")
                .HasColumnName("HCheck7");
            entity.Property(e => e.Hcheck8)
                .HasDefaultValue(false, "DF_WMS_SparePartsInOutMain_HCheck8")
                .HasColumnName("HCheck8");
            entity.Property(e => e.Hcheck9)
                .HasDefaultValue(false, "DF_WMS_SparePartsInOutMain_HCheck9")
                .HasColumnName("HCheck9");
            entity.Property(e => e.Hcollect)
                .HasMaxLength(110)
                .IsFixedLength()
                .HasColumnName("HCollect");
            entity.Property(e => e.HcollectDate)
                .HasColumnType("datetime")
                .HasColumnName("HCollectDate");
            entity.Property(e => e.Hdz)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("HDZ");
            entity.Property(e => e.HfacilityId).HasColumnName("HFacilityID");
            entity.Property(e => e.HimpactDate)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HImpactDate");
            entity.Property(e => e.Hinspection)
                .HasDefaultValue(false, "DF_WMS_SparePartsInOutMain_HInspection")
                .HasColumnName("HInspection");
            entity.Property(e => e.HinterId)
                .ValueGeneratedOnAdd()
                .HasColumnName("HInterID");
            entity.Property(e => e.Hjs).HasColumnName("HJS");
            entity.Property(e => e.HmaintenanceResults)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("HMaintenanceResults");
            entity.Property(e => e.Hmjid).HasColumnName("HMJID");
            entity.Property(e => e.Hmjke)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("HMJKE");
            entity.Property(e => e.HnumberOf).HasColumnName("HNumberOf");
            entity.Property(e => e.Hoperation)
                .HasMaxLength(110)
                .IsFixedLength()
                .HasColumnName("HOperation");
            entity.Property(e => e.HoperationDate)
                .HasColumnType("datetime")
                .HasColumnName("HOperationDate");
            entity.Property(e => e.Hoperator)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HOperator");
            entity.Property(e => e.Hopinion)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("HOpinion");
            entity.Property(e => e.HotherArea)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HOtherArea");
            entity.Property(e => e.HotherType)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HOtherType");
            entity.Property(e => e.HpositionId).HasColumnName("HPositionID");
            entity.Property(e => e.HqualityInspection)
                .HasMaxLength(110)
                .IsFixedLength()
                .HasColumnName("HQualityInspection");
            entity.Property(e => e.HqualityInspectionDate)
                .HasColumnType("datetime")
                .HasColumnName("HQualityInspectionDate");
            entity.Property(e => e.HreasontypeDate)
                .HasColumnType("datetime")
                .HasColumnName("HReasontypeDate");
            entity.Property(e => e.HreasontypeId)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("HReasontypeID");
            entity.Property(e => e.Hrecipients)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HRecipients");
            entity.Property(e => e.Hremark)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HRemark");
            entity.Property(e => e.Hstate).HasColumnName("HState");
            entity.Property(e => e.Hsupplier)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("HSupplier");
            entity.Property(e => e.HsystemTest).HasColumnName("HSystemTest");
            entity.Property(e => e.HtestRun)
                .HasDefaultValue(false, "DF_WMS_SparePartsInOutMain_HTestRun")
                .HasColumnName("HTestRun");
            entity.Property(e => e.HthePart)
                .HasMaxLength(110)
                .IsFixedLength()
                .HasColumnName("HThePart");
            entity.Property(e => e.HthePartDate)
                .HasColumnType("datetime")
                .HasColumnName("HThePartDate");
            entity.Property(e => e.HtheReasonThat)
                .HasMaxLength(110)
                .IsUnicode(false)
                .HasColumnName("HTheReasonThat");
            entity.Property(e => e.Htype)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HType");
            entity.Property(e => e.Maker)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<WmsSparePartsInOutSub>(entity =>
        {
            entity.HasKey(e => new { e.InOutMainId, e.InOutSubId });

            entity.ToTable("WMS_SparePartsInOutSub");

            entity.Property(e => e.HmareaId).HasColumnName("HMAreaID");
            entity.Property(e => e.Hmoney)
                .HasColumnType("money")
                .HasColumnName("HMoney");
            entity.Property(e => e.Hprice)
                .HasColumnType("money")
                .HasColumnName("HPrice");
            entity.Property(e => e.Hquantity).HasColumnName("HQuantity");
            entity.Property(e => e.Hremark)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HRemark");
            entity.Property(e => e.HsparePartsId).HasColumnName("HSparePartsID");
            entity.Property(e => e.HwhId).HasColumnName("HWhID");
            entity.Property(e => e.SourceBillMainId).HasColumnName("SourceBillMainID");
            entity.Property(e => e.SourceBillNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SourceBillSubId).HasColumnName("SourceBillSubID");
            entity.Property(e => e.SourceBillType)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.SourceBillTypeTitle)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<WmsSpecifySynchronization>(entity =>
        {
            entity.ToTable("WMS_SpecifySynchronization");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BillCode)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_SpecifySynchronization_BillCode");
            entity.Property(e => e.BillTypeId).HasComment("单据类型");
            entity.Property(e => e.CreateDate)
                .HasComment("创建日期")
                .HasDefaultValueSql("(getdate())", "DF_WMS_SpecifySynchronization_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后更新时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_SpecifySynchronization_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后更新人");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_SpecifySynchronization_Remark");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.SyncNo)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_SpecifySynchronization_SyncNo");
            entity.Property(e => e.SyncRemark).HasDefaultValue("", "DF_WMS_SpecifySynchronization_SyncRemark");
        });

        modelBuilder.Entity<WmsTransferOrderMain>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_TransferOrderMain");

            entity.ToTable("WMS_TransferOrderMain");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.AttachmentFile).HasDefaultValue("", "DF_WMS_TransferOrderMain_AttachmentFile");
            entity.Property(e => e.BillCode)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_TransferOrderMain_BillCode");
            entity.Property(e => e.BillDate)
                .HasComment("单据日期")
                .HasDefaultValueSql("(getdate())", "DF_WMS_TransferOrderMain_BillDate");
            entity.Property(e => e.BillTypeId).HasComment("单据类型");
            entity.Property(e => e.ClkareaId)
                .HasComment("出料口")
                .HasDefaultValueSql("('')", "DF_WMS_TransferOrderMain_CLKAreaID")
                .HasColumnName("CLKAreaID");
            entity.Property(e => e.CollectingQuantity)
                .HasComment("领用套数")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.CreateDate)
                .HasComment("创建日期")
                .HasDefaultValueSql("(getdate())", "DF_WMS_TransferOrderMain_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.DeptId).HasComment("部门");
            entity.Property(e => e.FirstBatchFlag).HasComment("是否先进先出");
            entity.Property(e => e.InWareHouseId).HasComment("入库仓库");
            entity.Property(e => e.IsFrontShipping)
                .HasDefaultValue(true)
                .HasComment("前后出货标识：1-前出货，0-后出货");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后更新时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_TransferOrderMain_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后更新人");
            entity.Property(e => e.NextProductionMaterialId).HasComment("成品ID");
            entity.Property(e => e.NextProductionOrderMainId).HasComment("生产订单子表ID");
            entity.Property(e => e.NextProductionOrderSubId).HasComment("生产订单主表Id");
            entity.Property(e => e.OutWareHouseId).HasComment("出库仓库");
            entity.Property(e => e.ProductionMaterialId).HasComment("成品ID");
            entity.Property(e => e.ProductionOrderMainId).HasComment("生产订单子表ID");
            entity.Property(e => e.ProductionOrderSubId).HasComment("生产订单主表Id");
            entity.Property(e => e.ProjectId).HasComment("项目ID");
            entity.Property(e => e.ReasonId).HasComment("领用类型");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_TransferOrderMain_Remark");
            entity.Property(e => e.SourceType).HasComment("来源类型（0：后台，1：app）");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.SupernovaCheck).HasComment("是否允许超发");
            entity.Property(e => e.SyncNo)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_TransferOrderMain_SyncNo");
            entity.Property(e => e.SyncRemark).HasDefaultValue("", "DF_WMS_TransferOrderMain_SyncRemark");
            entity.Property(e => e.Type).HasComment("类型（0 一步法 1 两步法）");
        });

        modelBuilder.Entity<WmsTransferOrderResult>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("WMS_TransferOrderResult");

            entity.Property(e => e.ActualQuantity).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.BillCode).HasMaxLength(150);
            entity.Property(e => e.BillDate).HasColumnType("datetime");
            entity.Property(e => e.CollectingQuantity).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.CreateUserAccount).HasMaxLength(50);
            entity.Property(e => e.CreateUserName).HasMaxLength(50);
            entity.Property(e => e.DeptName).HasMaxLength(50);
            entity.Property(e => e.InWareHouseName).HasMaxLength(50);
            entity.Property(e => e.LastUpdateDate).HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserAccount).HasMaxLength(50);
            entity.Property(e => e.LastUpdateUserName).HasMaxLength(50);
            entity.Property(e => e.MaterialCode).HasMaxLength(50);
            entity.Property(e => e.MaterialModel).HasMaxLength(150);
            entity.Property(e => e.MaterialName).HasMaxLength(150);
            entity.Property(e => e.MaterialVersion).HasMaxLength(150);
            entity.Property(e => e.NextProductionBillCode).HasMaxLength(150);
            entity.Property(e => e.NextProductionMaterialCode).HasMaxLength(50);
            entity.Property(e => e.NextProductionMaterialDrawingNo).HasMaxLength(150);
            entity.Property(e => e.NextProductionMaterialModel).HasMaxLength(150);
            entity.Property(e => e.NextProductionMaterialName).HasMaxLength(150);
            entity.Property(e => e.NextProductionMaterialSpecs).HasMaxLength(150);
            entity.Property(e => e.NextProductionMaterialVersion).HasMaxLength(150);
            entity.Property(e => e.OutWareHouseName).HasMaxLength(50);
            entity.Property(e => e.ProductionBillCode).HasMaxLength(150);
            entity.Property(e => e.ProductionMaterialCode).HasMaxLength(50);
            entity.Property(e => e.ProductionMaterialDrawingNo).HasMaxLength(150);
            entity.Property(e => e.ProductionMaterialModel).HasMaxLength(150);
            entity.Property(e => e.ProductionMaterialName).HasMaxLength(150);
            entity.Property(e => e.ProductionMaterialSpecs).HasMaxLength(150);
            entity.Property(e => e.ProductionMaterialVersion).HasMaxLength(150);
            entity.Property(e => e.Quantity).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.ReasonName).HasMaxLength(50);
            entity.Property(e => e.Remark).HasMaxLength(150);
            entity.Property(e => e.SyncNo).HasMaxLength(150);
            entity.Property(e => e.SyncStatus1).HasMaxLength(4);
            entity.Property(e => e.UnitName).HasMaxLength(50);
        });

        modelBuilder.Entity<WmsTransferOrderSub>(entity =>
        {
            entity.ToTable("WMS_TransferOrderSub");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ActualBoxsQuantity)
                .HasComment("实际箱数")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.ActualQuantity)
                .HasComment("实际数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.AllocatedQuantity)
                .HasComment("需求数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Batch)
                .HasMaxLength(500)
                .HasDefaultValue("")
                .HasComment("批次");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_TransferOrderSub_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后更新时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_TransferOrderSub_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后更新人");
            entity.Property(e => e.LotNumber)
                .HasMaxLength(500)
                .HasDefaultValue("")
                .HasComment("缸号");
            entity.Property(e => e.MaterialId).HasComment("物料ID");
            entity.Property(e => e.Quantity)
                .HasComment("需求数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.ReceivedBoxsQuantity)
                .HasComment("接收箱数")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.ReceivedQuantity)
                .HasComment("接收数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasComment("备注")
                .HasDefaultValue("", "DF_WMS_TransferOrderSub_Remark");
            entity.Property(e => e.SourceMainId).HasComment("源单主表ID");
            entity.Property(e => e.SourceSubId).HasComment("源单子表Id");
            entity.Property(e => e.SourceTypeId).HasComment("源单类型");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.Stituteline).HasComment("替代料行");
        });

        modelBuilder.Entity<WmsTransferOrderSubActual>(entity =>
        {
            entity.ToTable("WMS_TransferOrderSubActual");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasComment("主键");
            entity.Property(e => e.ActualQuantity)
                .HasComment("实际数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Barcode)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasComment("物料条码");
            entity.Property(e => e.BatchNum)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("批次");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_TransferOrderSubActual_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_TransferOrderSubActual_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Level).HasComment("条码层级");
            entity.Property(e => e.LotNumber)
                .HasMaxLength(500)
                .HasDefaultValue("")
                .HasComment("缸号");
            entity.Property(e => e.MainId).HasComment("收获单Id");
            entity.Property(e => e.MaterialId).HasComment("物料id");
            entity.Property(e => e.MinPackage)
                .HasComment("包装量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Quantity)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.ReceivedQuantity)
                .HasComment("接收数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_TransferOrderSubActual_Remark");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.SubId).HasComment("收货单子表ID");
            entity.Property(e => e.SupplierId).HasComment("供应商ID");
            entity.Property(e => e.Template)
                .HasMaxLength(150)
                .HasComment("打印模板")
                .HasDefaultValue("", "DF_WMS_TransferOrderSubActual_Template");
            entity.Property(e => e.WareHouseId).HasComment("仓库");
        });

        modelBuilder.Entity<WmsTransferOrderSubActualLkbarCode>(entity =>
        {
            entity.ToTable("WMS_TransferOrderSubActual_LKBarCode");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasComment("主键");
            entity.Property(e => e.ActualQuantity)
                .HasComment("实际数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Barcode)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasComment("物料条码");
            entity.Property(e => e.BatchNum)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasComment("批次");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_TransferOrderSubActual_LKBarCode_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_TransferOrderSubActual_LKBarCode_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Level).HasComment("条码层级");
            entity.Property(e => e.MainId).HasComment("收获单Id");
            entity.Property(e => e.MaterialId).HasComment("物料id");
            entity.Property(e => e.MinPackage)
                .HasComment("包装量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Quantity)
                .HasComment("数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.ReceivedQuantity)
                .HasComment("接收数量")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_TransferOrderSubActual_LKBarCode_Remark");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.SubId).HasComment("收货单子表ID");
            entity.Property(e => e.SupplierId).HasComment("供应商ID");
            entity.Property(e => e.Template)
                .HasMaxLength(150)
                .HasComment("打印模板")
                .HasDefaultValue("", "DF_WMS_TransferOrderSubActual_LKBarCode_Template");
            entity.Property(e => e.WareHouseId).HasComment("仓库");
        });

        modelBuilder.Entity<WmsTransferOtherBillOutBound>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__WMS_Tran__3214EC077A00A69B");

            entity.ToTable("WMS_TransferOtherBillOutBound");

            entity.Property(e => e.Id).HasComment("ID");
            entity.Property(e => e.BeginPoint)
                .HasMaxLength(50)
                .HasDefaultValue("")
                .HasComment("起始位置");
            entity.Property(e => e.BillId)
                .HasComment("出库单ID")
                .HasColumnName("BIllId");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())")
                .HasComment("创建时间")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人ID");
            entity.Property(e => e.EndPoint)
                .HasMaxLength(50)
                .HasDefaultValue("")
                .HasComment("结束位置");
            entity.Property(e => e.LastUpdateDate)
                .HasDefaultValueSql("(getdate())")
                .HasComment("最后修改时间")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Remark)
                .HasMaxLength(500)
                .HasDefaultValue("");
            entity.Property(e => e.Result)
                .HasMaxLength(50)
                .HasDefaultValue("")
                .HasComment("执行结果(1.正常完成,2.手动完成,3.取消执行,4.未启动,5.执行中,6.出错)");
            entity.Property(e => e.Status).HasComment("停用标记(0启用,1停用)");
            entity.Property(e => e.TaskId)
                .HasMaxLength(50)
                .HasDefaultValue("")
                .HasComment("任务Id");
            entity.Property(e => e.TpbarCode)
                .HasMaxLength(50)
                .HasDefaultValue("")
                .HasComment("托盘码")
                .HasColumnName("TPBarCode");
            entity.Property(e => e.WareHouseCode)
                .HasMaxLength(50)
                .HasDefaultValue("")
                .HasComment("仓库编码");
        });

        modelBuilder.Entity<WmsU9buckleMain>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("WMS_U9BuckleMain");

            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_U9BuckleMain_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.ErpId).HasComment("优先号");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_U9BuckleMain_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_U9BuckleMain_Remark");
            entity.Property(e => e.SourceBillCode)
                .HasMaxLength(150)
                .HasComment("客户")
                .HasDefaultValue("", "DF_Table_1_CustomerId");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.Type).HasComment("产线");
            entity.Property(e => e.U9billCode)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasComment("条码")
                .HasDefaultValue("", "DF_Table_1_BarCode_1")
                .HasColumnName("U9BillCode");
            entity.Property(e => e.U9billDate)
                .HasComment("供应商ID")
                .HasDefaultValueSql("(getdate())", "DF_Table_1_SupplierId")
                .HasColumnType("datetime")
                .HasColumnName("U9BillDate");
        });

        modelBuilder.Entity<WmsU9buckleSub>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("WMS_U9BuckleSub");

            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_U9BuckleSub_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.ErpId).HasComment("优先号");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_U9BuckleSub_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.MainId).HasComment("条码");
            entity.Property(e => e.Quantity)
                .HasComment("客户")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_U9BuckleSub_Remark");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.WareHouseId).HasComment("供应商ID");
        });

        modelBuilder.Entity<WmsU9buckleSubActual>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("WMS_U9BuckleSubActual");

            entity.Property(e => e.BatchNum)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_U9BuckleSubActual_BatchNum");
            entity.Property(e => e.CreateDate)
                .HasComment("创建时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_U9BuckleSubActual_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.CreateUserId).HasComment("创建人");
            entity.Property(e => e.LastUpdateDate)
                .HasComment("最后修改时间")
                .HasDefaultValueSql("(getdate())", "DF_WMS_U9BuckleSubActual_LastUpdateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdateUserId).HasComment("最后修改人ID");
            entity.Property(e => e.MainId).HasComment("条码");
            entity.Property(e => e.Quantity)
                .HasComment("客户")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Remark)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_U9BuckleSubActual_Remark");
            entity.Property(e => e.Stage)
                .HasMaxLength(150)
                .HasDefaultValue("", "DF_WMS_U9BuckleSubActual_Stage");
            entity.Property(e => e.Status).HasComment("状态");
            entity.Property(e => e.WareHouseId).HasComment("供应商ID");
        });

        modelBuilder.Entity<XtUserLoginHistory>(entity =>
        {
            entity.HasKey(e => e.HInterid);

            entity.ToTable("xt_UserLoginHistory");

            entity.Property(e => e.HInterid).HasColumnName("hInterid");
            entity.Property(e => e.HBeginTime)
                .HasDefaultValueSql("(getdate())", "DF__xt_UserLo__hDate__1471E42F")
                .HasColumnType("datetime")
                .HasColumnName("hBeginTime");
            entity.Property(e => e.HEndTime)
                .HasColumnType("datetime")
                .HasColumnName("hEndTime");
            entity.Property(e => e.HResourceId).HasColumnName("hResourceID");
            entity.Property(e => e.HUserId)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("hUserID");
            entity.Property(e => e.HpositionId).HasColumnName("HPositionID");
        });

        modelBuilder.Entity<ZkcardInterface>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ZKCard_Interface");

            entity.Property(e => e.HinterId)
                .ValueGeneratedOnAdd()
                .HasColumnName("HInterID");
            entity.Property(e => e.Hname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HName");
            entity.Property(e => e.Hno)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("HNo");
            entity.Property(e => e.IccardId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ICCardID");
        });
        modelBuilder.HasSequence("CountBy1");
        modelBuilder.HasSequence("CountByNum").StartsAt(10000L);
        modelBuilder.HasSequence("SequenceID");

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
