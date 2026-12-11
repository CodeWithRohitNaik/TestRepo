using Boeing.DRWF.App.Helpers;
using Boeing.DRWF.App.Infrastructure.Mapper;
using Boeing.DRWF.App.Models;
using Boeing.DRWF.Data.Sql;
using Boeing.DRWF.Data.Sql.Common;
using Boeing.DRWF.Data.Sql.EntityClasses;
using Boeing.DRWF.Data.Sql.HelperClasses;
using Kendo.Mvc.Extensions;
using SD.LLBLGen.Pro.ORMSupportClasses;
using SD.LLBLGen.Pro.QuerySpec;
using System;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;

namespace Boeing.DRWF.App.Controllers {

	/// <inheritdoc />
	/// <summary>
	/// </summary>
	public class QrPresentationController : BaseController {
		private static readonly string[] SpoCogConcurrenceObtainedOptions = {
			"Pending SPO Approval",
			"Pending DCMA Approval"
		};

		private readonly PrefetchPath2 _prefetchPath;

		///  <summary>
		///  </summary>
		public QrPresentationController() {
			_prefetchPath = new PrefetchPath2(EntityType.DefRepEntity);
			if (DefRepEntity.PrefetchPathUserBoeingCog != null) {
				_prefetchPath.Add(DefRepEntity.PrefetchPathUserBoeingCog);
			}
			if (DefRepEntity.PrefetchPathDefRepParts != null) {
				var defRepParts = _prefetchPath.Add(DefRepEntity.PrefetchPathDefRepParts);
				if (defRepParts != null && DefRepPartEntity.PrefetchPathPart != null) {
					defRepParts.SubPath.Add(DefRepPartEntity.PrefetchPathPart);
				}
			}
			if (DefRepEntity.PrefetchPathUserC17DivisionEngineer != null) {
				_prefetchPath.Add(DefRepEntity.PrefetchPathUserC17DivisionEngineer);
			}
			if (DefRepEntity.PrefetchPathUserC17DrFocal != null) {
				_prefetchPath.Add(DefRepEntity.PrefetchPathUserC17DrFocal);
			}
			if (DefRepEntity.PrefetchPathUserInsertedBy != null) {
				_prefetchPath.Add(DefRepEntity.PrefetchPathUserInsertedBy);
			}
			if (DefRepEntity.PrefetchPathUserUpdatedBy != null) {
				_prefetchPath.Add(DefRepEntity.PrefetchPathUserUpdatedBy);
			}
			if (DefRepEntity.PrefetchPathDefRepQuarterlyReviews != null) {
				var prefetchQuarterlyReviews = _prefetchPath.Add(DefRepEntity.PrefetchPathDefRepQuarterlyReviews);
				if (prefetchQuarterlyReviews != null && DefRepQuarterlyReviewEntity.PrefetchPathQuarterlyReview != null) {
					prefetchQuarterlyReviews.SubPath.Add(DefRepQuarterlyReviewEntity.PrefetchPathQuarterlyReview);
				}
			}
			if (DefRepEntity.PrefetchPathQRPresentationTextEntries != null) {
				_prefetchPath.Add(DefRepEntity.PrefetchPathQRPresentationTextEntries);
			}
			if (DefRepEntity.PrefetchPathQRPresentationNextSteps != null) {
				_prefetchPath.Add(DefRepEntity.PrefetchPathQRPresentationNextSteps);
			}
			if (DefRepEntity.PrefetchPathQRPresentationUploads != null) {
				_prefetchPath.Add(DefRepEntity.PrefetchPathQRPresentationUploads);
			}
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>
		[HttpGet]
		public ActionResult Edit(int id) {
			var entity = new DefRepEntity(id);
			if (DrwfDataAccessAdapter.FetchEntity(entity, _prefetchPath)) {
				var model = entity.ToQrPresentationModel();
				var prefetchPathUser = new PrefetchPath2(EntityType.UserEntity);
				if (UserEntity.PrefetchPathUserRoles != null) {
					var prefetchPathUserRoles = prefetchPathUser.Add(UserEntity.PrefetchPathUserRoles);
					if (prefetchPathUserRoles != null && UserRoleEntity.PrefetchPathRole != null) {
						prefetchPathUserRoles.SubPath.Add(UserRoleEntity.PrefetchPathRole);
					}
				}
				var userEntityCollection = new EntityCollection<UserEntity>();
				DrwfDataAccessAdapter.FetchEntityCollection(userEntityCollection, new RelationPredicateBucket(UserFields.ArchivedDate.IsNull()), 0, new SortExpression(UserFields.DisplayName.Ascending()), prefetchPathUser);
				var lookupEntityCollection = new EntityCollection<LookupEntity>();
				DrwfDataAccessAdapter.FetchEntityCollection(lookupEntityCollection, new RelationPredicateBucket(
						LookupFields.ArchivedDate.IsNull()
						.And(LookupFields.ParentGroup.In(
							Constants.Lookup.Global,
							Constants.Lookup.Opr
						))
					), 0, new SortExpression(LookupFields.Description.Ascending()));
				var quarterlyReviewEntityCollection = new EntityCollection<QuarterlyReviewEntity>();
				DrwfDataAccessAdapter.FetchEntityCollection(quarterlyReviewEntityCollection, null, 1, new SortExpression(QuarterlyReviewFields.Date.Descending()), null);
				model.ChartLocked = entity.DefRepQuarterlyReviews.Any(drqr => drqr.QuarterlyReviewId == quarterlyReviewEntityCollection.FirstOrDefault()?.Id) && lookupEntityCollection.First(e => e.ParentGroup == Constants.Lookup.Global && e.ChildGroup == Constants.Lookup.ChartsLocked).Value == "True";
				model.IsInRole = HttpContext.User.IsInRole(Constants.Roles.Administrator) || HttpContext.User.IsInRole(Constants.Roles.BoeingCog) || HttpContext.User.IsInRole(Constants.Roles.DrTeam) || HttpContext.User.IsInRole(Constants.Roles.MipProjectManager);
				ViewBag.BoeingCogList = userEntityCollection.Where(e => e.UserRoles.Any(ur => ur.Role.Name == Constants.Roles.BoeingCog) || model.BoeingCogBemsId == e.BemsId)
					.Select(e => new {
						text = e.DisplayName,
						value = e.BemsId.ToString(CultureInfo.InvariantCulture)
					});
				ViewBag.C17DivisionEngineerList = userEntityCollection.Where(e => e.UserRoles.Any(ur => ur.Role.Name == Constants.Roles.C17DivisionEngineer) || model.C17DivisionEngineerBemsId == e.BemsId)
					.Select(e => new {
						text = e.DisplayName,
						value = e.BemsId.ToString(CultureInfo.InvariantCulture)
					});
				ViewBag.C17DrFocalList = userEntityCollection.Where(e => e.UserRoles.Any(ur => ur.Role.Name == Constants.Roles.C17DrFocal) || model.C17DrFocalBemsId == e.BemsId)
					.Select(e => new {
						text = e.DisplayName,
						value = e.BemsId.ToString(CultureInfo.InvariantCulture)
					});
				ViewBag.ChartLocked = model.ChartLocked;
				ViewBag.IsInRole = model.IsInRole;
				ViewBag.OPRList = lookupEntityCollection.Where(e => e.ParentGroup == Constants.Lookup.Opr)
					.Select(e => new {
						text = e.Description,
						value = e.Value
					});
				ViewData.Add("DefRepId", id);
				var newDrOptions = new[]
				{
					new { Text = "Yes", Value = "Yes" },
					new { Text = "No",  Value = "No" }
				}.ToList();
				ViewBag.NewDrList = newDrOptions
					.Select(e => new {
						text = e.Text,
						value = e.Value
					});
				var recommendationOptions = new[]
				{
					new { Text = "Continue Investigation", Value = "Continue Investigation" },
					new { Text = "Close",  Value = "Close" }
				}.ToList();
				ViewBag.RecommendationList = recommendationOptions
					.Select(e => new {
						text = e.Text,
						value = e.Value
					});
				ViewBag.SpoCogConcurrenceObtainedList = SpoCogConcurrenceObtainedOptions
					.Select(value => new {
						text = value,
						value = value
					});
				return View(model);
			}
			return View();
		}

		/// <summary>
		///
		/// </summary>
		/// <returns></returns>
		[Authorize(Roles = "Administrator,DR Team")]
		[HttpGet]
		public override ActionResult Index() {
			return base.Index();
		}

		/// <summary>
		///
		/// </summary>
		/// <returns></returns>
		[HttpPost]
		[ValidateAntiForgeryToken]
		public JsonResult Lock() {
			return Json(new {
				Message = "Under Construction",
				Success = false
			});
		}

		/// <summary>
		///
		/// </summary>
		/// <returns></returns>
		[HttpPost]
		[ValidateAntiForgeryToken]
		public JsonResult ToggleShowAllParts(int defRepId, bool qrShowAllParts) {
			try {
				var entityCollection = new EntityCollection<QRPresentationTextEntryEntity>();
				DrwfDataAccessAdapter.FetchEntityCollection(
					entityCollection,
					new RelationPredicateBucket(
						(QRPresentationTextEntryFields.DefRepId == defRepId)
						.And(QRPresentationTextEntryFields.TextType == Constants.QuarterlyReview.TextEntryType.ShowAllPart)
					), 1);
				var entity = entityCollection.FirstOrDefault();
				if (entity is null) { //No entity found with the specified id
					return Json(new {
						Message = "Show all parts does not exist.",
						Success = false
					});
				}
				entity.Text = qrShowAllParts.ToString();
				if (DrwfDataAccessAdapter.SaveEntity(entity)) {
					return Json(new {
						Data = AutoMapperConfiguration.Mapper.Map<QRPresentationTextEntryEntity, QRPresentationTextEntryModel>(entity),
						Message = $"Quarterly Review Presentation Updated",
						Success = true
					});
				}
				return Json(new {
					Message = $"Quarterly Review Presentation Not Updated",
					Success = false
				});
			} catch (Exception e) {
				return Json(new {
					e.Message,
					e.StackTrace,
					Success = false
				});
			}
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="data"></param>
		/// <returns></returns>
		[Authorize(Roles = "Administrator,COG / QA,DR Team,MIP Project Manager")]
		[HttpPost]
		[ValidateAntiForgeryToken]
		public JsonResult Update([Bind(Include = "AssignedBase,BoeingCogBemsId,C17DivisionEngineerBemsId,C17DrFocalBemsId,ChartLocked,CmtNumber,CompletedSinceLastReviews,CurrentStatuses,Date,DefRepId,DefRepQuarterlyReviews,Fuse,InsertedByBemsId,InsertedDate,IptName,IsInRole,LongBeach,LongBeachPageNum,Mbr,MicapPartStatement,NextSteps,PNum,Problem,QrShowAllParts,Rcn,RecommendedFixes,RootCauses," +
			"SibNumber,Supplier,SupplierName,SupplierPageNum,Title,Type,UpdatedDate,Uploads,UserBoeingCog,UserC17DivisionEngineer,UserC17DrFocal,StatusQuo,StatusQuoDate,ProblemBrief,NewDR,Recommendation,SpoCogConcurrenceObtained,ClosureRecommendation")] QrPresentationModel data) {
			try {
				if (data is null) {
					return Json(new {
						Message = "data is null",
						Success = false
					});
				}
				if (!string.IsNullOrWhiteSpace(data.SpoCogConcurrenceObtained)
					&& !SpoCogConcurrenceObtainedOptions.Any(option => option == data.SpoCogConcurrenceObtained)) {
					ModelState.AddModelError(nameof(data.SpoCogConcurrenceObtained), "Select a valid SPO Cog Concurrence Obtained option.");
				}
				if (!ModelState.IsValid) {
					return Json(new {
						Message = string.Join("\n", ModelState.Values.SelectMany(state => state.Errors).Select(error => error.ErrorMessage)),
						Success = false
					});
				}
				var defRepEntity = new DefRepEntity(data.DefRepId);
				if (DrwfDataAccessAdapter.FetchEntity(defRepEntity, _prefetchPath)) {
					using (var removedEntityCollection = new EntityCollection<QRPresentationTextEntryEntity>()) {
						var entity = defRepEntity.QRPresentationTextEntries.FirstOrDefault(t => t.TextType == Constants.QuarterlyReview.TextEntryType.Title);
						if (entity != null) {
							if (data.Title == defRepEntity.Subject || string.IsNullOrEmpty(data.Title)) {
								removedEntityCollection.Add(entity);
								data.Title = defRepEntity.Subject;
							} else {
								entity.Text = data.Title;
								DrwfDataAccessAdapter.SaveEntity(entity);
							}
						} else if (data.Title != defRepEntity.Subject && !string.IsNullOrEmpty(data.Title)) {
							entity = new QRPresentationTextEntryEntity() {
								DefRepId = defRepEntity.Id,
								Tab = false,
								Text = data.Title,
								TextType = Constants.QuarterlyReview.TextEntryType.Title
							};
							DrwfDataAccessAdapter.SaveEntity(entity);
						} else {
							data.Title = defRepEntity.Subject;
						}
						var problemEntity = defRepEntity.QRPresentationTextEntries.FirstOrDefault(t => t.TextType == Constants.QuarterlyReview.TextEntryType.Problem);
						if (problemEntity != null) {
							if (data.Problem == defRepEntity.ProblemDescription || string.IsNullOrEmpty(data.Problem)) {
								removedEntityCollection.Add(problemEntity);
								data.Problem = defRepEntity.ProblemDescription;
							} else {
								problemEntity.Text = data.Problem;
								DrwfDataAccessAdapter.SaveEntity(problemEntity);
							}
						} else if (data.Problem != defRepEntity.ProblemDescription && !string.IsNullOrEmpty(data.Problem)) {
							problemEntity = new QRPresentationTextEntryEntity() {
								DefRepId = defRepEntity.Id,
								Tab = false,
								Text = data.Problem,
								TextType = Constants.QuarterlyReview.TextEntryType.Problem
							};
							DrwfDataAccessAdapter.SaveEntity(problemEntity);
						} else {
							data.Problem = defRepEntity.ProblemDescription;
						}
						var problemBriefEntity = defRepEntity.QRPresentationTextEntries.FirstOrDefault(t => t.TextType == Constants.QuarterlyReview.TextEntryType.ProblemBrief);
						if (problemBriefEntity != null) {
							if (string.IsNullOrEmpty(data.ProblemBrief)) {
								removedEntityCollection.Add(problemBriefEntity);
								data.ProblemBrief = string.Empty;
							} else {
								problemBriefEntity.Text = data.ProblemBrief;
								DrwfDataAccessAdapter.SaveEntity(problemBriefEntity);
							}
						} else if (!string.IsNullOrEmpty(data.ProblemBrief)) {
							problemBriefEntity = new QRPresentationTextEntryEntity() {
								DefRepId = defRepEntity.Id,
								Tab = false,
								Text = data.ProblemBrief,
								TextType = Constants.QuarterlyReview.TextEntryType.ProblemBrief
							};
							DrwfDataAccessAdapter.SaveEntity(problemBriefEntity);
						} else {
							data.ProblemBrief = string.Empty;
						}
						var newDrEntity = defRepEntity.QRPresentationTextEntries.FirstOrDefault(t => t.TextType == Constants.QuarterlyReview.TextEntryType.NewDR);
						if (newDrEntity != null) {
							if (string.IsNullOrEmpty(data.NewDR)) {
								removedEntityCollection.Add(newDrEntity);
								data.NewDR = string.Empty;
							} else {
								newDrEntity.Text = data.NewDR;
								DrwfDataAccessAdapter.SaveEntity(newDrEntity);
							}
						} else if (!string.IsNullOrEmpty(data.NewDR)) {
							newDrEntity = new QRPresentationTextEntryEntity() {
								DefRepId = defRepEntity.Id,
								Tab = false,
								Text = data.NewDR,
								TextType = Constants.QuarterlyReview.TextEntryType.NewDR
							};
							DrwfDataAccessAdapter.SaveEntity(newDrEntity);
						} else {
							data.NewDR = string.Empty;
						}
						var recommendationEntity = defRepEntity.QRPresentationTextEntries.FirstOrDefault(t => t.TextType == Constants.QuarterlyReview.TextEntryType.Recommendation);
						if (recommendationEntity != null) {
							if (string.IsNullOrEmpty(data.Recommendation)) {
								removedEntityCollection.Add(recommendationEntity);
								data.Recommendation = string.Empty;
							} else {
								recommendationEntity.Text = data.Recommendation;
								DrwfDataAccessAdapter.SaveEntity(recommendationEntity);
							}
						} else if (!string.IsNullOrEmpty(data.Recommendation)) {
							recommendationEntity = new QRPresentationTextEntryEntity() {
								DefRepId = defRepEntity.Id,
								Tab = false,
								Text = data.Recommendation,
								TextType = Constants.QuarterlyReview.TextEntryType.Recommendation
							};
							DrwfDataAccessAdapter.SaveEntity(recommendationEntity);
						} else {
							data.Recommendation = string.Empty;
						}
						var spoCogConcurrenceObtainedEntity = defRepEntity.QRPresentationTextEntries.FirstOrDefault(t => t.TextType == QrPresentationHelper.SpoCogConcurrenceObtainedTextType);
						if (spoCogConcurrenceObtainedEntity != null) {
							if (string.IsNullOrEmpty(data.SpoCogConcurrenceObtained)) {
								removedEntityCollection.Add(spoCogConcurrenceObtainedEntity);
								data.SpoCogConcurrenceObtained = string.Empty;
							} else {
								spoCogConcurrenceObtainedEntity.Text = data.SpoCogConcurrenceObtained;
								DrwfDataAccessAdapter.SaveEntity(spoCogConcurrenceObtainedEntity);
							}
						} else if (!string.IsNullOrEmpty(data.SpoCogConcurrenceObtained)) {
							spoCogConcurrenceObtainedEntity = new QRPresentationTextEntryEntity() {
								DefRepId = defRepEntity.Id,
								Tab = false,
								Text = data.SpoCogConcurrenceObtained,
								TextType = QrPresentationHelper.SpoCogConcurrenceObtainedTextType
							};
							DrwfDataAccessAdapter.SaveEntity(spoCogConcurrenceObtainedEntity);
						} else {
							data.SpoCogConcurrenceObtained = string.Empty;
						}
						var closureRecommendationEntity = defRepEntity.QRPresentationTextEntries.FirstOrDefault(t => t.TextType == Constants.QuarterlyReview.TextEntryType.ClosureRecommendation);
						if (closureRecommendationEntity != null) {
							if (string.IsNullOrEmpty(data.ClosureRecommendation)) {
								removedEntityCollection.Add(closureRecommendationEntity);
								data.ClosureRecommendation = string.Empty;
							} else {
								closureRecommendationEntity.Text = data.ClosureRecommendation;
								DrwfDataAccessAdapter.SaveEntity(closureRecommendationEntity);
							}
						} else if (!string.IsNullOrEmpty(data.ClosureRecommendation)) {
							closureRecommendationEntity = new QRPresentationTextEntryEntity() {
								DefRepId = defRepEntity.Id,
								Tab = false,
								Text = data.ClosureRecommendation,
								TextType = Constants.QuarterlyReview.TextEntryType.ClosureRecommendation
							};
							DrwfDataAccessAdapter.SaveEntity(closureRecommendationEntity);
						} else {
							data.ClosureRecommendation = string.Empty;
						}
						DrwfDataAccessAdapter.DeleteEntityCollection(removedEntityCollection);
					}
					if (data.StatusQuo != defRepEntity.StatusQuo || data.StatusQuoDate != defRepEntity.StatusQuoDate) {
						defRepEntity.StatusQuo = data.StatusQuo;
						defRepEntity.StatusQuoDate = data.StatusQuoDate;
						DrwfDataAccessAdapter.SaveEntity(defRepEntity);
					}
					return Json(new {
						Data = data,
						Message = "Presentation Saved",
						Success = true
					});
				}
				return Json(new {
					Message = "DefRep entity is null",
					Success = false
				});
			} catch (Exception e) {
				return Json(new {
					e.Message,
					RedirectUrl = Url.Action("InternalServerError", "Error"),
					e.StackTrace,
					Success = false
				});
			}
		}
	}
}