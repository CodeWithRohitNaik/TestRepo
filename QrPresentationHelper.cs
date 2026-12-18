using Boeing.DRWF.App.Infrastructure.Mapper;
using Boeing.DRWF.App.Models;
using Boeing.DRWF.Data.Sql;
using Boeing.DRWF.Data.Sql.Common;
using Boeing.DRWF.Data.Sql.DBSpecific;
using Boeing.DRWF.Data.Sql.EntityClasses;
using Boeing.DRWF.Data.Sql.HelperClasses;
using Kendo.Mvc.Extensions;
using SD.LLBLGen.Pro.ORMSupportClasses;
using SD.LLBLGen.Pro.QuerySpec;
using System.Linq;

namespace Boeing.DRWF.App.Helpers {

	public static class QrPresentationHelper {
		public const string SpoCogConcurrenceObtainedTextType = "SpoCogConcurrenceObtained";
		public const string CrcRcnTextType = "CrcRcn";

		/// <summary>
		///
		/// </summary>
		/// <param name="drwfDataAccessAdapter"></param>
		/// <param name="entity"></param>
		/// <returns></returns>
		public static string GetMicapStatement(DrwfDataAccessAdapter drwfDataAccessAdapter, DefRepEntity entity) {
			if (entity is null) {
				return "No";
			}
			if (drwfDataAccessAdapter is null) {
				drwfDataAccessAdapter = new DrwfDataAccessAdapter();
			}
			if (entity.DefRepParts.Count == 0) {
				drwfDataAccessAdapter.FetchEntityCollection(entity.DefRepParts, entity.GetRelationInfoDefRepParts(), new PrefetchPath2(EntityType.DefRepPartEntity) { DefRepPartEntity.PrefetchPathPart });
			}
			var defRepPartEntity = entity.DefRepParts.FirstOrDefault(p => (p.LinkType == Constants.LinkType.Original) && (p.State == Constants.DefRepPartState.Active));
			if (defRepPartEntity is null) {
				return "No";
			}
			if (defRepPartEntity.Part is null) {
				defRepPartEntity.Part = drwfDataAccessAdapter.FetchNewEntity<PartEntity>(defRepPartEntity.GetRelationInfoPart());
			}
			var partEntity = defRepPartEntity.Part;
			if (partEntity is null) {
				return "No";
			}
			var micapPartEntityCollection = new EntityCollection<MicapPartEntity>();
			drwfDataAccessAdapter.FetchEntityCollection(micapPartEntityCollection, new RelationPredicateBucket(
				(MicapPartFields.TailNumber == entity.TailNumber)
				.Or(MicapPartFields.PartNumber == partEntity.PartNumber)
				.AddWithOr(MicapPartFields.NationalStockNumber == partEntity.BoeingNsn)), 1);
			var micapPartEntity = micapPartEntityCollection.FirstOrDefault();
			if (micapPartEntity is null) {
				return "No";
			}
			return $"\r\nDate Uploaded: {micapPartEntity.InsertedDate.Date:d}, MICAP Report number: {micapPartEntity.ReportNumber},\r\nUJC: {micapPartEntity.UrgencyJustificationCode}, SOS: F77, REQN#:{micapPartEntity.ReqNum}";
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="entity"></param>
		/// <returns></returns>
		public static QrPresentationModel ToQrPresentationModel(this DefRepEntity entity) {
			using (var drwfDataAccessAdapter = new DrwfDataAccessAdapter()) {
				var model = AutoMapperConfiguration.Mapper.Map<DefRepEntity, QrPresentationModel>(entity);
				var aircraftEntityCollection = new EntityCollection<AircraftEntity>();
				var tailNumber = string.Empty;
				switch (entity.TailNumber.Length) {
					case 6:
						tailNumber = $"{entity.TailNumber.Substring(0, 2)}0{entity.TailNumber.Substring(2, 4)}";
						break;

					case 7:
						tailNumber = $"{entity.TailNumber.Substring(0, 2)}00{entity.TailNumber.Substring(3, 4)}";
						break;

					case 8:
						tailNumber = entity.TailNumber;
						break;
				}
				drwfDataAccessAdapter.FetchEntityCollection(aircraftEntityCollection, new RelationPredicateBucket(AircraftFields.SerialNumber == tailNumber), 1);
				var aircraftEntity = aircraftEntityCollection.FirstOrDefault();
				model.DefRep = entity.ToModel(drwfDataAccessAdapter);
				model.DefRepQuarterlyReviews = entity.DefRepQuarterlyReviews
					.Select(e => AutoMapperConfiguration.Mapper.Map<DefRepQuarterlyReviewEntity, DefRepQuarterlyReviewModel>(e));
				model.CompletedSinceLastReviews = entity.QRPresentationTextEntries
					.Where(t => t.TextType == Constants.QuarterlyReview.TextEntryType.CompletedSinceLastReview)
					.Select(e => AutoMapperConfiguration.Mapper.Map<QRPresentationTextEntryEntity, QRPresentationTextEntryModel>(e));
				model.CurrentStatuses = entity.QRPresentationTextEntries
					.Where(t => t.TextType == Constants.QuarterlyReview.TextEntryType.CurrentStatus)
					.Select(e => AutoMapperConfiguration.Mapper.Map<QRPresentationTextEntryEntity, QRPresentationTextEntryModel>(e));
				model.CrcRcnEntries = entity.QRPresentationTextEntries
					.Where(t => t.TextType == CrcRcnTextType && t.Visible)
					.OrderBy(t => t.Index)
					.Select(e => AutoMapperConfiguration.Mapper.Map<QRPresentationTextEntryEntity, QRPresentationTextEntryModel>(e));
				model.Fuse = aircraftEntity?.FuseNumber?.ToString() ?? string.Empty;
				model.LongBeach = entity.DefRepParts.Any(e => e.State == Constants.DefRepPartState.Active && e.Part.LongBeach == true);
				model.Mbr = entity.DefRepQuarterlyReviews.OrderByDescending(e => e.QuarterlyReview.Date).FirstOrDefault()?.MemberNumber?.ToString() ?? string.Empty;
				model.MicapPartStatement = GetMicapStatement(drwfDataAccessAdapter, entity);
				model.NextSteps = entity.QRPresentationNextSteps.Select(e => AutoMapperConfiguration.Mapper.Map<QRPresentationNextStepsEntity, QRPresentationNextStepsModel>(e));
				model.Problem = entity.QRPresentationTextEntries.FirstOrDefault(p => p.TextType == Constants.QuarterlyReview.TextEntryType.Problem)?.Text
					?? entity.ProblemDescription;
				model.ProblemBrief = entity.QRPresentationTextEntries.FirstOrDefault(p => p.TextType == Constants.QuarterlyReview.TextEntryType.ProblemBrief)?.Text
					?? string.Empty;
				model.NewDR = entity.QRPresentationTextEntries.FirstOrDefault(p => p.TextType == Constants.QuarterlyReview.TextEntryType.NewDR)?.Text
					?? string.Empty;
				model.Recommendation = entity.QRPresentationTextEntries.FirstOrDefault(p => p.TextType == Constants.QuarterlyReview.TextEntryType.Recommendation)?.Text
					?? string.Empty;
				model.SpoCogConcurrenceObtained = entity.QRPresentationTextEntries.FirstOrDefault(p => p.TextType == SpoCogConcurrenceObtainedTextType)?.Text
					?? string.Empty;
				model.ClosureRecommendation = entity.QRPresentationTextEntries.FirstOrDefault(p => p.TextType == Constants.QuarterlyReview.TextEntryType.ClosureRecommendation)?.Text
					?? string.Empty;
				model.PNum = aircraftEntity?.CusDes ?? string.Empty;
				model.QrShowAllParts = entity.QRPresentationTextEntries.FirstOrDefault(t => t.TextType == Constants.QuarterlyReview.TextEntryType.ShowAllPart)?.Text == "True";
				model.RecommendedFixes = entity.QRPresentationTextEntries
					.Where(t => t.TextType == Constants.QuarterlyReview.TextEntryType.RecommendedFix)
					.Select(e => AutoMapperConfiguration.Mapper.Map<QRPresentationTextEntryEntity, QRPresentationTextEntryModel>(e));
				model.RootCauses = entity.QRPresentationTextEntries
					.Where(t => t.TextType == Constants.QuarterlyReview.TextEntryType.RootCause)
					.Select(e => AutoMapperConfiguration.Mapper.Map<QRPresentationTextEntryEntity, QRPresentationTextEntryModel>(e));
				model.Supplier = entity.DefRepParts.Any(e => e.State == Constants.DefRepPartState.Active && e.Part.Supplier == true);
				model.SupplierName = entity.DefRepParts.LastOrDefault(e => e.LinkType == Constants.LinkType.Original && e.State == Constants.DefRepPartState.Active)?.Part.SupplierName?.ToString() ?? string.Empty;
				model.Title = entity.QRPresentationTextEntries.FirstOrDefault(t => t.TextType == Constants.QuarterlyReview.TextEntryType.Title)?.Text ?? entity.Subject;
				model.UpdatedDate = entity.QRPresentationTextEntries.Select(e => e.UpdatedDate).LastOrDefault();
				model.UpdatedDate = ITextEvents.GetMostRecentUpdated(model).Key;
				model.Uploads = entity.QRPresentationUploads.Select(e => AutoMapperConfiguration.Mapper.Map<QRPresentationUploadEntity, QRPresentationUploadModel>(e));
				return model;
			}
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="drwfDataAccessAdapter"></param>
		/// <param name="entity"></param>
		/// <returns></returns>
		public static bool Update(DrwfDataAccessAdapter drwfDataAccessAdapter, DefRepEntity entity) {
			if (drwfDataAccessAdapter is null) {
				drwfDataAccessAdapter = new DrwfDataAccessAdapter();
			}
			if (entity is null) {
				return false;
			}
			if (entity.QRPresentationTextEntries.Count == 0) {
				drwfDataAccessAdapter.FetchEntityCollection(entity.QRPresentationTextEntries, entity.GetRelationInfoQRPresentationTextEntries());
			}
			if (entity.DefRepParts.Count == 0) {
				drwfDataAccessAdapter.FetchEntityCollection(entity.DefRepParts, entity.GetRelationInfoDefRepParts(), new PrefetchPath2(EntityType.DefRepPartEntity) { DefRepPartEntity.PrefetchPathPart });
			}
			var partEntity = entity.DefRepParts.FirstOrDefault(p => p.LinkType == Constants.LinkType.Original && p.State == Constants.DefRepPartState.Active)?.Part;
			if (partEntity != null) {
				using (var removedEntityCollection = new EntityCollection<QRPresentationTextEntryEntity>()) {
					entity.QRPresentationTextEntries.RemovedEntitiesTracker = removedEntityCollection;
					var qRPresentationRecommendedFixEntities = entity.QRPresentationTextEntries.Where(t => t.TextType == Constants.QuarterlyReview.TextEntryType.RecommendedFix);
					if (qRPresentationRecommendedFixEntities.Any()) {
						entity.QRPresentationTextEntries.RemoveRange(qRPresentationRecommendedFixEntities.Where(e => e.PartId is null).ToList());
					} else {
						drwfDataAccessAdapter.SaveEntity(new QRPresentationTextEntryEntity {
							DefRepId = entity.Id,
							PartId = partEntity.Id,
							Tab = false,
							Text = "Unknown at this time",
							TextType = Constants.QuarterlyReview.TextEntryType.RecommendedFix
						});
					}
					var qRPresentationRootCauseEntities = entity.QRPresentationTextEntries.Where(t => t.TextType == Constants.QuarterlyReview.TextEntryType.RootCause);
					if (qRPresentationRootCauseEntities.Any()) {
						entity.QRPresentationTextEntries.RemoveRange(qRPresentationRootCauseEntities.Where(e => e.PartId is null).ToList());
					} else {
						drwfDataAccessAdapter.SaveEntity(new QRPresentationTextEntryEntity {
							DefRepId = entity.Id,
							PartId = partEntity.Id,
							Tab = false,
							Text = "Unknown at this time",
							TextType = Constants.QuarterlyReview.TextEntryType.RootCause
						});
					}
					drwfDataAccessAdapter.DeleteEntityCollection(removedEntityCollection);
				}
			}
			if (!entity.QRPresentationTextEntries.Any(t => t.TextType == Constants.QuarterlyReview.TextEntryType.CompletedSinceLastReview)) {
				drwfDataAccessAdapter.SaveEntity(new QRPresentationTextEntryEntity {
					DefRepId = entity.Id,
					Tab = false,
					Text = "New DR",
					TextType = Constants.QuarterlyReview.TextEntryType.CompletedSinceLastReview
				});
			}
			if (!entity.QRPresentationTextEntries.Any(t => t.TextType == Constants.QuarterlyReview.TextEntryType.ShowAllPart)) {
				drwfDataAccessAdapter.SaveEntity(new QRPresentationTextEntryEntity {
					DefRepId = entity.Id,
					Tab = false,
					Text = "False",
					TextType = Constants.QuarterlyReview.TextEntryType.ShowAllPart
				});
			}
			return drwfDataAccessAdapter.SaveEntity(entity, true, true);
		}
	}
}