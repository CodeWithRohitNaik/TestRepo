using Boeing.DRWF.App.Helpers;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Optimization;
using System.Web.Routing;
using WebGrease.Css.Extensions;

namespace Boeing.DRWF.App {

	[ExcludeFromCodeCoverage]
	public class BundleConfig {

		/// <summary>
		/// </summary>
		private const string KendoVersion = "2022.2.802";

		private static readonly string IsDebug = HttpContext.Current.IsDebuggingEnabled ? string.Empty : ".min";

		/// <summary>
		/// </summary>
		private static readonly Dictionary<string, string[]> ScriptsDict = new Dictionary<string, string[]> {
			["~/bundles/Scripts/baseLayout"] = new[]{
				"~/Scripts/jquery-{version}" + IsDebug + ".js",
				$"~/Scripts/bootstrap.bundle{IsDebug}.js",
				$"~/Scripts/jquery.overlayScrollbars{IsDebug}.js",
				$"~/Scripts/adminlte{IsDebug}.js",
				//$"~/Scripts/jquery-ui-1.13.0{IsDebug}.js",
				$"~/Scripts/jquery.validate{IsDebug}.js",
				$"~/Scripts/jquery.validate.unobtrusive{IsDebug}.js",
				"~/Scripts/jquery.expandable.js", // use for textarea auto expand (work item # 47040)
				$"~/Scripts/kendo/{KendoVersion}/jszip.min.js", //necessary prerequisite for widgets to support the Excel export feature as well as the import of Excel files in the Kendo UI Spreadsheet.
				$"~/Scripts/kendo/{KendoVersion}/kendo.all{IsDebug}.js",
				$"~/Scripts/kendo/{KendoVersion}/kendo.aspnetmvc{IsDebug}.js",
				$"~/Scripts/kendo/{KendoVersion}/cultures/kendo.culture.en{IsDebug}.js",
				"~/Scripts/moment.min.js",
				"~/Scripts/common.js",
				"~/Scripts/common.kendo.grid.js"
			},
			["~/bundles/AircraftRecovery/Edit"] = new[]{
				"~/Scripts/model/AircraftRecovery.js",
				"~/Scripts/model/Party.js",
				"~/Scripts/model/CmtReference.js",
				"~/Scripts/AircraftRecovery/ReferenceGrid.js",
				"~/Scripts/AircraftRecovery/Edit.js"
			},
			["~/bundles/AircraftRecovery/View"] = new[]{
				"~/Scripts/model/AircraftRecovery.js",
				"~/Scripts/model/CmtReference.js",
				"~/Scripts/AircraftRecovery/ReferenceGrid.js",
				"~/Scripts/AircraftRecovery/View.js"
			},
			["~/bundles/AircraftRecovery/Index"] = new[]{
				"~/Scripts/model/AircraftRecovery.js",
				"~/Scripts/AircraftRecovery/Grid.js",
				"~/Scripts/AircraftRecovery/Index.js"
			},
			["~/bundles/Areas/ActionSummary"] = new[]{
				"~/Scripts/model/Upload.js",
				"~/Areas/ActionSummary/Scripts/UploadGrid.js",
				"~/Areas/ActionSummary/Scripts/Edit.js"
			},
			["~/bundles/Areas/AssetManagerConcur"] = new[]{
				"~/Scripts/model/Upload.js",
				"~/Areas/AssetManagerConcur/Scripts/UploadGrid.js",
				"~/Areas/AssetManagerConcur/Scripts/Edit.js"
			},
			["~/bundles/Areas/AdminChange"] = new[]{
				"~/Scripts/model/FinalDispositionTask.js",
				"~/Scripts/model/PartTask.js",
				"~/Scripts/model/RecCorrActionTask.js",
				"~/Scripts/model/RefAddInfoTask.js",
				"~/Scripts/model/RootCauseFindingTask.js",
				"~/Scripts/model/ShipToTask.js",
				"~/Scripts/model/StatementOfWorkDetailTask.js",
				"~/Scripts/model/StatementOfWorkTask.js",
				"~/Scripts/FinalDispositionTask/Grid.js",
				"~/Scripts/PartTask/Grid.js",
				"~/Scripts/RecCorrActionTask/Grid.js",
				"~/Scripts/RefAddInfoTask/Grid.js",
				"~/Scripts/RootCauseFindingTask/Grid.js",
				"~/Scripts/ShipToTask/Grid.js",
				"~/Scripts/StatementOfWorkTask/Grid.js",
				"~/Areas/AdminChange/Scripts/UncombinedGrid.js",
				"~/Areas/AdminChange/Scripts/Edit.js"
			},
			["~/bundles/Areas/Administration/Action/Edit"] = new[]{
				"~/Scripts/model/Criterion.js",
				"~/Areas/Administration/Scripts/Criterion/Grid.js",
				"~/Areas/Administration/Scripts/Action/Edit.js"
			},
			["~/bundles/Areas/Administration/BaseLookup/Index"] = new[]{
				"~/Scripts/model/BaseLookup.js",
				"~/Areas/Administration/Scripts/BaseLookup/Grid.js",
				"~/Areas/Administration/Scripts/BaseLookup/Index.js"
			},
			["~/bundles/Areas/Administration/DeptLookup/Index"] = new[]{
				"~/Scripts/model/DeptLookup.js",
				"~/Areas/Administration/Scripts/DeptLookup/Grid.js",
				"~/Areas/Administration/Scripts/DeptLookup/Index.js"
			},
			["~/bundles/Areas/Administration/DodAac/Index"] = new[]{
				"~/Scripts/model/DodAac.js",
				"~/Areas/Administration/Scripts/DodAac/Grid.js",
				"~/Areas/Administration/Scripts/DodAac/Index.js"
			},
			["~/bundles/Areas/Administration/LifeCycleStep/Index"] = new[]{
				"~/Scripts/model/LifeCycleStep.js",
				"~/Scripts/model/Action.js",
				"~/Scripts/model/Criterion.js",
				"~/Areas/Administration/Scripts/LifeCycleStep/Grid.js",
				"~/Areas/Administration/Scripts/LifeCycleStep/Index.js"
			},
			["~/bundles/Areas/Administration/Lookup/Acronym"] = new[]{
				"~/Scripts/model/Lookup.js",
				"~/Areas/Administration/Scripts/Lookup/CodeGrid.js",
				"~/Areas/Administration/Scripts/Lookup/Acronym.js"
			},
			["~/bundles/Areas/Administration/Lookup/ClosureCode"] = new[]{
				"~/Scripts/model/Lookup.js",
				"~/Areas/Administration/Scripts/Lookup/CodeGrid.js",
				"~/Areas/Administration/Scripts/Lookup/ClosureCode.js"
			},
			["~/bundles/Areas/Administration/Lookup/ExhibitHolding"] = new[]{
				"~/Scripts/model/Lookup.js",
				"~/Areas/Administration/Scripts/Lookup/CodeGrid.js",
				"~/Areas/Administration/Scripts/Lookup/ExhibitHolding.js"
			},
			["~/bundles/Areas/Administration/Lookup/Index"] = new[]{
				"~/Scripts/model/Lookup.js",
				"~/Areas/Administration/Scripts/Lookup/Grid.js",
				"~/Areas/Administration/Scripts/Lookup/Index.js"
			},
			["~/bundles/Areas/Administration/MessageTemplate/Index"] = new[]{
				"~/Scripts/model/MessageTemplate.js",
				"~/Areas/Administration/Scripts/MessageTemplate/Grid.js",
				"~/Areas/Administration/Scripts/MessageTemplate/Index.js"
			},
			["~/bundles/Areas/Administration/Party/Edit"] = new[]{
				"~/Scripts/model/Subscription.js",
				"~/Areas/Administration/Scripts/model/Party.js",
				"~/Areas/Administration/Scripts/model/PartyRole.js",
				"~/Areas/Administration/Scripts/Party/Grid.js",
				"~/Areas/Administration/Scripts/Party/Edit.js"
			},
			["~/bundles/Areas/Administration/Party/Index"] = new[]{
				"~/Areas/Administration/Scripts/model/Party.js",
				"~/Areas/Administration/Scripts/model/PartyReference.js",
				"~/Areas/Administration/Scripts/model/PartyRole.js",
				"~/Areas/Administration/Scripts/Party/Grid.js",
				"~/Areas/Administration/Scripts/Party/Index.js"
			},
			["~/bundles/Areas/Administration/Permission/Index"] = new[]{
				"~/Scripts/model/Permission.js",
				"~/Scripts/model/RolePermission.js",
				"~/Areas/Administration/Scripts/Permission/Grid.js",
				"~/Areas/Administration/Scripts/Permission/Index.js"
			},
			["~/bundles/Areas/Administration/Role/Index"] = new[]{
				"~/Scripts/model/RolePermission.js",
				"~/Scripts/model/UserRole.js",
				"~/Scripts/model/Role.js",
				"~/Areas/Administration/Scripts/Role/Grid.js",
				"~/Areas/Administration/Scripts/Role/Index.js"
			},
			["~/bundles/Areas/Administration/ScheduledTask/Index"] = new[]{
				"~/Scripts/model/ScheduledTask.js",
				"~/Scripts/model/ScheduledTaskLog.js",
				"~/Areas/Administration/Scripts/ScheduledTask/Grid.js",
				"~/Areas/Administration/Scripts/ScheduledTask/Index.js"
			},
			["~/bundles/Areas/Administration/Security/Index"] = new[]{
				"~/Scripts/model/Security.js",
				"~/Areas/Administration/Scripts/Security/Grid.js",
				"~/Areas/Administration/Scripts/Security/Index.js"
			},
			["~/bundles/Areas/Administration/StatusCode/Index"] = new[]{
				"~/Scripts/model/StatusCode.js",
				"~/Areas/Administration/Scripts/StatusCode/Grid.js",
				"~/Areas/Administration/Scripts/StatusCode/Index.js"
			},
			["~/bundles/Areas/Administration/User/Edit"] = new[]{
				"~/Scripts/model/Subscription.js",
				"~/Scripts/model/User.js",
				"~/Scripts/Subscription/Grid.js",
				"~/Areas/Administration/Scripts/User/Grid.js",
				"~/Areas/Administration/Scripts/User/Edit.js"
			},
			["~/bundles/Areas/Administration/User/Index"] = new[]{
				"~/Scripts/model/User.js",
				"~/Areas/Administration/Scripts/User/Grid.js",
				"~/Areas/Administration/Scripts/User/Index.js"
			},
			["~/bundles/Areas/Administration/WorksheetTemplate/Index"] = new[]{
				"~/Scripts/model/WorksheetTemplate.js",
				"~/Areas/Administration/Scripts/WorksheetTemplate/Grid.js",
				"~/Areas/Administration/Scripts/WorksheetTemplate/Index.js"
			},
			["~/bundles/Areas/AssignRepairAdmin"] = new[]{
				"~/Areas/AssignRepairAdmin/Scripts/Edit.js"
			},
			["~/bundles/Areas/BaseRor"] = new[]{
				"~/Areas/BaseRor/Scripts/Edit.js"
			},
			["~/bundles/Areas/CogAnalysis"] = new[]{
				"~/Scripts/model/FinalDispositionTask.js",
				"~/Scripts/model/RecCorrActionTask.js",
				"~/Scripts/model/RefAddInfoTask.js",
				"~/Scripts/model/RootCauseFindingTask.js",
				"~/Scripts/model/ShipToTask.js",
				"~/Scripts/model/StatementOfWorkDetailTask.js",
				"~/Scripts/model/StatementOfWorkTask.js",
				"~/Scripts/model/Upload.js",
				"~/Scripts/FinalDispositionTask/Grid.js",
				"~/Scripts/RecCorrActionTask/Grid.js",
				"~/Scripts/RefAddInfoTask/Grid.js",
				"~/Scripts/RootCauseFindingTask/Grid.js",
				"~/Scripts/ShipToTask/Grid.js",
				"~/Scripts/StatementOfWorkTask/Grid.js",
				"~/Areas/CogAnalysis/Scripts/UploadGrid.js",
				"~/Areas/CogAnalysis/Scripts/Edit.js"
			},
			["~/bundles/Areas/CogFixId"] = new[]{
				"~/Areas/CogFixId/Scripts/Edit.js"
			},
			["~/bundles/Areas/CogRorAdmin"] = new[]{
				"~/Scripts/model/Upload.js",
				"~/Areas/CogRorAdmin/Scripts/UploadGrid.js",
				"~/Areas/CogRorAdmin/Scripts/Edit.js"
			},
			["~/bundles/Areas/Combine"] = new[]{
				"~/Areas/Combine/Scripts/Edit.js"
			},
			["~/bundles/Areas/ConfigurationChangeBoardConcur"] = new[]{
				"~/Scripts/model/Upload.js",
				"~/Areas/ConfigurationChangeBoardConcur/Scripts/UploadGrid.js",
				"~/Areas/ConfigurationChangeBoardConcur/Scripts/Edit.js"
			},
			["~/bundles/Areas/TaskUpload"] = new[]{
				"~/Scripts/model/Upload.js",
				"~/Areas/TaskUpload/Scripts/UploadGrid.js",
				"~/Areas/TaskUpload/Scripts/Edit.js"
			},
			["~/bundles/Areas/EstablishCcn"] = new[]{
				"~/Scripts/model/CostChargeNumber.js",
				"~/Areas/EstablishCcn/Scripts/Grid.js",
				"~/Areas/EstablishCcn/Scripts/Edit.js"
			},
			["~/bundles/Areas/ExternalReview"] = new[]{
				"~/Scripts/model/Upload.js",
				"~/Areas/ExternalReview/Scripts/UploadGrid.js",
				"~/Areas/ExternalReview/Scripts/Edit.js"
			},
			["~/bundles/Areas/FailureAnalysisReport"] = new[]{
				"~/Scripts/model/Upload.js",
				"~/Areas/FailureAnalysisReport/Scripts/UploadGrid.js",
				"~/Areas/FailureAnalysisReport/Scripts/Edit.js"
			},
			["~/bundles/Areas/InternalReview"] = new[]{
				"~/Scripts/model/Upload.js",
				"~/Areas/InternalReview/Scripts/UploadGrid.js",
				"~/Areas/InternalReview/Scripts/Edit.js"
			},
			["~/bundles/Areas/HeavyMaintBoard"] = new[]{
				"~/Scripts/model/Upload.js",
				"~/Areas/HeavyMaintBoard/Scripts/UploadGrid.js",
				"~/Areas/HeavyMaintBoard/Scripts/Edit.js"
			},
			["~/bundles/Areas/HighImpactIssue"] = new[]{
				"~/Areas/HighImpactIssue/Scripts/Edit.js"
			},
			["~/bundles/Areas/MipRequirementBoardConcur"] = new[]{
				"~/Scripts/model/Upload.js",
				"~/Areas/MipRequirementBoardConcur/Scripts/UploadGrid.js",
				"~/Areas/MipRequirementBoardConcur/Scripts/Edit.js"
			},
			["~/bundles/Areas/MipRequirementBoardScheduledDate"] = new[]{
				"~/Scripts/model/Upload.js",
				"~/Areas/MipRequirementBoardScheduledDate/Scripts/UploadGrid.js",
				"~/Areas/MipRequirementBoardScheduledDate/Scripts/Edit.js"
			},
			["~/bundles/Areas/PartReceived"] = new[]{
				"~/Areas/PartReceived/Scripts/Edit.js"
			},
			["~/bundles/Areas/PartSent"] = new[]{
				"~/Areas/PartSent/Scripts/Edit.js"
			},
			["~/bundles/Areas/PostAward"] = new[]{
				"~/Areas/PostAward/Scripts/Edit.js"
			},
			["~/bundles/Areas/ProcurementAgent"] = new[]{
				"~/Scripts/model/Upload.js",
				"~/Areas/ProcurementAgent/Scripts/UploadGrid.js",
				"~/Areas/ProcurementAgent/Scripts/Edit.js"
			},
			["~/bundles/Areas/PubChangeRequest"] = new[]{
				"~/Scripts/model/PubChangeRequest.js",
				"~/Areas/PubChangeRequest/Scripts/Edit.js"
			},
			["~/bundles/Areas/PurchaseContract"] = new[]{
				"~/Scripts/model/PurchaseContract.js",
				"~/Areas/PurchaseContract/Scripts/Grid.js",
				"~/Areas/PurchaseContract/Scripts/Edit.js"
			},
			["~/bundles/Areas/RepairReplacementCost"] = new[]{
				"~/Areas/RepairReplacementCost/Scripts/Edit.js"
			},
			["~/bundles/Areas/RequestForQuote"] = new[]{
				"~/Areas/RequestForQuote/Scripts/Edit.js"
			},
			["~/bundles/Areas/Rma"] = new[]{
				"~/Scripts/model/Upload.js",
				"~/Areas/Rma/Scripts/UploadGrid.js",
				"~/Areas/Rma/Scripts/Edit.js"
			},
			["~/bundles/Areas/RootCauseCorrect"] = new[]{
				"~/Scripts/model/Upload.js",
				"~/Areas/RootCauseCorrect/Scripts/UploadGrid.js",
				"~/Areas/RootCauseCorrect/Scripts/Edit.js"
			},
			["~/bundles/Areas/SimpleDrawingChange"] = new[]{
				"~/Scripts/model/SimpleDrawingChangeAddInfo.js",
				"~/Areas/SimpleDrawingChange/Scripts/Grid.js",
				"~/Areas/SimpleDrawingChange/Scripts/Edit.js"
			},
			["~/bundles/Areas/SummaryTotal"] = new[]{
				"~/Areas/SummaryTotal/Scripts/Edit.js"
			},
			["~/bundles/Areas/TechCoordMemo"] = new[]{
				"~/Scripts/model/Upload.js",
				"~/Areas/TechCoordMemo/Scripts/UploadGrid.js",
				"~/Areas/TechCoordMemo/Scripts/Edit.js"
			},
			["~/bundles/Areas/TimeCompTechOrder"] = new[]{
				"~/Scripts/model/TimeCompTechOrder.js",
				"~/Areas/TimeCompTechOrder/Scripts/Grid.js",
				"~/Areas/TimeCompTechOrder/Scripts/Edit.js"
			},
			["~/bundles/Areas/TechPub"] = new[]{
				"~/Scripts/model/TechPubAddInfo.js",
				"~/Areas/TechPub/Scripts/Grid.js",
				"~/Areas/TechPub/Scripts/Edit.js"
			},
			["~/bundles/Areas/TechPub16"] = new[]{
				"~/Scripts/model/TechPubAddInfo16.js",
				"~/Areas/TechPub16/Scripts/Grid.js",
				"~/Areas/TechPub16/Scripts/Edit.js"
			},
			["~/bundles/ChangeRequest/Create"] = new[]{
				"~/Scripts/ChangeRequest/Create.js"
			},
			["~/bundles/CrisisManagementTeam/Edit"] = new[]{
				"~/Scripts/model/CrisisManagementTeam.js",
				"~/Scripts/model/Party.js",
				"~/Scripts/model/CmtReference.js",
				"~/Scripts/CrisisManagementTeam/ReferenceGrid.js",
				"~/Scripts/CrisisManagementTeam/Edit.js"
			},
			["~/bundles/CrisisManagementTeam/View"] = new[]{
				"~/Scripts/model/CrisisManagementTeam.js",
				"~/Scripts/model/CmtReference.js",
				"~/Scripts/CrisisManagementTeam/ReferenceGrid.js",
				"~/Scripts/CrisisManagementTeam/View.js"
			},
			["~/bundles/CrisisManagementTeam/Index"] = new[]{
				"~/Scripts/model/CrisisManagementTeam.js",
				"~/Scripts/CrisisManagementTeam/Grid.js",
				"~/Scripts/CrisisManagementTeam/Index.js"
			},
			["~/bundles/Cvv/Index"] = new[]{
				"~/Scripts/Cvv/Index.js"
			},
			["~/bundles/DefRep/Create"] = new[]{
				"~/Scripts/DefRep/Create.js"
			},
			["~/bundles/DefRep/Edit"] = new[]{
				"~/Scripts/model/ActionItem.js",
				"~/Scripts/model/ActionSummary.js",
				"~/Scripts/model/CostChargeNumber.js",
				"~/Scripts/model/DefRepQuarterlyReviewSummary.js",
				"~/Scripts/model/FinalDisposition.js",
				"~/Scripts/model/JobOrder.js",
				"~/Scripts/model/RecCorrAction.js",
				"~/Scripts/model/RefAddInfo.js",
				"~/Scripts/model/RootCauseFinding.js",
				"~/Scripts/model/ShipTo.js",
				"~/Scripts/model/StatementOfWork.js",
				"~/Scripts/model/StatementOfWorkDetail.js",
				"~/Scripts/model/Task.js",
				"~/Scripts/model/Upload.js",
				"~/Scripts/model/User.js",
				"~/Scripts/model/Workflow.js",
				"~/Areas/ActionSummary/Scripts/Grid.js",
				"~/Scripts/ActionItem/Grid.js",
				"~/Scripts/CostChargeNumber/Grid.js",
				"~/Scripts/DefRep/UploadGrid.js",
				"~/Scripts/FinalDisposition/Grid.js",
				"~/Scripts/JobOrder/Grid.js",
				"~/Scripts/PartInfoShippingGold/Grid.js",
				"~/Scripts/QuarterlyReview/Grid.js",
				"~/Scripts/RecCorrAction/Grid.js",
				"~/Scripts/RefAddInfo/Grid.js",
				"~/Scripts/RootCauseFinding/Grid.js",
				"~/Scripts/ShipTo/Grid.js",
				"~/Scripts/StatementOfWork/Grid.js",
				"~/Scripts/Workflow/Grid.js",
				"~/Scripts/DefRep/Edit.js"
			},
			["~/bundles/DefRep/Index"] = new[]{
				"~/Scripts/model/DefRep.js",
				"~/Scripts/DefRep/DrCountByMonthChart.js",
				"~/Scripts/DefRep/DrCountByStatusChart.js",
				"~/Scripts/DefRep/DrCountPieChart.js",
				"~/Scripts/DefRep/Grid.js",
				"~/Scripts/DefRep/Index.js",
			},
			["~/bundles/DefRep/View"] = new[]{
				"~/Scripts/model/ActionItem.js",
				"~/Scripts/model/ActionSummary.js",
				"~/Scripts/model/CostChargeNumber.js",
				"~/Scripts/model/FinalDisposition.js",
				"~/Scripts/model/JobOrder.js",
				"~/Scripts/model/DefRepQuarterlyReviewSummary.js",
				"~/Scripts/model/RecCorrAction.js",
				"~/Scripts/model/RefAddInfo.js",
				"~/Scripts/model/RootCauseFinding.js",
				"~/Scripts/model/ShipTo.js",
				"~/Scripts/model/StatementOfWorkDetail.js",
				"~/Scripts/model/StatementOfWork.js",
				"~/Scripts/model/Task.js",
				"~/Scripts/model/Upload.js",
				"~/Scripts/model/Workflow.js",
				"~/Areas/ActionSummary/Scripts/Grid.js",
				"~/Scripts/ActionItem/Grid.js",
				"~/Scripts/CostChargeNumber/Grid.js",
				"~/Scripts/DefRep/UploadGrid.js",
				"~/Scripts/FinalDisposition/Grid.js",
				"~/Scripts/JobOrder/Grid.js",
				"~/Scripts/PartInfoShippingGold/Grid.js",
				"~/Scripts/QuarterlyReview/Grid.js",
				"~/Scripts/RecCorrAction/Grid.js",
				"~/Scripts/RefAddInfo/Grid.js",
				"~/Scripts/RootCauseFinding/Grid.js",
				"~/Scripts/ShipTo/Grid.js",
				"~/Scripts/StatementOfWork/Grid.js",
				"~/Scripts/Workflow/Grid.js",
				"~/Scripts/DefRep/View.js"
			},
			["~/bundles/Documents/Index"] = new[]{
				"~/Scripts/Documents/FileManager.js",
				"~/Scripts/Documents/Index.js"
			},
			["~/bundles/DrMipCriteria/Index"] = new[]{
				"~/Scripts/model/DrMipCriteria.js",
				"~/Scripts/DrMipCriteria/Index.js",
				"~/Scripts/DrMipCriteria/Grid.js"
			},
			["~/bundles/FailureData/Index"] = new[]{
				"~/Scripts/model/FailureData/Gold.js",
				"~/Scripts/model/FailureData/InfoCen.js",
				"~/Scripts/model/FailureData/Jdrs.js",
				"~/Scripts/model/FailureData/Picr.js",
				"~/Scripts/model/FailureData/Thdb.js",
				"~/Scripts/model/FailureData/Eqa.js",
				"~/Scripts/FailureData/GoldGrid.js",
				"~/Scripts/FailureData/InfoCenGrid.js",
				"~/Scripts/FailureData/JdrsGrid.js",
				"~/Scripts/FailureData/EqaGrid.js",
				"~/Scripts/FailureData/ThdbGrid.js",
				"~/Scripts/FailureData/PicrGrid.js",
				"~/Scripts/FailureData/Index.js",
			},
			["~/bundles/Home/Index"] = new[]{
				"~/Scripts/model/DefRep.js",
				"~/Scripts/Home/MyDrDashboardGrid.js",
				"~/Scripts/Home/MyDrGrid.js",
				"~/Scripts/Home/Index.js"
			},
			["~/bundles/Jdrs/Index"] = new[]{
				"~/Scripts/model/Jdrs.js",
				"~/Scripts/Jdrs/Grid.js",
				"~/Scripts/Jdrs/Index.js"
			},
			["~/bundles/Mfds/Edit"] = new[]{
				"~/Scripts/Mfds/Edit.js"
			},
			["~/bundles/Mfds/Index"] = new[]{
				"~/Scripts/model/Mfds.js",
				"~/Scripts/Mfds/Grid.js",
				"~/Scripts/Mfds/Index.js"
			},
			["~/bundles/MicapPart/Index"] = new[]{
				"~/Scripts/model/MicapPart.js",
				"~/Scripts/MicapPart/Grid.js",
				"~/Scripts/MicapPart/Index.js"
			},
			["~/bundles/ProcessProcedureReference/ProcessProcedure"] = new[]{
				"~/Scripts/ProcessProcedureReference/ProcessProcedureFileManager.js",
				"~/Scripts/ProcessProcedureReference/ProcessProcedure.js"
			},
			["~/bundles/ProcessProcedureReference/Reference"] = new[]{
				"~/Scripts/ProcessProcedureReference/ReferenceFileManager.js",
				"~/Scripts/ProcessProcedureReference/Reference.js"
			},
			["~/bundles/QuarterlyReviewAdmin/Index"] = new[]{
				"~/Scripts/model/QuarterlyReview.js",
				"~/Scripts/model/QrCombinePresentation.js",
				"~/Scripts/QuarterlyReviewAdmin/CombinePresentationGrid.js",
				"~/Scripts/QuarterlyReviewAdmin/Grid.js",
				"~/Scripts/QuarterlyReviewAdmin/Index.js"
			},
			["~/bundles/QrPresentation/Edit"] = new[]{
				"~/Scripts/model/QRPresentationUpload.js",
				"~/Scripts/model/QRPresentationGeneric.js",
				"~/Scripts/model/QRPresentationNextSteps.js",
				"~/Scripts/QRPresentationCompletedSinceLastReview/Grid.js",
				"~/Scripts/QRPresentationCurrentStatus/Grid.js",
				"~/Scripts/QRPresentationNextSteps/Grid.js",
				"~/Scripts/QRPresentationCrcRcn/Grid.js",
				"~/Scripts/QRPresentationRecommendedFix/Grid.js",
				"~/Scripts/QRPresentationRootCause/Grid.js",
				"~/Scripts/QrPresentation/UploadGrid.js",
				"~/Scripts/QrPresentation/Edit.js"
			},
			["~/bundles/ReadinessDriverProgram/Index"] = new[]{
				"~/Scripts/ReadinessDriverProgram/Index.js"
			},
			["~/bundles/Report/AdrAndPicr"] = new[]{
				"~/Scripts/model/Report/AdrAndPicr.js",
				"~/Scripts/Report/AdrAndPicrGrid.js",
				"~/Scripts/Report/AdrAndPicr.js"
			},
			["~/bundles/Report/AllOpenDrs"] = new[]{
				"~/Scripts/model/Report/DrOpen.js",
				"~/Scripts/Report/AllOpenDrsAverageDaysChart.js",
				"~/Scripts/Report/AllOpenDrsCountChart.js",
				"~/Scripts/Report/AllOpenDrsGrid.js",
				"~/Scripts/Report/AllOpenDrs.js"
			},
			["~/bundles/Report/AwaitingSrr"] = new[]{
				"~/Scripts/model/Report/AwaitingSrr.js",
				"~/Scripts/Report/AwaitingSrrGrid.js",
				"~/Scripts/Report/AwaitingThrGrid.js",
				"~/Scripts/Report/AwaitingSrr.js"
			},
			["~/bundles/Report/ClosedCombinedDrs"] = new[]{
				"~/Scripts/model/Report/ClosedCombinedDrs.js",
				"~/Scripts/Report/ClosedCombinedDrsGrid.js",
				"~/Scripts/Report/ClosedCombinedDrs.js"
			},
			["~/bundles/Report/C17IptStatus"] = new[]{
				"~/Scripts/model/Report/DrAverageDays.js",
				"~/Scripts/Report/C17IptStatusGrid.js",
				"~/Scripts/Report/C17IptStatus.js"
			},
			["~/bundles/Report/DaysInStatus"] = new[]{
				"~/Scripts/model/Report/DaysInStatus.js",
				"~/Scripts/Report/DaysInStatusGrid.js",
				"~/Scripts/Report/DaysInStatus.js"
			},
			["~/bundles/Report/DaysInQueue"] = new[]{
				"~/Scripts/model/Report/DaysInQueue.js",
				"~/Scripts/Report/DaysInQueueGrid.js",
				"~/Scripts/Report/DaysInQueue.js"
			},
			["~/bundles/Report/CcnReport"] = new[]{
				"~/Scripts/model/Report/CcnReport.js",
				"~/Scripts/Report/CcnReportGrid.js",
				"~/Scripts/Report/CcnReport.js"
			},
			["~/bundles/Report/DelinquentIn02Status"] = new[]{
				"~/Scripts/model/Report/DelinquentIn02Status.js",
				"~/Scripts/Report/DelinquentIn02StatusGrid.js",
				"~/Scripts/Report/DelinquentIn02Status.js"
			},
			["~/bundles/Report/DispositionsWithMissingOrder"] = new[]{
				"~/Scripts/model/Report/DispositionWithMissingOrder.js",
				"~/Scripts/Report/DispositionsWithMissingOrderGrid.js",
				"~/Scripts/Report/DispositionsWithMissingOrder.js"
			},
			["~/bundles/Report/DrAverageDays"] = new[]{
				"~/Scripts/model/Report/DrAverageDays.js",
				"~/Scripts/Report/DrAverageDaysGrid.js",
				"~/Scripts/Report/DrAverageDays.js"
			},
			["~/bundles/Report/DrPerformance"] = new[]{
				"~/Scripts/model/Report/DrPerformance.js",
				"~/Scripts/Report/DrPerformanceChart.js",
				"~/Scripts/Report/DrPerformanceGrid.js",
				"~/Scripts/Report/DrPerformance.js"
			},
			["~/bundles/Report/DrPerformanceBackup"] = new[]{
				"~/Scripts/model/Report/DrPerformanceBackup.js",
				"~/Scripts/Report/DrPerformanceBackupGrid.js",
				"~/Scripts/Report/DrPerformanceBackup.js"
			},
			["~/bundles/Report/DrsReceived"] = new[]{
				"~/Scripts/model/Report/DrReceived.js",
				"~/Scripts/Report/DrsReceivedGrid.js",
				"~/Scripts/Report/DrsReceived.js"
			},
			["~/bundles/Report/DrStatusTracking"] = new[]{
				"~/Scripts/model/Report/DrStatusTracking.js",
				"~/Scripts/Report/DrStatusTrackingGrid.js",
				"~/Scripts/Report/DrStatusTracking.js"
			},
			["~/bundles/Report/DrsUnderWarranty"] = new[]{
				"~/Scripts/model/Report/DrUnderWarranty.js",
				"~/Scripts/Report/DrsUnderWarrantyGrid.js",
				"~/Scripts/Report/DrsUnderWarranty.js"
			},
			["~/bundles/Report/EmployeePerformance"] = new[]{
				"~/Scripts/model/Report/EmployeePerformance.js",
				"~/Scripts/Report/EmployeePerformance00Grid.js",
				"~/Scripts/Report/EmployeePerformance02Grid.js",
				"~/Scripts/Report/EmployeePerformanceActionItemGrid.js",
				"~/Scripts/Report/EmployeePerformanceOver365Grid.js",
				"~/Scripts/Report/EmployeePerformance.js"
			},
			["~/bundles/Report/Index"] = new[]{
				"~/Scripts/Report/Index.js"
			},
			["~/bundles/Report/InitialResponseDue"] = new[]{
				"~/Scripts/model/Report/InitialResponseDue.js",
				"~/Scripts/Report/InitialResponseDueGrid.js",
				"~/Scripts/Report/InitialResponseDue.js"
			},
			["~/bundles/Report/InitialResponseMetric"] = new[]{
				"~/Scripts/model/Report/InitialResponseMetric.js",
				"~/Scripts/Report/InitialResponseMetricGrid.js",
				"~/Scripts/Report/InitialResponseMetricChart.js",
				"~/Scripts/Report/InitialResponseMetric.js"
			},
			["~/bundles/Report/InitialWorksheetByBase"] = new[]{
				"~/Scripts/model/Report/InitialWorksheet.js",
				"~/Scripts/Report/InitialWorksheetByBaseChart.js",
				"~/Scripts/Report/InitialWorksheetByBaseGrid.js",
				"~/Scripts/Report/InitialWorksheetByBase.js"
			},
			["~/bundles/Report/InitialWorksheetOverview"] = new[]{
				"~/Scripts/model/Report/InitialWorksheet.js",
				"~/Scripts/Report/InitialWorksheetOverviewChart.js",
				"~/Scripts/Report/InitialWorksheetOverviewGrid.js",
				"~/Scripts/Report/InitialWorksheetOverview.js"
			},
			["~/bundles/Report/MipAverageDays"] = new[]{
				"~/Scripts/model/Report/MipAverageDays.js",
				"~/Scripts/Report/MipAverageDaysGrid.js",
				"~/Scripts/Report/MipAverageDays.js"
			},
			["~/bundles/Report/NintyDaysUpdate"] = new[]{
				"~/Scripts/model/Report/NinetyDaysUpdate.js",
				"~/Scripts/Report/NinetyDaysUpdateGrid.js",
				"~/Scripts/Report/NinetyDaysUpdate.js"
			},
			["~/bundles/Report/OpenDrsChart"] = new[]{
				"~/Scripts/model/Report/DrOpen.js",
				"~/Scripts/Report/OpenDrsAverageDaysChart.js",
				"~/Scripts/Report/OpenDrsCountChart.js",
				"~/Scripts/Report/OpenDrsChartGrid.js",
				"~/Scripts/Report/OpenDrsChart.js"
			},
			["~/bundles/Report/OpenPqdrEi"] = new[]{
				//"~/Scripts/model/Report/OpenPqdrEi.js",
				"~/Scripts/Report/OpenPqdrEiGrid.js",
				"~/Scripts/Report/OpenPqdrEi.js"
			},
			["~/bundles/Report/PcrsWithOpenDrs"] = new[]{
				"~/Scripts/model/Report/PcrWithOpenDr.js",
				"~/Scripts/Report/PcrsWithOpenDrsGrid.js",
				"~/Scripts/Report/PcrsWithOpenDrs.js"
			},
			["~/bundles/Report/PendingC17Concurrence"] = new[]{
				"~/Scripts/model/Report/PendingC17Concurrence.js",
				"~/Scripts/model/Report/MissingResubmittal.js",
				"~/Scripts/Report/PendingC17ConcurrenceGrid.js",
				"~/Scripts/Report/MissingResubmittalGrid.js",
				"~/Scripts/Report/PendingC17Concurrence.js"
			},
			["~/bundles/Report/PendingTestHistoryRecords"] = new[]{
				"~/Scripts/model/Report/PendingTestHistoryRecord.js",
				"~/Scripts/Report/PendingTestHistoryRecordsGrid.js",
				"~/Scripts/Report/PendingTestHistoryRecords.js"
			},
			["~/bundles/Report/PreliminaryQuarterlyReviewAgenda"] = new[]{
				"~/Scripts/model/Report/PreliminaryQuarterlyReviewAgenda.js",
				"~/Scripts/Report/PreliminaryQuarterlyReviewAgendaGrid.js",
				"~/Scripts/Report/PreliminaryQuarterlyReviewAgenda.js"
			},
			["~/bundles/Report/QrPresentationUpdate"] = new[]{
				"~/Scripts/model/Report/QrPresentationUpdate.js",
				"~/Scripts/Report/QrPresentationUpdateGrid.js",
				"~/Scripts/Report/QrPresentationUpdate.js"
			},
			["~/bundles/Report/QuarterlyReviewSummary"] = new[]{
				"~/Scripts/model/Report/QuarterlyReviewSummary.js",
				"~/Scripts/Report/QuarterlyReviewSummaryGrid.js",
				"~/Scripts/Report/QuarterlyReviewSummaryChart.js",
				"~/Scripts/Report/QuarterlyReviewSummary.js"
			},
			["~/bundles/Report/QuarterlyReviewActionItems"] = new[]{
				"~/Scripts/model/Report/QuarterlyReviewActionItem.js",
				"~/Scripts/Report/QuarterlyReviewActionItemsGrid.js",
				"~/Scripts/Report/QuarterlyReviewActionItems.js"
			},
			["~/bundles/Report/RaafAirworthinessBoard"] = new[]{
				"~/Scripts/model/Report/RaafAirworthinessBoard.js",
				"~/Scripts/Report/RaafAirworthinessBoardGrid.js",
				"~/Scripts/Report/RaafAirworthinessBoardChart.js",
				"~/Scripts/Report/RaafAirworthinessBoard.js"
			},
			["~/bundles/Report/RmaOnTimeDelivery"] = new[]{
				"~/Scripts/model/Report/RmaOnTimeDelivery.js",
				"~/Scripts/Report/RmaOnTimeDeliveryGrid.js",
				"~/Scripts/Report/RmaOnTimeDeliveryChart.js",
				"~/Scripts/Report/RmaOnTimeDelivery.js"
			},
			["~/bundles/Report/SupplierAtp"] = new[]{
				"~/Scripts/model/Report/SupplierAtp.js",
				"~/Scripts/Report/SupplierAtpGrid.js",
				"~/Scripts/Report/SupplierAtp.js"
			},
			["~/bundles/Report/UkSafetyAssessment"] = new[]{
				"~/Scripts/model/Report/UkSafetyAssessment.js",
				"~/Scripts/Report/UkSafetyAssessmentGrid.js",
				"~/Scripts/Report/UkSafetyAssessmentChart.js",
				"~/Scripts/Report/UkSafetyAssessment.js"
			},
			["~/bundles/Report/WrDrMipMetric"] = new[]{
				"~/Scripts/model/Report/AllDrs.js",
				"~/Scripts/model/Report/Cat1s.js",
				"~/Scripts/model/Report/Closures.js",
				"~/Scripts/model/Report/MonthlyActivity.js",
				"~/Scripts/model/Report/Over365.js",
				"~/Scripts/model/Report/Over365Days.js",
				"~/Scripts/model/Report/StatusByIpt.js",
				"~/Scripts/Report/AllDrsGrid.js",
				"~/Scripts/Report/Cat1sChart.js",
				"~/Scripts/Report/Cat1sGrid.js",
				"~/Scripts/Report/ClosuresChart.js",
				"~/Scripts/Report/ClosuresGrid.js",
				"~/Scripts/Report/MonthlyActivityChart.js",
				"~/Scripts/Report/MonthlyActivityGrid.js",
				"~/Scripts/Report/Over365DaysChart.js",
				"~/Scripts/Report/Over365DaysGrid.js",
				"~/Scripts/Report/Over365Grid.js",
				"~/Scripts/Report/StatusByIptChart.js",
				"~/Scripts/Report/StatusByIptGrid.js",
				"~/Scripts/Report/WrDrMipMetric.js"
			},
			["~/bundles/Search/Query"] = new[]{
				"~/Scripts/model/DefRep.js",
				"~/Scripts/Search/Grid.js",
				"~/Scripts/Search/Query.js"
			},
			["~/bundles/SupplierManagementMipStatus/Index"] = new[]{
				"~/Scripts/SupplierManagementMipStatus/Index.js"
			},
			["~/bundles/Workflow/Edit"] = new[]{
				"~/Scripts/model/ActionItem.js",
				"~/Scripts/model/ActionSummary.js",
				"~/Scripts/model/ChangeRequest.js",
				"~/Scripts/model/CostChargeNumber.js",
				"~/Scripts/model/FinalDisposition.js",
				"~/Scripts/model/JobOrder.js",
				"~/Scripts/model/DefRepQuarterlyReviewSummary.js",
				"~/Scripts/model/RecCorrAction.js",
				"~/Scripts/model/RefAddInfo.js",
				"~/Scripts/model/RootCauseFinding.js",
				"~/Scripts/model/ShipTo.js",
				"~/Scripts/model/StatementOfWorkDetail.js",
				"~/Scripts/model/StatementOfWork.js",
				"~/Scripts/model/Task.js",
				"~/Scripts/model/Upload.js",
				"~/Scripts/model/User.js",
				"~/Scripts/model/Workflow.js",
				"~/Areas/ActionSummary/Scripts/Grid.js",
				"~/Scripts/ActionItem/Grid.js",
				"~/Scripts/ChangeRequest/Grid.js",
				"~/Scripts/CostChargeNumber/Grid.js",
				"~/Scripts/DefRep/UploadGrid.js",
				"~/Scripts/FinalDisposition/Grid.js",
				"~/Scripts/JobOrder/Grid.js",
				"~/Scripts/PartInfoShippingGold/Grid.js",
				"~/Scripts/QuarterlyReview/Grid.js",
				"~/Scripts/RecCorrAction/Grid.js",
				"~/Scripts/RefAddInfo/Grid.js",
				"~/Scripts/RootCauseFinding/Grid.js",
				"~/Scripts/ShipTo/Grid.js",
				"~/Scripts/StatementOfWork/Grid.js",
				"~/Scripts/Workflow/Grid.js",
				"~/Scripts/Workflow/Edit.js"
			},
			["~/bundles/Workflow/Index"] = new[]{
				"~/Scripts/model/Workflow.js",
				"~/Scripts/Workflow/Grid.js",
				"~/Scripts/Workflow/Index.js"
			},
			["~/bundles/FirstPass/Create"] = new[]{
				"~/Scripts/FirstPass/Create.js"
			},
			["~/bundles/FirstPass/Edit"] = new[]{
				"~/Scripts/FirstPass/Edit.js",
				"~/Scripts/FirstPass/UploadGrid.js",
				"~/Scripts/model/Upload.js"
			},
			["~/bundles/FirstPass/Index"] = new[]{
				"~/Scripts/model/FirstPass.js",
				"~/Scripts/FirstPass/DrCountByMonthChart.js",
				"~/Scripts/FirstPass/DrCountPieChart.js",
				"~/Scripts/FirstPass/Grid.js",
				"~/Scripts/FirstPass/Index.js",
			},
		};

		/// <summary>
		/// </summary>
		private static readonly Dictionary<string, string[]> StylesDict = new Dictionary<string, string[]> {
			["~/Content/baseLayout"] = new[]{
				$"~/Content/all{IsDebug}.css",
				$"~/Content/adminlte{IsDebug}.css",
				$"~/Content/OverlayScrollbars{IsDebug}.css"
			},
			[$"~/Content/kendo/{KendoVersion}/kendo"] = new[]{
				$"~/Content/kendo/{KendoVersion}/kendo.common.min.css",
				$"~/Content/kendo/{KendoVersion}/kendo.bootstrap.mobile.min.css",
				$"~/Content/kendo/{KendoVersion}/kendo.dataviz.bootstrap.min.css",
				$"~/Content/kendo/{KendoVersion}/kendo.bootstrap-v4.min.css"
			},
			["~/Content/custom"] = new[]{
				"~/Content/styles.css"
			}
		};

		/// <summary>
		/// </summary>
		/// <param name="bundles"></param>
		public static void RegisterBundles(BundleCollection bundles) {
			if (bundles is null) {
				throw new System.ArgumentNullException(nameof(bundles));
			}
			foreach (var s in StylesDict) {
				try {
					bundles.Add(new StyleBundle(s.Key).Include(s.Value));
				} catch {
					continue;
				}
			}
			foreach (var s in ScriptsDict) {
				try {
					bundles.Add(new Bundle(s.Key).Include(s.Value));
				} catch {
					continue;
				}
			}
			RouteTable.Routes.OfType<Route>()
				.Where(d => d.DataTokens != null && d.DataTokens.ContainsKey("area"))
				.Select(r => r.DataTokens["area"])
				.Where(area =>
					Directory.Exists(CommonHelper.MapPath($"~/Areas/{area}/Scripts/")) &&
					bundles.All(bundle => bundle.Path != $"~/bundles/Areas/{area}"))
				.ForEach(area => {
					var bundle = new ScriptBundle($"~/bundles/Areas/{area}").Include(new[] { $"~/Areas/{area}/Scripts/*.js" });
					bundle.Orderer = new NonOrderingBundleOrderer();
					bundles.Add(bundle);
				});
			BundleTable.EnableOptimizations = !HttpContext.Current.IsDebuggingEnabled;
			bundles.IgnoreList.Clear();
		}
	}
}