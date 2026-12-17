using Boeing.DRWF.App.Infrastructure.Mapper;
using Boeing.DRWF.App.Models;
using Boeing.DRWF.Data.Sql;
using Boeing.DRWF.Data.Sql.EntityClasses;
using Boeing.DRWF.Data.Sql.HelperClasses;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using SD.LLBLGen.Pro.ORMSupportClasses;
using SD.LLBLGen.Pro.QuerySpec;
using System;
using System.Linq;
using System.Web.Mvc;

namespace Boeing.DRWF.App.Controllers {

	/// <inheritdoc />
	/// <summary>
	/// </summary>
	public class QRPresentationNextStepsController : BaseController {
		private const string modelDescription = "Next Steps";
		private readonly PrefetchPath2 _prefetchPath;

		/// <summary>
		///
		/// </summary>
		public QRPresentationNextStepsController() {
			_prefetchPath = new PrefetchPath2(EntityType.QRPresentationNextStepsEntity);
			if (QRPresentationNextStepsEntity.PrefetchPathDefRep != null) {
				_prefetchPath.Add(QRPresentationNextStepsEntity.PrefetchPathDefRep);
			}
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="data"></param>
		/// <returns></returns>
		[HttpPost]
		[ValidateAntiForgeryToken]
		public JsonResult Create([Bind(Include = "Id,Actual,DefRepId,Description,Ecd,InsertedByBemsId,InsertedDate,Opr,HelpNeeded")] QRPresentationNextStepsModel data) {
			try {
				if (data is null) {
					return Json(new {
						Message = "data is null",
						Success = false
					});
				}
				if (!ModelState.IsValid) {
					return Json(new {
						Message = string.Join("\n", ModelState.Values.SelectMany(state => state.Errors).Select(error => error.ErrorMessage)),
						Success = false
					});
				}
				var entity = AutoMapperConfiguration.Mapper.Map<QRPresentationNextStepsModel, QRPresentationNextStepsEntity>(data);
				entity.State = QRPresentationNextStepsModel.ActiveState;
				entity.StatedByBemsId = User.Identity.Name;
				entity.StatedDate = DateTime.UtcNow;
				if (DrwfDataAccessAdapter.SaveEntity(entity, false, true)) {
					entity.UserUpdatedBy = DrwfDataAccessAdapter.FetchNewEntity<UserEntity>(entity.GetRelationInfoUserUpdatedBy());
					return Json(new {
						Data = AutoMapperConfiguration.Mapper.Map<QRPresentationNextStepsEntity, QRPresentationNextStepsModel>(entity),
						Message = "Record Created",
						Success = true
					});
				}
				return Json(new {
					Message = "Record Not Created",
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
		[HttpPost]
		[ValidateAntiForgeryToken]
		public JsonResult Destroy([Bind(Include = "Id")] QRPresentationNextStepsModel data) {
			try {
				if (data is null) {
					return Json(new {
						Message = "data is null",
						Success = false
					});
				}
				if (DrwfDataAccessAdapter.DeleteEntity(new QRPresentationNextStepsEntity(data.Id))) {
					return Json(new {
						Data = data,
						Message = $"{modelDescription} Deleted",
						Success = true
					});
				} else {
					return Json(new {
						Message = "No entity found with the specified Id",
						Success = false
					});
				}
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
		/// <param name="dataSourceRequest"></param>
		/// <param name="defRepId"></param>
		/// <returns></returns>
		[HttpGet]
		public JsonResult Read([DataSourceRequest] DataSourceRequest dataSourceRequest, int defRepId) {
			try {
				var predicateBucket = new RelationPredicateBucket(QRPresentationNextStepsFields.DefRepId == defRepId);
				var entityCollection = new EntityCollection<QRPresentationNextStepsEntity>();
				DrwfDataAccessAdapter.FetchEntityCollection(entityCollection, predicateBucket, _prefetchPath);
				var results = entityCollection.Select(e => AutoMapperConfiguration.Mapper.Map<QRPresentationNextStepsEntity, QRPresentationNextStepsModel>(e));
				return Json(results.ToDataSourceResult(dataSourceRequest), JsonRequestBehavior.AllowGet);
			} catch (Exception e) {
				return Json(new {
					e.Message,
					e.StackTrace,
					Success = false
				}, JsonRequestBehavior.AllowGet);
			}
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="data"></param>
		/// <returns></returns>
		[HttpPost]
		[ValidateAntiForgeryToken]
		public JsonResult Update([Bind(Include = "Id,Actual,DefRepId,Description,Ecd,InsertedByBemsId,InsertedDate,Opr,HelpNeeded,State")] QRPresentationNextStepsModel data) {
			try {
				if (data is null) {
					return Json(new {
						Message = "data is null",
						Success = false
					});
				}
				if (!ModelState.IsValid) {
					return Json(new {
						Message = string.Join("\n", ModelState.Values.SelectMany(state => state.Errors).Select(error => error.ErrorMessage)),
						Success = false
					});
				}
				if (data.State != QRPresentationNextStepsModel.ActiveState && data.State != QRPresentationNextStepsModel.ArchivedState) {
					return Json(new {
						Message = "Invalid Next Steps state.",
						Success = false
					});
				}
				var entity = new QRPresentationNextStepsEntity(data.Id);
				if (DrwfDataAccessAdapter.FetchEntity(entity, _prefetchPath)) {
					var stateChanged = entity.State != data.State;
					entity = AutoMapperConfiguration.Mapper.Map(data, entity);
					if (stateChanged) {
						entity.StatedByBemsId = User.Identity.Name;
						entity.StatedDate = DateTime.UtcNow;
					}
					if (DrwfDataAccessAdapter.SaveEntity(entity, true)) {
						return Json(new {
							Data = AutoMapperConfiguration.Mapper.Map<QRPresentationNextStepsEntity, QRPresentationNextStepsModel>(entity),
							Message = $"{modelDescription} Updated",
							Success = true
						});
					}
					return Json(new {
						Message = $"{modelDescription} Not Updated",
						Success = false
					});
				}
				return Json(new {
					Message = $"{modelDescription} Not Fetched",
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
	}
}