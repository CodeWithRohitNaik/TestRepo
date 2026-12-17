using AutoMapper;
using Boeing.DRWF.App.Areas.ActionSummary.Models;
using Boeing.DRWF.App.Areas.AdminChange.Models;
using Boeing.DRWF.App.Areas.Administration.Models;
using Boeing.DRWF.App.Areas.AssetManagerConcur.Models;
using Boeing.DRWF.App.Areas.AssetManagerWorksheetRequest.Models;
using Boeing.DRWF.App.Areas.AssignAssetManager.Models;
using Boeing.DRWF.App.Areas.AssignRepairAdmin.Models;
using Boeing.DRWF.App.Areas.BaseRor.Models;
using Boeing.DRWF.App.Areas.C17DivisionConcur.Models;
using Boeing.DRWF.App.Areas.CogAnalysis.Models;
using Boeing.DRWF.App.Areas.CogFixId.Models;
using Boeing.DRWF.App.Areas.CogRorAdmin.Models;
using Boeing.DRWF.App.Areas.Combine.Models;
using Boeing.DRWF.App.Areas.ConfigurationChangeBoardConcur.Models;
using Boeing.DRWF.App.Areas.DrMipTeamConcur.Models;
using Boeing.DRWF.App.Areas.DrReviewBoardConcur.Models;
using Boeing.DRWF.App.Areas.EngMgrConcur.Models;
using Boeing.DRWF.App.Areas.EstablishCcn.Models;
using Boeing.DRWF.App.Areas.ExternalReview.Models;
using Boeing.DRWF.App.Areas.FailureAnalysisReport.Models;
using Boeing.DRWF.App.Areas.FixIdentified17T.Models;
using Boeing.DRWF.App.Areas.GoldFocal.Models;
using Boeing.DRWF.App.Areas.HeavyMaintBoard.Models;
using Boeing.DRWF.App.Areas.HeavyMaintBoardConcur.Models;
using Boeing.DRWF.App.Areas.HighImpactIssue.Models;
using Boeing.DRWF.App.Areas.InternalReview.Models;
using Boeing.DRWF.App.Areas.MipRequirementBoardConcur.Models;
using Boeing.DRWF.App.Areas.MipRequirementBoardScheduledDate.Models;
using Boeing.DRWF.App.Areas.MrbActionItemStatus.Models;
using Boeing.DRWF.App.Areas.PartReceived.Models;
using Boeing.DRWF.App.Areas.PartSent.Models;
using Boeing.DRWF.App.Areas.PostAward.Models;
using Boeing.DRWF.App.Areas.ProcurementAgent.Models;
using Boeing.DRWF.App.Areas.PubChangeRequest.Models;
using Boeing.DRWF.App.Areas.RepairReplacementCost.Models;
using Boeing.DRWF.App.Areas.RequestForProposal.Models;
using Boeing.DRWF.App.Areas.RequestForQuote.Models;
using Boeing.DRWF.App.Areas.Rma.Models;
using Boeing.DRWF.App.Areas.RorFocal.Models;
using Boeing.DRWF.App.Areas.RorManagement.Models;
using Boeing.DRWF.App.Areas.SimpleDrawingChange.Models;
using Boeing.DRWF.App.Areas.SummaryTotal.Models;
using Boeing.DRWF.App.Areas.SysIntConcur.Models;
using Boeing.DRWF.App.Areas.TechPub16.Models;
using Boeing.DRWF.App.Areas.TimeCompTechOrder.Models;
using Boeing.DRWF.App.Helpers;
using Boeing.DRWF.App.Models;
using Boeing.DRWF.App.Models.CrisisManagementTeam;
using Boeing.DRWF.App.Models.FirstPass;
using Boeing.DRWF.App.Models.Report;
using Boeing.DRWF.App.Models.Thdb;
using Boeing.DRWF.Data.Gold.EntityClasses;
using Boeing.DRWF.Data.Sql.Common;
using Boeing.DRWF.Data.Sql.EntityClasses;
using Boeing.DRWF.Data.Thdb.EntityClasses;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Web;

namespace Boeing.DRWF.App.Infrastructure.Mapper {

	/// <summary>
	///
	/// </summary>
	[ExcludeFromCodeCoverage]
	public class MapperConfiguration : IMapperConfiguration {
		private static string Entity = "Entity";
		public int Order { get; }

		/// <summary>
		///
		/// </summary>
		/// <returns></returns>
		public Action<IMapperConfigurationExpression> GetConfiguration() {
			Action<IMapperConfigurationExpression> action = cfg => {
				cfg.AllowNullCollections = true;

				cfg.CreateMap<ActionEntity, ActionModel>()
					.ForMember(dest => dest.Criteria, opt => opt.Ignore())
					.ForMember(dest => dest.LifeCycleStepNames, opt => opt.MapFrom(src => src.LifeCycleStepNames.Split(',')));
				cfg.CreateMap<ActionModel, ActionEntity>()
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.LifeCycleStepNames, opt => opt.MapFrom(src => string.Join(",", src.LifeCycleStepNames)))
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<ActionItemEntity, ActionItemModel>()
					.ForMember(dest => dest.DefRepId, opt => opt.MapFrom(src => src.DefRepQuarterlyReview.DefRepId))
					.ForMember(dest => dest.QuarterlyReviewDate, opt => opt.MapFrom(src => DateTimeHelper.ConvertToUtc(src.DefRepQuarterlyReview.QuarterlyReview.Date)));
				cfg.CreateMap<ActionItemModel, ActionItemEntity>()
					.ForMember(dest => dest.ActualDate, opt => opt.ConvertUsing(new UtcNullableDateTimeConverter()))
					.ForMember(dest => dest.AssignedBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.BaselineEcd, opt => opt.ConvertUsing(new UtcDateTimeConverter()))
					.ForMember(dest => dest.ForecastEcd, opt => opt.ConvertUsing(new UtcNullableDateTimeConverter()))
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<ActionItemEntity, QuarterlyReviewActionItemModel>()
					.ForMember(dest => dest.BoeingCogBemsId, opt => opt.MapFrom(src => src.DefRep.BoeingCogBemsId))
					.ForMember(dest => dest.Department, opt => opt.MapFrom(src => src.DefRep.Department))
					.ForMember(dest => dest.IntegrityProgram, opt => opt.MapFrom(src => src.DefRep.IntegrityProgram))
					.ForMember(dest => dest.IptName, opt => opt.MapFrom(src => src.DefRep.IptName))
					.ForMember(dest => dest.MemberNumber, opt => opt.MapFrom(src => src.DefRepQuarterlyReview.MemberNumber))
					.ForMember(dest => dest.QuarterlyReviewDate, opt => opt.MapFrom(src => DateTimeHelper.ConvertToUtc(src.DefRepQuarterlyReview.QuarterlyReview.Date)))
					.ForMember(dest => dest.Rcn, opt => opt.MapFrom(src => src.DefRep.Rcn))
					.ForMember(dest => dest.UserBoeingCog, opt => opt.MapFrom(src => src.DefRep.UserBoeingCog));

				cfg.CreateMap<ActionSummaryEntity, ActionSummaryModel>();
				cfg.CreateMap<ActionSummaryModel, ActionSummaryEntity>()
					.ForMember(dest => dest.FetsBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.FetsCoordinatorBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<AdminChangeEntity, AdminChangeModel>();
				cfg.CreateMap<AdminChangeModel, AdminChangeEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<AircraftRecoveryEntity, AircraftRecoveryModel>()
					.ForMember(dest => dest.Aircraft, opt => opt.Ignore())
					.ForMember(dest => dest.CmtNumber, opt => opt.Ignore())
					.ForMember(dest => dest.References, opt => opt.Ignore())
					.ForMember(dest => dest.Originator, opt => opt.MapFrom(src => src.Originator.Name))
					.ForMember(dest => dest.OriginatorDisplayName, opt => opt.MapFrom(src => AutoMapperConfiguration.Mapper.Map<PartyEntity, Models.CrisisManagementTeam.PartyModel>(src.Originator).DisplayName))
					.AfterMap((src, dest) => dest.Aircraft = new AircraftModel(src.Aircraft))
					.AfterMap((src, dest) => dest.CmtNumber = src.CmtId.HasValue ? src.CrisisManagementTeam?.CmtNumber : null)
					.AfterMap((src, dest) => dest.DefReps = src.ArReferences
						.Where(e => e.Reference.ReferenceCategory.Name == Constants.CrisisManagementTeam.Reference.Category.Dr
							&& e.Reference.ReferenceCategory.Type == Constants.CrisisManagementTeam.Reference.Type.Reference)
						.Select(e => AutoMapperConfiguration.Mapper.Map<ReferenceEntity, ReferenceModel>(e.Reference)))
					.AfterMap((src, dest) => dest.ReferenceIds = src.ArReferences.Select(e => e.ReferenceId))
					.AfterMap((src, dest) => dest.References = src.ArReferences.Select(e => AutoMapperConfiguration.Mapper.Map<ReferenceEntity, ReferenceModel>(e.Reference)))
					.PreserveReferences();
				cfg.CreateMap<AircraftRecoveryModel, AircraftRecoveryEntity>()
					.ForMember(dest => dest.Aircraft, opt => opt.Ignore())
					.ForMember(dest => dest.ArReferences, opt => opt.Ignore())
					.ForMember(dest => dest.IncidentDate, opt => opt.ConvertUsing(new UtcNullableDateTimeConverter()))
					.ForMember(dest => dest.Originator, opt => opt.Ignore())
					.ForMember(dest => dest.PermanentRepairCompletionDate, opt => opt.ConvertUsing(new UtcNullableDateTimeConverter()))
					.ForMember(dest => dest.RecoveryDate, opt => opt.ConvertUsing(new UtcNullableDateTimeConverter()))
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<AssetManagerWorksheetRequestEntity, AssetManagerWorksheetRequestModel>();
				cfg.CreateMap<AssetManagerWorksheetRequestModel, AssetManagerWorksheetRequestEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore());

				cfg.CreateMap<AssetManagerConcurEntity, AssetManagerConcurModel>();
				cfg.CreateMap<AssetManagerConcurModel, AssetManagerConcurEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore());

				cfg.CreateMap<AssignAssetManagerEntity, AssignAssetManagerModel>();
				cfg.CreateMap<AssignAssetManagerModel, AssignAssetManagerEntity>()
					.ForMember(dest => dest.AssetManagerBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore());

				cfg.CreateMap<AssignRepairAdminEntity, AssignRepairAdminModel>();
				cfg.CreateMap<AssignRepairAdminModel, AssignRepairAdminEntity>()
					.ForMember(dest => dest.RepairAdminBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore());

				cfg.CreateMap<BaseLookupEntity, BaseLookupModel>();
				cfg.CreateMap<BaseLookupModel, BaseLookupEntity>()
					.ForMember(dest => dest.ArchivedByBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<BaseRorEntity, BaseRorModel>();
				cfg.CreateMap<BaseRorModel, BaseRorEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<C17DivisionConcurEntity, C17DivisionConcurModel>();
				cfg.CreateMap<C17DivisionConcurModel, C17DivisionConcurEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<ChangeRequestEntity, ChangeRequestModel>();
				cfg.CreateMap<ChangeRequestModel, ChangeRequestEntity>()
					.ForMember(dest => dest.Workflow, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore());

				cfg.CreateMap<ClosureEntity, ClosureModel>();
				cfg.CreateMap<ClosureModel, ClosureEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<CogAnalysisEntity, CogAnalysisModel>();
				cfg.CreateMap<CogAnalysisModel, CogAnalysisEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<CogFixIdEntity, CogFixIdModel>();
				cfg.CreateMap<CogFixIdModel, CogFixIdEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<CogRorAdminEntity, CogRorAdminModel>();
				cfg.CreateMap<CogRorAdminModel, CogRorAdminEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<CombineEntity, CombineModel>()
					.ForMember(dest => dest.ParentDefRep, opt => opt.Ignore());
				cfg.CreateMap<CombineModel, CombineEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.ParentDefRep, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<ConfigurationChangeBoardConcurEntity, ConfigurationChangeBoardConcurModel>();
				cfg.CreateMap<ConfigurationChangeBoardConcurModel, ConfigurationChangeBoardConcurEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<CostChargeNumberEntity, CostChargeNumberModel>();
				cfg.CreateMap<CostChargeNumberModel, CostChargeNumberEntity>()
					.ForMember(dest => dest.Date, opt => opt.ConvertUsing(new UtcNullableDateTimeConverter()))
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<CrisisManagementTeamEntity, CrisisManagementTeamModel>()
					.ForMember(dest => dest.ActionStatusDisplayName, opt => opt.Ignore())
					.ForMember(dest => dest.Aircrafts, opt => opt.Ignore())
					.ForMember(dest => dest.BoeingPoc, opt => opt.MapFrom(src => src.BoeingPoc.Name))
					.ForMember(dest => dest.BoeingPocDisplayName, opt => opt.MapFrom(src => AutoMapperConfiguration.Mapper.Map<PartyEntity, Models.CrisisManagementTeam.PartyModel>(src.BoeingPoc).DisplayName))
					.ForMember(dest => dest.EngineeringManager, opt => opt.MapFrom(src => src.EngineeringManager.Name))
					.ForMember(dest => dest.EngineeringManagerDisplayName, opt => opt.MapFrom(src => AutoMapperConfiguration.Mapper.Map<PartyEntity, Models.CrisisManagementTeam.PartyModel>(src.EngineeringManager).DisplayName))
					.ForMember(dest => dest.Facilitator, opt => opt.MapFrom(src => src.Facilitator.Name))
					.ForMember(dest => dest.FacilitatorDisplayName, opt => opt.MapFrom(src => AutoMapperConfiguration.Mapper.Map<PartyEntity, Models.CrisisManagementTeam.PartyModel>(src.Facilitator).DisplayName))
					.ForMember(dest => dest.References, opt => opt.Ignore())
					.ForMember(dest => dest.IntegrityProgramDisplayName, opt => opt.Ignore())
					.ForMember(dest => dest.Originator, opt => opt.MapFrom(src => src.Originator.Name))
					.ForMember(dest => dest.OriginatorDisplayName, opt => opt.MapFrom(src => AutoMapperConfiguration.Mapper.Map<PartyEntity, Models.CrisisManagementTeam.PartyModel>(src.Originator).DisplayName))
					.ForMember(dest => dest.ProjectManager, opt => opt.MapFrom(src => src.ProjectManager.Name))
					.ForMember(dest => dest.ProjectManagerDisplayName, opt => opt.MapFrom(src => AutoMapperConfiguration.Mapper.Map<PartyEntity, Models.CrisisManagementTeam.PartyModel>(src.ProjectManager).DisplayName))
					.ForMember(dest => dest.SpoPoc, opt => opt.MapFrom(src => src.SpoPoc.Name))
					.ForMember(dest => dest.SpoPocDisplayName, opt => opt.MapFrom(src => AutoMapperConfiguration.Mapper.Map<PartyEntity, Models.CrisisManagementTeam.PartyModel>(src.SpoPoc).DisplayName))
					.AfterMap((src, dest) => dest.AircraftIds = src.CmtAircrafts.Select(e => e.AircraftId))
					.AfterMap((src, dest) => dest.Aircrafts = src.CmtAircrafts.Select(e => new AircraftModel(e.Aircraft)))
					.AfterMap((src, dest) => dest.ReferenceIds = src.CmtReferences.Select(e => e.ReferenceId))
					.AfterMap((src, dest) => dest.References = src.CmtReferences.Select(e => AutoMapperConfiguration.Mapper.Map<ReferenceEntity, ReferenceModel>(e.Reference)))
					.AfterMap((src, dest) => dest.DefReps = src.CmtReferences
						.Where(e => e.Reference.ReferenceCategory.Name == Constants.CrisisManagementTeam.Reference.Category.Dr
							&& e.Reference.ReferenceCategory.Type == Constants.CrisisManagementTeam.Reference.Type.Reference)
						.Select(e => AutoMapperConfiguration.Mapper.Map<ReferenceEntity, ReferenceModel>(e.Reference)))
					.PreserveReferences();
				cfg.CreateMap<CrisisManagementTeamModel, CrisisManagementTeamEntity>()
					.ForMember(dest => dest.ClosureDate, opt => opt.ConvertUsing(new UtcNullableDateTimeConverter()))
					.ForMember(dest => dest.CmtInitDate, opt => opt.ConvertUsing(new UtcNullableDateTimeConverter()))
					.ForMember(dest => dest.CmtAircrafts, opt => opt.Ignore())
					.ForMember(dest => dest.CmtReferences, opt => opt.Ignore())
					.ForMember(dest => dest.DowngradeDate, opt => opt.ConvertUsing(new UtcNullableDateTimeConverter()))
					.ForMember(dest => dest.BoeingPoc, opt => opt.Ignore())
					.ForMember(dest => dest.EngineeringManager, opt => opt.Ignore())
					.ForMember(dest => dest.Facilitator, opt => opt.Ignore())
					.ForMember(dest => dest.Originator, opt => opt.Ignore())
					.ForMember(dest => dest.ProjectManager, opt => opt.Ignore())
					.ForMember(dest => dest.SpoPoc, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<CriterionEntity, CriterionNodeModel>()
					.ForMember(dest => dest.Criteria, opt => opt.Ignore())
					.ForMember(dest => dest.Value, opt => opt.MapFrom(src => src.ValueRaw))
					.ForMember(dest => dest.ValueType, opt => opt.MapFrom(src => src.ValueTypeRaw))
					.PreserveReferences();
				cfg.CreateMap<CriterionGroupEntity, CriterionNodeModel>()
					.ForMember(dest => dest.Criteria, opt => opt.Ignore())
					.PreserveReferences();
				cfg.CreateMap<CriterionNodeEntity, CriterionNodeModel>()
					.ForMember(dest => dest.Criteria, opt => opt.Ignore())
					.PreserveReferences();
				cfg.CreateMap<CriterionNodeModel, CriterionGroupEntity>()
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());
				cfg.CreateMap<CriterionNodeModel, CriterionEntity>()
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<DataChangeEntity, DataChangeModel>();

				cfg.CreateMap<FirstPassModel, FirstPassEntity>()
					.BeforeMap((src, dest) => src.Rcn = src.Rcn.ToUpper())
					.ForMember(dest => dest.FirstPassCategory, opt => opt.MapFrom(src => src.DrCategory))
					.ForMember(dest => dest.FirstPassType, opt => opt.MapFrom(src => src.DrType))
					.ForMember(dest => dest.IsSubmitted, opt => opt.Ignore());

				cfg.CreateMap<FirstPassEntity, FirstPassModel>()
					.BeforeMap((src, dest) => src.Rcn = src.Rcn.ToUpper())
					.ForMember(dest => dest.DrCategory, opt => opt.MapFrom(src => src.FirstPassCategory))
					.ForMember(dest => dest.DrType, opt => opt.MapFrom(src => src.FirstPassType))
					.ForMember(dest => dest.SubmittedDate, opt => opt.ConvertUsing(new UtcNullableDateTimeConverter()))
					.PreserveReferences();

				cfg.CreateMap<FirstPassEntity, FailureDataEqaModel>()
					.BeforeMap((src, dest) => src.Rcn = src.Rcn.ToUpper())
					.ForMember(dest => dest.DrType, opt => opt.MapFrom(src => src.FirstPassType))
					.ForMember(dest => dest.SubmittedDate, opt => opt.ConvertUsing(new UtcNullableDateTimeConverter()))
					.PreserveReferences();

				cfg.CreateMap<DefRepEntity, DefRepModel>()
					.ForMember(dest => dest.SubmittedDate, opt => opt.ConvertUsing(new UtcNullableDateTimeConverter()))
					.ForMember(dest => dest.CombinedDefReps, opt => opt.Ignore())
					.AfterMap((src, dest) => dest.CmtNumber = DefRepHelper.GetCmtEntity(src.Id)?.CmtNumber)
					.PreserveReferences();
				cfg.CreateMap<DefRepModel, DefRepEntity>()
					.BeforeMap((src, dest) => src.Rcn = src.Rcn.ToUpper())
					.BeforeMap((src, dest) => src.RefDes = string.IsNullOrEmpty(src.RefDes) ? src.RefDes : src.RefDes.ToUpper())
					.BeforeMap((src, dest) => src.Wuc = string.IsNullOrEmpty(src.Wuc) ? src.Wuc : src.Wuc.ToUpper())
					.ForMember(dest => dest.AssetManagerBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.BaseRorBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.BoeingCogBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.BoeingEngMgrBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.BoeingIntPgmLeadBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.C17DivisionEngineerBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.C17DivisionIlsmBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.C17DivisionIptName, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.C17DrFocalBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.CombinedDefReps, opt => opt.Ignore())
					.ForMember(dest => dest.DefRepParts, opt => opt.Ignore())
					.ForMember(dest => dest.DefRepUploads, opt => opt.Ignore())
					.ForMember(dest => dest.DmpmFocalBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.DrLeadBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.DrTeamFocalBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.FetsBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.FetsCoordinatorBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.FinalDispositions, opt => opt.Ignore())
					.ForMember(dest => dest.GoldFocalBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.HbRorBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.HmbCoordinatorBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.IsFromDris, opt => opt.Ignore())
					.ForMember(dest => dest.LbSedaMpeBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.MipImplementationBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.MipProjectManagerBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.MipReviewBoardBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.ParentDefRep, opt => opt.Ignore())
					.ForMember(dest => dest.PartTasks, opt => opt.Ignore())
					.ForMember(dest => dest.PcrCoordinatorBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.PostAwardProcurementAgentBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.ProcurementAgentBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.ProgramManagerBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.RecCorrActions, opt => opt.Ignore())
					.ForMember(dest => dest.RefAddInfos, opt => opt.Ignore())
					.ForMember(dest => dest.RefDes, opt => opt.MapFrom(src => src.RefDes.ToUpper()))
					.ForMember(dest => dest.RetrofitProjectMgrBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.RmaBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.RootCauseFindings, opt => opt.Ignore())
					.ForMember(dest => dest.RorAdminBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.RorFocalBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.RorManagerBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.SdcCoordinatorBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.ShipTos, opt => opt.Ignore())
					.ForMember(dest => dest.SourceDefRepParts, opt => opt.Ignore())
					.ForMember(dest => dest.StatementOfWorks, opt => opt.Ignore())
					.ForMember(dest => dest.SupplySupportBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.TechPubCoordinatorBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserAssetManager, opt => opt.Ignore())
					.ForMember(dest => dest.UserBaseRor, opt => opt.Ignore())
					.ForMember(dest => dest.UserBoeingCog, opt => opt.Ignore())
					.ForMember(dest => dest.UserBoeingEngMgr, opt => opt.Ignore())
					.ForMember(dest => dest.UserBoeingIntPgmLead, opt => opt.Ignore())
					.ForMember(dest => dest.UserC17DivisionEngineer, opt => opt.Ignore())
					.ForMember(dest => dest.UserC17DivisionIlsm, opt => opt.Ignore())
					.ForMember(dest => dest.UserC17DrFocal, opt => opt.Ignore())
					.ForMember(dest => dest.UserDrLead, opt => opt.Ignore())
					.ForMember(dest => dest.UserDrTeamFocal, opt => opt.Ignore())
					.ForMember(dest => dest.UserFets, opt => opt.Ignore())
					.ForMember(dest => dest.UserFetsCoordinator, opt => opt.Ignore())
					.ForMember(dest => dest.UserGoldFocal, opt => opt.Ignore())
					.ForMember(dest => dest.UserHmbCoordinator, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserMipImplementation, opt => opt.Ignore())
					.ForMember(dest => dest.UserMipProjectManager, opt => opt.Ignore())
					.ForMember(dest => dest.UserMipReviewBoard, opt => opt.Ignore())
					.ForMember(dest => dest.UserPcrCoordinator, opt => opt.Ignore())
					.ForMember(dest => dest.UserPostAwardProcurementAgent, opt => opt.Ignore())
					.ForMember(dest => dest.UserProcurementAgent, opt => opt.Ignore())
					.ForMember(dest => dest.UserProgramManager, opt => opt.Ignore())
					.ForMember(dest => dest.UserRetrofitProjectMgr, opt => opt.Ignore())
					.ForMember(dest => dest.UserRma, opt => opt.Ignore())
					.ForMember(dest => dest.UserRorAdmin, opt => opt.Ignore())
					.ForMember(dest => dest.UserRorFocal, opt => opt.Ignore())
					.ForMember(dest => dest.UserRorManager, opt => opt.Ignore())
					.ForMember(dest => dest.UserSdcCoordinator, opt => opt.Ignore())
					.ForMember(dest => dest.UserTechPubCoordinator, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore())
					.ForMember(dest => dest.Workflows, opt => opt.Ignore())
					.ForMember(dest => dest.Worksheets, opt => opt.Ignore())
					.ForMember(dest => dest.Wuc, opt => opt.MapFrom(src => src.Wuc.ToUpper()));
				cfg.CreateMap<DefRepEntity, AwaitingSrrModel>()
					.ForMember(dest => dest.SubmittedDate, opt => opt.ConvertUsing(new UtcNullableDateTimeConverter()));
				cfg.CreateMap<DefRepEntity, DelinquentIn02StatusModel>()
					.ForMember(dest => dest.SubmittedDate, opt => opt.ConvertUsing(new UtcNullableDateTimeConverter()))
					.AfterMap((src, dest) => dest.CmtNumber = DefRepHelper.GetCmtEntity(src.Id)?.CmtNumber);
				cfg.CreateMap<DefRepEntity, DispositionWithMissingOrderModel>();
				cfg.CreateMap<DefRepEntity, DrAverageDaysModel>()
					.ForMember(dest => dest.SubmittedDate, opt => opt.ConvertUsing(new UtcNullableDateTimeConverter()));
				cfg.CreateMap<DefRepEntity, DrMipMetricModel>()
					.ForMember(dest => dest.DaysOpen, opt => opt.MapFrom(src => (int)DateTimeHelper.PstToday.Subtract(DateTimeHelper.ConvertToPst(src.SubmittedDate) ?? DateTimeHelper.PstToday).TotalDays))
					.ForMember(dest => dest.SubmittedDate, opt => opt.ConvertUsing(new UtcNullableDateTimeConverter()));
				cfg.CreateMap<DefRepEntity, OpenDrModel>()
					.ForMember(dest => dest.CmtNumber, opt => opt.Ignore())
					.ForMember(dest => dest.DaysOpen, opt => opt.MapFrom(src => Enumerable.Range(1, (int)DateTimeHelper.PstToday.Subtract(DateTimeHelper.ConvertToPst(src.SubmittedDate) ?? DateTimeHelper.PstToday).TotalDays).Select(x => (DateTimeHelper.ConvertToPst(src.SubmittedDate) ?? DateTimeHelper.PstToday).AddDays(x)).Count(x => x.DayOfWeek != DayOfWeek.Saturday && x.DayOfWeek != DayOfWeek.Sunday)))
					.ForMember(dest => dest.SubmittedDate, opt => opt.ConvertUsing(new UtcNullableDateTimeConverter()))
					.AfterMap((src, dest) => dest.CmtNumber = DefRepHelper.GetCmtEntity(src.Id)?.CmtNumber);
				cfg.CreateMap<DefRepEntity, DrPerformanceBackupModel>();
				cfg.CreateMap<DefRepEntity, DrPerformanceModel>();
				cfg.CreateMap<DefRepEntity, DrReceivedModel>()
					.ForMember(dest => dest.OpenRecommendedStatusCodeId, opt => opt.MapFrom(src => src.Workflows.FirstOrDefault(w => w.StatusCodeId == 0).RecommendedStatusCodeId))
					.ForMember(dest => dest.SubmittedDate, opt => opt.ConvertUsing(new UtcNullableDateTimeConverter()));
				cfg.CreateMap<DefRepEntity, DrUnderWarrantyModel>()
					.ForMember(dest => dest.Description, opt => opt.MapFrom(src => string.Join("<br/>", new string[] { src.ProblemDescription, src.SafetyAffect, src.SimilarDeficiencies, src.Recommendations }.Where(s => !string.IsNullOrEmpty(s)))))
					.ForMember(dest => dest.Part, opt => opt.MapFrom(src => src.DefRepParts.LastOrDefault(e => e.LinkType == Constants.LinkType.Original && e.State == Constants.DefRepPartState.Active).Part))
					.ForMember(dest => dest.Warranty, opt => opt.MapFrom(src => "Y"));
				cfg.CreateMap<DefRepEntity, FailureDataJdrsModel>();
				cfg.CreateMap<DefRepEntity, InitialResponseDueModel>()
					.ForMember(dest => dest.SubmittedDate, opt => opt.ConvertUsing(new UtcNullableDateTimeConverter()));
				cfg.CreateMap<DefRepEntity, InitialResponseMetricModel>()
					.ForMember(dest => dest.SubmittedDate, opt => opt.ConvertUsing(new UtcNullableDateTimeConverter()));
				cfg.CreateMap<DefRepEntity, InitialWorksheetModel>()
					.ForMember(dest => dest.SubmittedDate, opt => opt.ConvertUsing(new UtcNullableDateTimeConverter()));
				cfg.CreateMap<DefRepEntity, MipAverageDaysModel>();
				cfg.CreateMap<DefRepEntity, MissingResubmittalModel>();
				cfg.CreateMap<DefRepEntity, MyDrModel>()
					.BeforeMap((src, dest) => src.SubmittedDate = src.SubmittedDate?.Date)
					.ForMember(dest => dest.StatusCode, opt => opt.MapFrom(src => src.Workflows.FirstOrDefault(e => !e.EndDate.HasValue).StatusCode))
					.ForMember(dest => dest.StatusCodeId, opt => opt.MapFrom(src => src.Workflows.FirstOrDefault(e => !e.EndDate.HasValue).StatusCode.Id))
					.ForMember(dest => dest.Workflow, opt => opt.MapFrom(src => src.Workflows.FirstOrDefault(e => !e.EndDate.HasValue)));
				cfg.CreateMap<DefRepEntity, PcrWithOpenDrModel>()
					.ForMember(dest => dest.Pcr, opt => opt.MapFrom(src => src.RefAddInfos.FirstOrDefault().Value))
					.ForMember(dest => dest.SubmittedDate, opt => opt.ConvertUsing(new UtcNullableDateTimeConverter()));
				cfg.CreateMap<DefRepEntity, PendingC17ConcurrenceModel>();
				cfg.CreateMap<DefRepEntity, PendingTestHistoryRecordsModel>()
					.ForMember(dest => dest.SubmittedDate, opt => opt.ConvertUsing(new UtcNullableDateTimeConverter()));
				cfg.CreateMap<DefRepEntity, PreliminaryQuarterlyReviewAgendaModel>()
					.ForMember(dest => dest.IcnNumber, opt => opt.MapFrom(src => src.Jdrs.I480))
					.ForMember(dest => dest.JobOrderNumberList, opt => opt.MapFrom(src => string.Join(";", src.DefRepParts.LastOrDefault(e => e.LinkType == Constants.LinkType.Original && e.State == Constants.DefRepPartState.Active).Part.JobOrders.Select(jo => jo.Number))))
					.ForMember(dest => dest.MemberNumber, opt => opt.MapFrom(src => src.DefRepQuarterlyReviews.LastOrDefault().MemberNumber.ToString()))
					.ForMember(dest => dest.SupplierName, opt => opt.MapFrom(src => src.DefRepParts.LastOrDefault(e => e.LinkType == Constants.LinkType.Original && e.State == Constants.DefRepPartState.Active).Part.SupplierName.ToString()))
					.ForMember(dest => dest.PartNumber, opt => opt.MapFrom(src => src.DefRepParts.LastOrDefault(e => e.LinkType == Constants.LinkType.Original && e.State == Constants.DefRepPartState.Active).Part.PartNumber))
					.ForMember(dest => dest.PreviousMemberNumber, opt => opt.MapFrom(src => src.DefRepQuarterlyReviews.OrderByDescending(e => e.Id).Skip(1).Take(1).FirstOrDefault().MemberNumber.ToString()))
					.ForMember(dest => dest.SubmittedDate, opt => opt.ConvertUsing(new UtcNullableDateTimeConverter()));
				cfg.CreateMap<DefRepEntity, QRCombinePresentationsModel>()
					.ForMember(dest => dest.DefRepId, opt => opt.MapFrom(src => src.Id));
				cfg.CreateMap<DefRepEntity, QrPresentationModel>()
					.ForMember(dest => dest.DefRepId, opt => opt.MapFrom(src => src.Id))
					.ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.DefRepType))
					.AfterMap((src, dest) => dest.CmtNumber = DefRepHelper.GetCmtEntity(src.Id)?.CmtNumber);
				cfg.CreateMap<DefRepEntity, SupplierAtpModel>()
					.ForMember(dest => dest.DefRepId, opt => opt.MapFrom(src => src.Id));

				cfg.CreateMap<DefRepPartEntity, DefRepPartModel>()
					.PreserveReferences();
				cfg.CreateMap<DefRepPartModel, DefRepPartEntity>()
					.BeforeMap((src, dest) => src.CorrectedBoeingPartNumber = src.CorrectedBoeingPartNumber?.ToUpper())
					.BeforeMap((src, dest) => src.CorrectedPartNumber = src.CorrectedPartNumber?.ToUpper())
					.BeforeMap((src, dest) => src.CorrectedSerialNumber = src.CorrectedSerialNumber?.ToUpper())
					.ForMember(dest => dest.DefRep, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.SourceDefRep, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserStatedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<DefRepQuarterlyReviewEntity, DefRepQuarterlyReviewModel>();
				cfg.CreateMap<DefRepQuarterlyReviewEntity, NinetyDaysUpdateModel>()
					.ForMember(dest => dest.CurrentStatusCodeId, opt => opt.MapFrom(src => src.DefRep.CurrentStatusCodeId))
					.ForMember(dest => dest.DefRepId, opt => opt.MapFrom(src => src.DefRep.Id))
					.ForMember(dest => dest.HasPresentation, opt => opt.MapFrom(src => false))
					.ForMember(dest => dest.IptName, opt => opt.MapFrom(src => src.DefRep.IptName))
					.ForMember(dest => dest.Rcn, opt => opt.MapFrom(src => src.DefRep.Rcn))
					.ForMember(dest => dest.UserBoeingCog, opt => opt.MapFrom(src => src.DefRep.UserBoeingCog));
				cfg.CreateMap<DefRepQuarterlyReviewEntity, QRCombinePresentationsModel>()
					.ForMember(dest => dest.BoeingCogBemsId, opt => opt.MapFrom(src => src.DefRep.BoeingCogBemsId))
					.ForMember(dest => dest.C17DivisionEngineerBemsId, opt => opt.MapFrom(src => src.DefRep.C17DivisionEngineerBemsId))
					.ForMember(dest => dest.IntegrityProgram, opt => opt.MapFrom(src => src.DefRep.IntegrityProgram))
					.ForMember(dest => dest.IptName, opt => opt.MapFrom(src => src.DefRep.IptName))
					.ForMember(dest => dest.Rcn, opt => opt.MapFrom(src => src.DefRep.Rcn))
					.ForMember(dest => dest.Subject, opt => opt.MapFrom(src => src.DefRep.Subject));
				cfg.CreateMap<DefRepQuarterlyReviewEntity, QRPresentationUpdateModel>()
					.ForMember(dest => dest.CurrentStatusCodeId, opt => opt.MapFrom(src => src.DefRep.CurrentStatusCodeId))
					.ForMember(dest => dest.DefRepId, opt => opt.MapFrom(src => src.DefRep.Id))
					.ForMember(dest => dest.IptName, opt => opt.MapFrom(src => src.DefRep.IptName))
					.ForMember(dest => dest.Rcn, opt => opt.MapFrom(src => src.DefRep.Rcn))
					.ForMember(dest => dest.RecommendationId, opt => opt.MapFrom(src => src.DefRep.Workflows[src.DefRep.Workflows.Count-1].StatusCodeId))
					.ForMember(dest => dest.Subject, opt => opt.MapFrom(src => src.DefRep.Subject))
					.ForMember(dest => dest.UserBoeingCog, opt => opt.MapFrom(src => src.DefRep.UserBoeingCog))
					.ForMember(dest => dest.UserC17DrFocal, opt => opt.MapFrom(src => src.DefRep.UserC17DrFocal));
				cfg.CreateMap<DefRepQuarterlyReviewEntity, DefRepQuarterlyReviewSummaryModel>()
					.ForMember(dest => dest.QuarterlyReviewDate, opt => opt.MapFrom(src => DateTimeHelper.ConvertToUtc(src.QuarterlyReview.Date)))
					.ForMember(dest => dest.StatusCode, opt => opt.MapFrom(src => src.StatusCode.StatusDescription));
				cfg.CreateMap<DefRepQuarterlyReviewSummaryModel, DefRepQuarterlyReviewEntity>()
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<DefRepUploadModel, DefRepUploadEntity>()
					.ForMember(dest => dest.DefRep, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<DodAacEntity, DodAacModel>();
				cfg.CreateMap<DodAacModel, DodAacEntity>()
					.ForMember(dest => dest.ArchivedByBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<DrInfoEntity, AdrAndPicrModel>()
					.ForMember(dest => dest.Department, opt => opt.MapFrom(src => src.Dept))
					.ForMember(dest => dest.IptName, opt => opt.MapFrom(src => src.Ipt))
					.ForMember(dest => dest.IsDefRep, opt => opt.MapFrom(src => false))
					.ForMember(dest => dest.PartNumber, opt => opt.MapFrom(src => src.I170))
					.ForMember(dest => dest.Poc, opt => opt.MapFrom(src => src.Poc))
					.ForMember(dest => dest.Rcn, opt => opt.MapFrom(src => src.I2))
					.ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.SpoStatus))
					.ForMember(dest => dest.Subject, opt => opt.MapFrom(src => src.I20))
					.ForMember(dest => dest.SubmittedDate, opt => opt.MapFrom(src => DateTimeHelper.ConvertToUtc(src.RecDate.GetValueOrDefault())));

				cfg.CreateMap<DrInfoEntity, DrInfoModel>();

				cfg.CreateMap<DrMipCriteriaEntity, DrMipCriteriaModel>();
				cfg.CreateMap<DrMipCriteriaModel, DrMipCriteriaEntity>();

				cfg.CreateMap<DrMipTeamConcurEntity, DrMipTeamConcurModel>();
				cfg.CreateMap<DrMipTeamConcurModel, DrMipTeamConcurEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<DrReviewBoardConcurEntity, DrReviewBoardConcurModel>();
				cfg.CreateMap<DrReviewBoardConcurModel, DrReviewBoardConcurEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<DrTaskEntity, DefRepEntity>()
					.ForMember(dest => dest.ActiveContext, opt => opt.Ignore())
					.ForMember(dest => dest.AuditorToUse, opt => opt.Ignore())
					.ForMember(dest => dest.AuthorizerToUse, opt => opt.Ignore())
					.ForMember(dest => dest.ConcurrencyPredicateFactoryToUse, opt => opt.Ignore())
					.ForMember(dest => dest.Fields, opt => opt.Ignore())
					.ForMember(dest => dest.Id, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.IsDirty, opt => opt.Ignore())
					.ForMember(dest => dest.IsNew, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<DrTaskEntity, DrTaskModel>();
				cfg.CreateMap<DrTaskModel, DrTaskEntity>()
					.BeforeMap((src, dest) => src.PartNumber = src.PartNumber?.ToUpper())
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<ELMAHErrorEntity, ELMAHErrorModel>();
				cfg.CreateMap<ELMAHErrorModel, ELMAHErrorEntity>();

				cfg.CreateMap<EngMgrConcurEntity, EngMgrConcurModel>();
				cfg.CreateMap<EngMgrConcurModel, EngMgrConcurEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<ExternalReviewEntity, ExternalReviewModel>();
				cfg.CreateMap<ExternalReviewModel, ExternalReviewEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<EstablishCcnEntity, EstablishCcnModel>();
				cfg.CreateMap<EstablishCcnModel, EstablishCcnEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore());

				cfg.CreateMap<FailureAnalysisReportEntity, FailureAnalysisReportModel>();
				cfg.CreateMap<FailureAnalysisReportModel, FailureAnalysisReportEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<ReferenceEntity, ReferenceModel>()
					.ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.ReferenceCategory.DisplayName))
					.ForMember(dest => dest.CategoryDescription, opt => opt.MapFrom(src => src.ReferenceCategory.Description))
					.ForMember(dest => dest.Name, opt => opt.MapFrom(src => ReferenceModel.GetFullName(src)))
					.ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.ReferenceCategory.Type));
				cfg.CreateMap<ReferenceModel, ReferenceEntity>()
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<FinalDispositionEntity, FinalDispositionModel>();
				cfg.CreateMap<FinalDispositionModel, FinalDispositionEntity>()
					.ForMember(dest => dest.ArchivedByBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.DefRep, opt => opt.Ignore())
					.ForMember(dest => dest.DefRepId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.Part, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserArchivedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<FinalDispositionTaskEntity, FinalDispositionTaskModel>();
				cfg.CreateMap<FinalDispositionTaskModel, FinalDispositionTaskEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserStatedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<FixIdentified17TEntity, FixIdentified17TModel>();
				cfg.CreateMap<FixIdentified17TModel, FixIdentified17TEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<GenericEntity, GenericModel>();
				cfg.CreateMap<GenericModel, GenericEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<GoldFocalEntity, GoldFocalModel>();
				cfg.CreateMap<GoldFocalModel, GoldFocalEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<HeavyMaintBoardConcurEntity, HeavyMaintBoardConcurModel>();
				cfg.CreateMap<HeavyMaintBoardConcurModel, HeavyMaintBoardConcurEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<HeavyMaintBoardEntity, HeavyMaintBoardModel>();
				cfg.CreateMap<HeavyMaintBoardModel, HeavyMaintBoardEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<HighImpactIssueEntity, HighImpactIssueModel>();
				cfg.CreateMap<HighImpactIssueModel, HighImpactIssueEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<HolidayScheduleEntity, HolidayScheduleModel>();
				cfg.CreateMap<HolidayScheduleModel, HolidayScheduleEntity>()
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<InternalReviewEntity, InternalReviewModel>();
				cfg.CreateMap<InternalReviewModel, InternalReviewEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<JdrsEntity, JdrsModel>();
				cfg.CreateMap<JdrsModel, JdrsEntity>();

				cfg.CreateMap<JobOrderEntity, JobOrderModel>()
					.ForMember(dest => dest.Part, opt => opt.Ignore());
				cfg.CreateMap<JobOrderModel, JobOrderEntity>()
					.ForMember(dest => dest.FarToCog, opt => opt.ConvertUsing(new UtcNullableDateTimeConverter()))
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.SrrToCog, opt => opt.ConvertUsing(new UtcNullableDateTimeConverter()))
					.ForMember(dest => dest.SupplierAtp, opt => opt.ConvertUsing(new UtcNullableDateTimeConverter()))
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<LifeCycleStepEntity, LifeCycleStepModel>();
				cfg.CreateMap<LifeCycleStepModel, LifeCycleStepEntity>()
					.ForMember(dest => dest.ArchivedByBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.Role, opt => opt.Ignore())
					.ForMember(dest => dest.StatusCode, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<LookupEntity, LookupModel>();
				cfg.CreateMap<LookupModel, LookupEntity>()
					.ForMember(dest => dest.ArchivedByBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<MessageTemplateEntity, MessageTemplateModel>();
				cfg.CreateMap<MessageTemplateModel, MessageTemplateEntity>()
					.ForMember(dest => dest.ArchivedByBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UrlPattern, opt => opt.MapFrom(src => HttpUtility.UrlDecode(src.UrlPattern)))
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<MfdsEntity, MfdsModel>();
				cfg.CreateMap<MfdsModel, MfdsEntity>()
					.ForMember(dest => dest.Date, opt => opt.ConvertUsing(new UtcNullableDateTimeConverter()))
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<MicapPartEntity, MicapPartModel>();
				cfg.CreateMap<MicapPartModel, MicapPartEntity>()
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<MipRequirementBoardConcurEntity, MipRequirementBoardConcurModel>();
				cfg.CreateMap<MipRequirementBoardConcurModel, MipRequirementBoardConcurEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<MipRequirementBoardScheduledDateEntity, MipRequirementBoardScheduledDateModel>();
				cfg.CreateMap<MipRequirementBoardScheduledDateModel, MipRequirementBoardScheduledDateEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<MrbActionItemStatusEntity, MrbActionItemStatusModel>();
				cfg.CreateMap<MrbActionItemStatusModel, MrbActionItemStatusEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<ORD1Entity, GoldJobOrderModel>();
				cfg.CreateMap<ORD1Entity, JobOrderEntity>()
					.ForMember(dest => dest.ActiveContext, opt => opt.Ignore())
					.ForMember(dest => dest.AuditorToUse, opt => opt.Ignore())
					.ForMember(dest => dest.AuthorizerToUse, opt => opt.Ignore())
					.ForMember(dest => dest.BillOfLad, opt => opt.MapFrom(src => src.FRM5.B_BILL))
					.ForMember(dest => dest.ConcurrencyPredicateFactoryToUse, opt => opt.Ignore())
					.ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => src.CREATED_DOCDATE))
					.ForMember(dest => dest.Fields, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.IsDirty, opt => opt.Ignore())
					.ForMember(dest => dest.IsNew, opt => opt.Ignore())
					.ForMember(dest => dest.Item, opt => opt.MapFrom(src => src.PO_LINE))
					.ForMember(dest => dest.ModeOfTrans, opt => opt.MapFrom(src => src.FRM5.B_MODE))
					.ForMember(dest => dest.Number, opt => opt.MapFrom(src => src.ORDER_NO))
					.ForMember(dest => dest.OrderCloseDate, opt => opt.MapFrom(src => src.COMPLETED_DOCDATE))
					.ForMember(dest => dest.Part, opt => opt.Ignore())
					.ForMember(dest => dest.PartId, opt => opt.Ignore())
					.ForMember(dest => dest.PartRecBySup, opt => {
						opt.PreCondition(src => src.WIP1s.Any());
						opt.MapFrom(src => src.WIP1s.Max(e => e.CREATED_DOC_DATETIME));
					})
					.ForMember(dest => dest.PO, opt => opt.MapFrom(src => src.PO))
					.ForMember(dest => dest.RepairDate, opt => opt.MapFrom(src => src.COMPLETED_DATETIME))
					.ForMember(dest => dest.RepairECD, opt => opt.MapFrom(src => src.ORDV.VENDOR_EST_RET_DATE))
					.ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.STATUS))
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore())
					.ForMember(dest => dest.Validator, opt => opt.Ignore());

				cfg.CreateMap<PartEntity, PartModel>()
					.ForMember(dest => dest.RdpRank, opt => opt.MapFrom(src => src.ReadinessDriverProgram.Rank));
				cfg.CreateMap<PartModel, PartEntity>()
					.BeforeMap((src, dest) => src.BoeingPartNumber = src.BoeingPartNumber?.ToUpper())
					.BeforeMap((src, dest) => src.PartNumber = src.PartNumber?.ToUpper())
					.BeforeMap((src, dest) => src.SerialNumber = src.SerialNumber?.ToUpper())
					.ForMember(dest => dest.DefRepParts, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.PartTasks, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<PartTaskEntity, PartTaskModel>();
				cfg.CreateMap<PartTaskModel, PartTaskEntity>()
					.ForMember(dest => dest.AssetManagerBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.Part, opt => opt.Ignore())
					.ForMember(dest => dest.RorAdminBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.SourceDefRep, opt => opt.Ignore())
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserStatedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<PartyEntity, Models.CrisisManagementTeam.PartyModel>()
					.ForMember(dest => dest.BemsId, opt => opt.MapFrom(src => src.TagIsBemsId ? src.Tag : null));
				cfg.CreateMap<Models.CrisisManagementTeam.PartyModel, PartyEntity>()
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.Tag, opt => opt.MapFrom(src => src.BemsId))
					.ForMember(dest => dest.TagIsBemsId, opt => opt.MapFrom(src => !string.IsNullOrEmpty(src.BemsId)))
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<PartyEntity, Areas.Administration.Models.PartyModel>()
					.ForMember(dest => dest.References, opt => opt.MapFrom(src =>
						src.AircraftRecoveries.Select(r => new PartyReferenceModel() {
							Id = r.Id,
							Title = r.Title,
							EventType = r.GetType().Name.Replace(Entity, ""),
							RoleType = Constants.CrisisManagementTeam.Party.Type.Originator
						})
						.Union(src.BoeingPocCrisisManagementTeams.Select(r => new PartyReferenceModel() {
							Id = r.Id,
							Title = r.Title,
							EventType = r.GetType().Name.Replace(Entity, ""),
							RoleType = Constants.CrisisManagementTeam.Party.Type.BoeingPoc
						}))
						.Union(src.EngineeringManagerCrisisManagementTeams.Select(r => new PartyReferenceModel() {
							Id = r.Id,
							Title = r.Title,
							EventType = r.GetType().Name.Replace(Entity, ""),
							RoleType = Constants.CrisisManagementTeam.Party.Type.EngineeringManager
						}))
						.Union(src.FacilitatorCrisisManagementTeams.Select(r => new PartyReferenceModel() {
							Id = r.Id,
							Title = r.Title,
							EventType = r.GetType().Name.Replace(Entity, ""),
							RoleType = Constants.CrisisManagementTeam.Party.Type.Facilitator
						}))
						.Union(src.OriginatorCrisisManagementTeams.Select(r => new PartyReferenceModel() {
							Id = r.Id,
							Title = r.Title,
							EventType = r.GetType().Name.Replace(Entity, ""),
							RoleType = Constants.CrisisManagementTeam.Party.Type.Originator
						}))
						.Union(src.ProjectManagerCrisisManagementTeams.Select(r => new PartyReferenceModel() {
							Id = r.Id,
							Title = r.Title,
							EventType = r.GetType().Name.Replace(Entity, ""),
							RoleType = Constants.CrisisManagementTeam.Party.Type.ProjectManager
						}))
						.Union(src.SpoPocCrisisManagementTeams.Select(r => new PartyReferenceModel() {
							Id = r.Id,
							Title = r.Title,
							EventType = r.GetType().Name.Replace(Entity, ""),
							RoleType = Constants.CrisisManagementTeam.Party.Type.SpoPoc
						}))))
					.ForMember(dest => dest.Roles, opt => opt.MapFrom(src => src.PartyRoles.Select(r => AutoMapperConfiguration.Mapper.Map<PartyRoleEntity, PartyRoleModel>(r))))
					.ForMember(dest => dest.RoleIds, opt => opt.MapFrom(src => src.PartyRoles.Select(r => r.RoleId)));
				cfg.CreateMap<Areas.Administration.Models.PartyModel, PartyEntity>()
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<PartyRoleEntity, PartyRoleModel>()
					.ForMember(dest => dest.Party, opt => opt.Ignore())
					.ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.RoleId))
					.ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.CmtRole.Name));

				cfg.CreateMap<PermissionEntity, PermissionModel>();
				cfg.CreateMap<PermissionModel, PermissionEntity>()
					.ForMember(dest => dest.ArchivedByBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<PicrEntity, PicrModel>();

				cfg.CreateMap<ProcurementAgentEntity, ProcurementAgentModel>();
				cfg.CreateMap<ProcurementAgentModel, ProcurementAgentEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<PubChangeRequestEntity, PubChangeRequestModel>();
				cfg.CreateMap<PubChangeRequestModel, PubChangeRequestEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<PurchaseContractEntity, PurchaseContractModel>();
				cfg.CreateMap<PurchaseContractModel, PurchaseContractEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<QRPresentationNextStepsEntity, QRPresentationNextStepsModel>();
				cfg.CreateMap<QRPresentationNextStepsModel, QRPresentationNextStepsEntity>()
					.ForMember(dest => dest.Actual, opt => opt.ConvertUsing(new UtcNullableDateTimeConverter()))
					.ForMember(dest => dest.Ecd, opt => opt.ConvertUsing(new UtcNullableDateTimeConverter()))
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.StatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.StatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<QRPresentationTextEntryEntity, QRPresentationTextEntryModel>();
				cfg.CreateMap<QRPresentationTextEntryModel, QRPresentationTextEntryEntity>()
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<QRPresentationUploadEntity, QRPresentationUploadModel>();
				cfg.CreateMap<QRPresentationUploadModel, QRPresentationUploadEntity>()
					.ForMember(dest => dest.DefRepId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<QuarterlyReviewEntity, QuarterlyReviewModel>()
					.ForMember(dest => dest.ActionQty, opt => opt.MapFrom(src => src.DefRepQuarterlyReviews.Select(e => e.ActionItems.Count).Sum()))
					.ForMember(dest => dest.MbrQty, opt => opt.MapFrom(src => src.DefRepQuarterlyReviews.Count(e => e.MemberNumber.HasValue && e.MemberNumber > 0)))
					.ForMember(dest => dest.DrQty, opt => opt.MapFrom(src => src.DefRepQuarterlyReviews.Count));
				cfg.CreateMap<QuarterlyReviewModel, QuarterlyReviewEntity>()
					.ForMember(dest => dest.Date, opt => opt.MapFrom(src => DateTimeHelper.ConvertToUtc(src.Date.Date)))
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<PartReceivedEntity, PartReceivedModel>();
				cfg.CreateMap<PartReceivedModel, PartReceivedEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<PartSentEntity, PartSentModel>();
				cfg.CreateMap<PartSentModel, PartSentEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<PostAwardEntity, PostAwardModel>();
				cfg.CreateMap<PostAwardModel, PostAwardEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<RecCorrActionEntity, RecCorrActionModel>();
				cfg.CreateMap<RecCorrActionModel, RecCorrActionEntity>()
					.ForMember(dest => dest.DefRep, opt => opt.Ignore())
					.ForMember(dest => dest.DefRepId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.Part, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserArchivedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<RecCorrActionTaskEntity, RecCorrActionTaskModel>();
				cfg.CreateMap<RecCorrActionTaskModel, RecCorrActionTaskEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserStatedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<RefAddInfoEntity, RefAddInfoModel>();
				cfg.CreateMap<RefAddInfoModel, RefAddInfoEntity>()
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<RefAddInfoTaskEntity, RefAddInfoTaskModel>();
				cfg.CreateMap<RefAddInfoTaskModel, RefAddInfoTaskEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserStatedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<RepairReplacementCostEntity, RepairReplacementCostModel>();
				cfg.CreateMap<RepairReplacementCostModel, RepairReplacementCostEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<RequestForProposalEntity, RequestForProposalModel>();
				cfg.CreateMap<RequestForProposalModel, RequestForProposalEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<RequestForQuoteEntity, RequestForQuoteModel>();
				cfg.CreateMap<RequestForQuoteModel, RequestForQuoteEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<RmaEntity, RmaModel>()
					.ForMember(dest => dest.CurrentEndDate, opt => opt.ConvertUsing(new UtcNullableDateTimeConverter()))
					.ForMember(dest => dest.CurrentStartDate, opt => opt.ConvertUsing(new UtcNullableDateTimeConverter()))
					.ForMember(dest => dest.PriorEndDate, opt => opt.ConvertUsing(new UtcNullableDateTimeConverter()))
					.ForMember(dest => dest.PriorStartDate, opt => opt.ConvertUsing(new UtcNullableDateTimeConverter()));
				cfg.CreateMap<RmaModel, RmaEntity>()
					.ForMember(dest => dest.CurrentEndDate, opt => opt.ConvertUsing(new UtcNullableDateTimeConverter()))
					.ForMember(dest => dest.CurrentStartDate, opt => opt.ConvertUsing(new UtcNullableDateTimeConverter()))
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.PriorEndDate, opt => opt.ConvertUsing(new UtcNullableDateTimeConverter()))
					.ForMember(dest => dest.PriorStartDate, opt => opt.ConvertUsing(new UtcNullableDateTimeConverter()))
					.ForMember(dest => dest.RefDes, opt => opt.MapFrom(src => src.RefDes.ToUpper()))
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore())
					.ForMember(dest => dest.Wuc, opt => opt.MapFrom(src => src.Wuc.ToUpper()));

				cfg.CreateMap<RoleEntity, RoleModel>();
				cfg.CreateMap<RoleModel, RoleEntity>()
					.ForMember(dest => dest.ArchivedByBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<RolePermissionEntity, RolePermissionModel>()
					.ForMember(dest => dest.Key, opt => opt.MapFrom(src => Decimal.Parse($"{src.RoleId}.{src.PermissionId}")));
				cfg.CreateMap<RolePermissionModel, RolePermissionEntity>()
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<RootCauseFindingEntity, RootCauseFindingModel>();
				cfg.CreateMap<RootCauseFindingModel, RootCauseFindingEntity>()
					.ForMember(dest => dest.DefRepId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserArchivedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<RootCauseFindingTaskEntity, RootCauseFindingTaskModel>();
				cfg.CreateMap<RootCauseFindingTaskModel, RootCauseFindingTaskEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserStatedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<RorFocalEntity, RorFocalModel>();
				cfg.CreateMap<RorFocalModel, RorFocalEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<RorManagementEntity, RorManagementModel>();
				cfg.CreateMap<RorManagementModel, RorManagementEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<ScheduledTaskLogEntity, ScheduledTaskLogModel>();
				cfg.CreateMap<ScheduledTaskLogModel, ScheduledTaskLogEntity>()
					.ForMember(dest => dest.ErrorInfo, opt => opt.Ignore());

				cfg.CreateMap<ScheduledTaskEntity, ScheduledTaskModel>();
				cfg.CreateMap<ScheduledTaskModel, ScheduledTaskEntity>()
					.ForMember(dest => dest.ArchivedByBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.ScheduledTaskLogs, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserArchivedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<SedaVwThdbEntity, SedaVwThdbModel>()
					.ForMember(dest => dest.Date, opt => opt.MapFrom(src => DateTimeHelper.ConvertToPst(src.Date.GetValueOrDefault().Date).ToString("MM/dd/yyyy")));
				cfg.CreateMap<ShipToEntity, ShipToModel>();
				cfg.CreateMap<ShipToModel, ShipToEntity>()
					.ForMember(dest => dest.DefRep, opt => opt.Ignore())
					.ForMember(dest => dest.DefRepId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.Part, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserArchivedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<ShipToTaskEntity, ShipToTaskModel>();
				cfg.CreateMap<ShipToTaskModel, ShipToTaskEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserStatedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<SimpleDrawingChangeEntity, SimpleDrawingChangeModel>();
				cfg.CreateMap<SimpleDrawingChangeModel, SimpleDrawingChangeEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<SimpleDrawingChangeAddInfoEntity, SimpleDrawingChangeAddInfoModel>();
				cfg.CreateMap<SimpleDrawingChangeAddInfoModel, SimpleDrawingChangeAddInfoEntity>()
					.ForMember(dest => dest.EstimatedCorDate, opt => opt.ConvertUsing(new UtcDateTimeConverter()))
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<StatementOfWorkEntity, StatementOfWorkModel>();
				cfg.CreateMap<StatementOfWorkModel, StatementOfWorkEntity>()
					.ForMember(dest => dest.ArchivedByBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.DefRep, opt => opt.Ignore())
					.ForMember(dest => dest.DefRepId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<StatementOfWorkDetailEntity, StatementOfWorkDetailModel>()
					.ForMember(dest => dest.SkillCodes, opt => opt.MapFrom(src => src.SkillCodes.Split(';').Select(s => new Node() { text = s, value = s })));
				cfg.CreateMap<StatementOfWorkDetailModel, StatementOfWorkDetailEntity>()
					.ForMember(dest => dest.ArchivedByBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.SkillCodes, opt => opt.MapFrom(src => string.Join(";", src.SkillCodes.Select(m => m.value))))
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<StatementOfWorkTaskEntity, StatementOfWorkTaskModel>();
				cfg.CreateMap<StatementOfWorkTaskModel, StatementOfWorkTaskEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<StatementOfWorkDetailTaskEntity, StatementOfWorkDetailTaskModel>()
					.ForMember(dest => dest.SkillCodes, opt => opt.MapFrom(src => src.SkillCodes.Split(';').Select(s => new Node() { text = s, value = s })));
				cfg.CreateMap<StatementOfWorkDetailTaskModel, StatementOfWorkDetailTaskEntity>()
					.ForMember(dest => dest.SkillCodes, opt => opt.MapFrom(src => string.Join(";", src.SkillCodes.Select(m => m.value))))
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<StatementOfWorkTemplateEntity, StatementOfWorkTaskEntity>()
					.ForMember(dest => dest.ActiveContext, opt => opt.Ignore())
					.ForMember(dest => dest.AuditorToUse, opt => opt.Ignore())
					.ForMember(dest => dest.AuthorizerToUse, opt => opt.Ignore())
					.ForMember(dest => dest.ConcurrencyPredicateFactoryToUse, opt => opt.Ignore())
					.ForMember(dest => dest.Fields, opt => opt.Ignore())
					.ForMember(dest => dest.Id, opt => opt.Ignore())
					.ForMember(dest => dest.IsDirty, opt => opt.Ignore())
					.ForMember(dest => dest.IsNew, opt => opt.Ignore())
					.ForMember(dest => dest.Validator, opt => opt.Ignore());

				cfg.CreateMap<StatementOfWorkDetailTemplateEntity, StatementOfWorkDetailTaskEntity>()
					.ForMember(dest => dest.ActiveContext, opt => opt.Ignore())
					.ForMember(dest => dest.AuditorToUse, opt => opt.Ignore())
					.ForMember(dest => dest.AuthorizerToUse, opt => opt.Ignore())
					.ForMember(dest => dest.ConcurrencyPredicateFactoryToUse, opt => opt.Ignore())
					.ForMember(dest => dest.Fields, opt => opt.Ignore())
					.ForMember(dest => dest.Id, opt => opt.Ignore())
					.ForMember(dest => dest.IsDirty, opt => opt.Ignore())
					.ForMember(dest => dest.IsNew, opt => opt.Ignore())
					.ForMember(dest => dest.StatementOfWorkTaskId, opt => opt.Ignore())
					.ForMember(dest => dest.Validator, opt => opt.Ignore());

				cfg.CreateMap<StatusCodeEntity, StatusCodeModel>()
					.ForMember(dest => dest.DisplayColor, opt => opt.MapFrom(src => DefRepHelper.GetStatusDisplayColor(src.StatusDescription)))
					.ForMember(dest => dest.DisplayTextColor, opt => opt.MapFrom(src => DefRepHelper.GetStatusTextColor(src.StatusDescription)));
				cfg.CreateMap<StatusCodeModel, StatusCodeEntity>()
					.ForMember(dest => dest.ArchivedByBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<SubscriptionEntity, SubscriptionModel>()
					.ForMember(dest => dest.AssignedBases, opt => opt.MapFrom(src => src.AssignedBases.Split(';')))
					.ForMember(dest => dest.IntegrityPrograms, opt => opt.MapFrom(src => src.IntegrityPrograms.Split(';')))
					.ForMember(dest => dest.IptNames, opt => opt.MapFrom(src => src.IptNames.Split(';')));
				cfg.CreateMap<SubscriptionModel, SubscriptionEntity>()
					.ForMember(dest => dest.AssignedBases, opt => opt.MapFrom(src => string.Join(";", src.AssignedBases)))
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.IntegrityPrograms, opt => opt.MapFrom(src => string.Join(";", src.IntegrityPrograms)))
					.ForMember(dest => dest.IptNames, opt => opt.MapFrom(src => string.Join(";", src.IptNames)))
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.AfterMap((src, dest) => dest.AssignedBases = string.IsNullOrEmpty(dest.AssignedBases) ? null : dest.AssignedBases)
					.AfterMap((src, dest) => dest.IntegrityPrograms = string.IsNullOrEmpty(dest.IntegrityPrograms) ? null : dest.IntegrityPrograms)
					.AfterMap((src, dest) => dest.IptNames = string.IsNullOrEmpty(dest.IptNames) ? null : dest.IptNames);

				cfg.CreateMap<SummaryTotalEntity, SummaryTotalModel>();
				cfg.CreateMap<SummaryTotalModel, SummaryTotalEntity>()
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<SysIntConcurEntity, SysIntConcurModel>();
				cfg.CreateMap<SysIntConcurModel, SysIntConcurEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<TaskEntity, TaskModel>();
				cfg.CreateMap<TaskModel, TaskEntity>()
					.ForMember(dest => dest.AssignedBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.AssignedRoleId, opt => opt.Ignore())
					.ForMember(dest => dest.CompletedDate, opt => opt.Ignore())
					.ForMember(dest => dest.DefRepId, opt => opt.Ignore())
					.ForMember(dest => dest.DueDate, opt => opt.Ignore())
					.ForMember(dest => dest.ForecastDate, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.LifeCycleStep, opt => opt.Ignore())
					.ForMember(dest => dest.LifeCycleStepId, opt => opt.Ignore())
					.ForMember(dest => dest.PartTasks, opt => opt.Ignore())
					.ForMember(dest => dest.RevCode, opt => opt.Ignore())
					.ForMember(dest => dest.RoleAssigned, opt => opt.Ignore())
					.ForMember(dest => dest.StartDate, opt => opt.Ignore())
					.ForMember(dest => dest.StepOrder, opt => opt.Ignore())
					.ForMember(dest => dest.TaskUploads, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserAssigned, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore())
					.ForMember(dest => dest.Workflow, opt => opt.Ignore())
					.ForMember(dest => dest.WorkflowId, opt => opt.Ignore());

				cfg.CreateMap<TaskUploadEntity, TaskUploadModel>();
				cfg.CreateMap<TaskUploadModel, TaskUploadEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<TimeCompTechOrderEntity, TimeCompTechOrderModel>();
				cfg.CreateMap<TimeCompTechOrderModel, TimeCompTechOrderEntity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<TechPubAddInfo16Entity, TechPubAddInfo16Model>();
				cfg.CreateMap<TechPubAddInfo16Model, TechPubAddInfo16Entity>()
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<TechPub16Entity, TechPub16Model>();
				cfg.CreateMap<TechPub16Model, TechPub16Entity>()
					.ForMember(dest => dest.Task, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<UploadEntity, UploadModel>();
				cfg.CreateMap<UploadModel, UploadEntity>();

				cfg.CreateMap<UserEntity, UserModel>()
					.AfterMap((src, dest) => dest.RoleIds = src.UserRoles.Select(e => e.RoleId).AsEnumerable())
					.AfterMap((src, dest) => dest.Roles = src.UserRoles.Select(e => AutoMapperConfiguration.Mapper.Map<RoleEntity, RoleModel>(e.Role)).AsEnumerable());
				cfg.CreateMap<UserModel, UserEntity>()
					.ForMember(dest => dest.ArchivedByBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.BemsId, opt => opt.Ignore())
					.ForMember(dest => dest.DelegateBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.ManagerBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserDelegate, opt => opt.Ignore())
					.ForMember(dest => dest.UserManager, opt => opt.Ignore())
					.ForMember(dest => dest.UserRoles, opt => opt.Ignore());

				cfg.CreateMap<UserNotificationEntity, UserNotificationModel>();
				cfg.CreateMap<UserNotificationModel, UserNotificationEntity>()
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore());

				cfg.CreateMap<UserRoleEntity, UserRoleModel>();
				cfg.CreateMap<UserRoleModel, UserRoleEntity>()
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.Role, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<WorkflowEntity, DaysInStatusModel>()
					.ForMember(dest => dest.BoeingCogBemsId, opt => opt.MapFrom(src => src.DefRep.BoeingCogBemsId))
					.ForMember(dest => dest.DefRepCategoryId, opt => opt.MapFrom(src => src.DefRep.DefRepCategoryId))
					.ForMember(dest => dest.Department, opt => opt.MapFrom(src => src.DefRep.Department))
					.ForMember(dest => dest.EndDate, opt => opt.ConvertUsing(new UtcNullableDateConverter()))
					.ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.DefRepId))
					.ForMember(dest => dest.IntegrityProgram, opt => opt.MapFrom(src => src.DefRep.IntegrityProgram))
					.ForMember(dest => dest.IptName, opt => opt.MapFrom(src => src.DefRep.IptName))
					.ForMember(dest => dest.ProblemDescription, opt => opt.MapFrom(src => src.DefRep.ProblemDescription))
					.ForMember(dest => dest.Rcn, opt => opt.MapFrom(src => src.DefRep.Rcn))
					.ForMember(dest => dest.SibNumber, opt => opt.MapFrom(src => src.DefRep.SibNumber))
					.ForMember(dest => dest.Subject, opt => opt.MapFrom(src => src.DefRep.Subject))
					.ForMember(dest => dest.SubmittedDate, opt => opt.MapFrom(src => src.DefRep.SubmittedDate.Value))
					.ForMember(dest => dest.UserBoeingCog, opt => opt.MapFrom(src => src.DefRep.UserBoeingCog));

				cfg.CreateMap<WorkflowEntity, DrStatusTrackingModel>()
					.ForMember(dest => dest.BeginDate, opt => opt.ConvertUsing(new UtcDateConverter()))
					.ForMember(dest => dest.BoeingCogBemsId, opt => opt.MapFrom(src => src.DefRep.BoeingCogBemsId))
					.ForMember(dest => dest.CurrentStatusCodeId, opt => opt.MapFrom(src => src.DefRep.CurrentStatusCodeId))
					.ForMember(dest => dest.Department, opt => opt.MapFrom(src => src.DefRep.Department))
					.ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.DefRepId))
					.ForMember(dest => dest.IntegrityProgram, opt => opt.MapFrom(src => src.DefRep.IntegrityProgram))
					.ForMember(dest => dest.IptName, opt => opt.MapFrom(src => src.DefRep.IptName))
					.ForMember(dest => dest.Part, opt => opt.MapFrom(src => src.DefRep.DefRepParts.LastOrDefault(e => e.LinkType == Constants.LinkType.Original && e.State == Constants.DefRepPartState.Active).Part))
					.ForMember(dest => dest.ProblemDescription, opt => opt.MapFrom(src => src.DefRep.ProblemDescription))
					.ForMember(dest => dest.Rcn, opt => opt.MapFrom(src => src.DefRep.Rcn))
					.ForMember(dest => dest.RefDes, opt => opt.MapFrom(src => src.DefRep.RefDes))
					.ForMember(dest => dest.Subject, opt => opt.MapFrom(src => src.DefRep.Subject))
					.ForMember(dest => dest.SubmittedDate, opt => opt.MapFrom(src => src.DefRep.SubmittedDate.Value))
					.ForMember(dest => dest.UserBoeingCog, opt => opt.MapFrom(src => src.DefRep.UserBoeingCog))
					.ForMember(dest => dest.Wuc, opt => opt.MapFrom(src => src.DefRep.Wuc));

				cfg.CreateMap<WorkflowEntity, WorkflowModel>()
					.ForMember(dest => dest.DefRep, opt => opt.Ignore())
					.PreserveReferences();
				cfg.CreateMap<WorkflowModel, WorkflowEntity>()
					.ForMember(dest => dest.DefRep, opt => opt.Ignore())
					.ForMember(dest => dest.DefRepId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.Tasks, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());

				cfg.CreateMap<WorksheetTemplateEntity, WorksheetTemplateModel>();
				cfg.CreateMap<WorksheetTemplateModel, WorksheetTemplateEntity>()
					.ForMember(dest => dest.ArchivedByBemsId, opt => opt.ConvertUsing(new StringFormatter()))
					.ForMember(dest => dest.InsertedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.InsertedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedByBemsId, opt => opt.Ignore())
					.ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
					.ForMember(dest => dest.UserInsertedBy, opt => opt.Ignore())
					.ForMember(dest => dest.UserUpdatedBy, opt => opt.Ignore());
			};

			return action;
		}
	}

	/// <summary>
	///
	/// </summary>
	[ExcludeFromCodeCoverage]
	public class StringFormatter : IValueConverter<string, string> {

		public string Convert(string source, ResolutionContext context) => string.IsNullOrEmpty(source) ? null : source;
	}

	/// <summary>
	///
	/// </summary>
	[ExcludeFromCodeCoverage]
	public class UtcDateConverter : IValueConverter<DateTime, DateTime> {

		public DateTime Convert(DateTime source, ResolutionContext context) => DateTimeHelper.ConvertToUtc(source.Date);
	}

	/// <summary>
	///
	/// </summary>
	[ExcludeFromCodeCoverage]
	public class UtcDateTimeConverter : IValueConverter<DateTime, DateTime> {

		public DateTime Convert(DateTime source, ResolutionContext context) => DateTimeHelper.ConvertToUtc(source);
	}

	/// <summary>
	///
	/// </summary>
	[ExcludeFromCodeCoverage]
	public class UtcNullableDateConverter : IValueConverter<DateTime?, DateTime?> {

		public DateTime? Convert(DateTime? source, ResolutionContext context) => DateTimeHelper.ConvertToUtc(source?.Date);
	}

	/// <summary>
	///
	/// </summary>
	[ExcludeFromCodeCoverage]
	public class UtcNullableDateTimeConverter : IValueConverter<DateTime?, DateTime?> {

		public DateTime? Convert(DateTime? source, ResolutionContext context) => DateTimeHelper.ConvertToUtc(source);
	}
}