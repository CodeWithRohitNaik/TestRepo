using Boeing.DRWF.App.Helpers;
using Boeing.DRWF.App.Infrastructure.Mapper;
using Boeing.DRWF.App.Models;
using Boeing.DRWF.Data.Sql;
using Boeing.DRWF.Data.Sql.EntityClasses;
using Boeing.DRWF.Data.Sql.HelperClasses;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using SD.LLBLGen.Pro.ORMSupportClasses;
using SD.LLBLGen.Pro.QuerySpec;
using System.Linq;
using System.Web.Mvc;

namespace Boeing.DRWF.App.Controllers {

	public class QRPresentationCrcRcnController : BaseController {
		private const string ModelDescription = "CRC/RCN";

		[HttpPost]
		[ValidateAntiForgeryToken]
		public JsonResult Create([Bind(Include = "DefRepId,Text")] QRPresentationTextEntryModel data) {
			try {
				if (data is null) {
					return Json(new {
						Message = "data is null",
						Success = false
					});
				}
				if (string.IsNullOrWhiteSpace(data.Text)) {
					return Json(new {
						Message = "CRC/RCN is required.",
						Success = false
					});
				}

				var predicateBucket = new RelationPredicateBucket(
					(QRPresentationTextEntryFields.DefRepId == data.DefRepId)
					.And(QRPresentationTextEntryFields.TextType == QrPresentationHelper.CrcRcnTextType)
				);
				var existingEntries = new EntityCollection<QRPresentationTextEntryEntity>();
				DrwfDataAccessAdapter.FetchEntityCollection(existingEntries, predicateBucket);
				var entity = new QRPresentationTextEntryEntity {
					DefRepId = data.DefRepId,
					Index = existingEntries.Count,
					Tab = false,
					Text = data.Text.Trim(),
					TextType = QrPresentationHelper.CrcRcnTextType,
					Visible = true
				};
				if (DrwfDataAccessAdapter.SaveEntity(entity)) {
					return Json(new {
						Data = AutoMapperConfiguration.Mapper.Map<QRPresentationTextEntryEntity, QRPresentationTextEntryModel>(entity),
						Message = $"{ModelDescription} Created",
						Success = true
					});
				}
				return Json(new {
					Message = $"{ModelDescription} Not Created",
					Success = false
				});
			} catch (System.Exception e) {
				return Json(new {
					e.Message,
					e.StackTrace,
					Success = false
				});
			}
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public JsonResult Destroy([Bind(Include = "Id,DefRepId")] QRPresentationTextEntryModel data) {
			try {
				if (data is null) {
					return Json(new {
						Message = "data is null",
						Success = false
					});
				}
				var predicateBucket = new RelationPredicateBucket(
					(QRPresentationTextEntryFields.Id == data.Id)
					.And(QRPresentationTextEntryFields.DefRepId == data.DefRepId)
					.And(QRPresentationTextEntryFields.TextType == QrPresentationHelper.CrcRcnTextType)
				);
				var entityCollection = new EntityCollection<QRPresentationTextEntryEntity>();
				DrwfDataAccessAdapter.FetchEntityCollection(entityCollection, predicateBucket, 1);
				var entity = entityCollection.FirstOrDefault();
				if (entity != null && DrwfDataAccessAdapter.DeleteEntity(entity)) {
					return Json(new {
						Data = data,
						Message = $"{ModelDescription} Deleted",
						Success = true
					});
				}
				return Json(new {
					Message = $"{ModelDescription} Not Deleted",
					Success = false
				});
			} catch (System.Exception e) {
				return Json(new {
					e.Message,
					e.StackTrace,
					Success = false
				});
			}
		}

		[HttpGet]
		public JsonResult Read([DataSourceRequest] DataSourceRequest dataSourceRequest, long defRepId) {
			try {
				var predicateBucket = new RelationPredicateBucket(
					(QRPresentationTextEntryFields.DefRepId == defRepId)
					.And(QRPresentationTextEntryFields.TextType == QrPresentationHelper.CrcRcnTextType)
					.And(QRPresentationTextEntryFields.Visible == true)
				);
				var entityCollection = new EntityCollection<QRPresentationTextEntryEntity>();
				DrwfDataAccessAdapter.FetchEntityCollection(
					entityCollection,
					predicateBucket,
					0,
					new SortExpression {
						QRPresentationTextEntryFields.Index.Ascending(),
						QRPresentationTextEntryFields.Id.Ascending()
					}
				);
				var results = entityCollection.Select(entity =>
					AutoMapperConfiguration.Mapper.Map<QRPresentationTextEntryEntity, QRPresentationTextEntryModel>(entity));
				return Json(results.ToDataSourceResult(dataSourceRequest), JsonRequestBehavior.AllowGet);
			} catch (System.Exception e) {
				return Json(new {
					e.Message,
					e.StackTrace,
					Success = false
				}, JsonRequestBehavior.AllowGet);
			}
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public JsonResult Update([Bind(Include = "Id,DefRepId,Text")] QRPresentationTextEntryModel data) {
			try {
				if (data is null) {
					return Json(new {
						Message = "data is null",
						Success = false
					});
				}
				if (string.IsNullOrWhiteSpace(data.Text)) {
					return Json(new {
						Message = "CRC/RCN is required.",
						Success = false
					});
				}

				var predicateBucket = new RelationPredicateBucket(
					(QRPresentationTextEntryFields.Id == data.Id)
					.And(QRPresentationTextEntryFields.DefRepId == data.DefRepId)
					.And(QRPresentationTextEntryFields.TextType == QrPresentationHelper.CrcRcnTextType)
				);
				var entityCollection = new EntityCollection<QRPresentationTextEntryEntity>();
				DrwfDataAccessAdapter.FetchEntityCollection(entityCollection, predicateBucket, 1);
				var entity = entityCollection.FirstOrDefault();
				if (entity is null) {
					return Json(new {
						Message = $"{ModelDescription} Not Found",
						Success = false
					});
				}

				entity.Text = data.Text.Trim();
				if (DrwfDataAccessAdapter.SaveEntity(entity, true)) {
					return Json(new {
						Data = AutoMapperConfiguration.Mapper.Map<QRPresentationTextEntryEntity, QRPresentationTextEntryModel>(entity),
						Message = $"{ModelDescription} Updated",
						Success = true
					});
				}
				return Json(new {
					Message = $"{ModelDescription} Not Updated",
					Success = false
				});
			} catch (System.Exception e) {
				return Json(new {
					e.Message,
					e.StackTrace,
					Success = false
				});
			}
		}
	}
}
