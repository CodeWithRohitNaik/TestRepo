using Boeing.DRWF.App.Areas.Administration.Models;
using Boeing.DRWF.App.Models;
using Boeing.DRWF.Data.Sql.DBSpecific;
using Boeing.DRWF.Data.Sql.EntityClasses;
using Boeing.DRWF.Data.Sql.HelperClasses;
using DocumentFormat.OpenXml.EMMA;
using iText.IO.Image;
using iText.Kernel.Colors;
using iText.Kernel.Events;
using iText.Kernel.Pdf.Canvas;
using iText.Layout;
using iText.Layout.Borders;
using iText.Layout.Element;
using iText.Layout.Properties;
using SD.LLBLGen.Pro.ORMSupportClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Hosting;

namespace Boeing.DRWF.App.Helpers {

	/// <summary>
	///
	/// </summary>
	public class ITextEvents : IEventHandler {
		private readonly QrPresentationModel _presentation;

		/// <summary>
		///
		/// </summary>
		/// <param name="model"></param>
		public ITextEvents(QrPresentationModel model) {
			_presentation = model;
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="model"></param>
		/// <returns></returns>
		public static KeyValuePair<DateTime, UserModel> GetMostRecentUpdated(QrPresentationModel model) {
			var updatedDates = new Dictionary<DateTime, UserModel>();
			var qrDate = model.UpdatedDate;
			if (model.CurrentStatuses.Any()) {
				var latestEntity = model.CurrentStatuses.OrderByDescending(e => e.UpdatedDate).FirstOrDefault();
				if (latestEntity != null && !updatedDates.ContainsKey(latestEntity.UpdatedDate)) {
					updatedDates.Add(latestEntity.UpdatedDate, latestEntity.UserUpdatedBy);
				}
			}
			if (model.CompletedSinceLastReviews.Any()) {
				var latestEntity = model.CompletedSinceLastReviews.OrderByDescending(e => e.UpdatedDate).FirstOrDefault();
				if (latestEntity != null && !updatedDates.ContainsKey(latestEntity.UpdatedDate)) {
					updatedDates.Add(latestEntity.UpdatedDate, latestEntity.UserUpdatedBy);
				}
			}
			if (model.NextSteps.Any()) {
				var latestEntity = model.NextSteps.OrderByDescending(e => e.UpdatedDate).FirstOrDefault();
				if (latestEntity != null && !updatedDates.ContainsKey(latestEntity.UpdatedDate)) {
					updatedDates.Add(latestEntity.UpdatedDate, latestEntity.UserUpdatedBy);
				}
			}
			if (!updatedDates.ContainsKey(qrDate)) {
				updatedDates.Add(qrDate, model.UserUpdatedBy);
			}
			var latestDate = updatedDates.FirstOrDefault(e => e.Key == updatedDates.Keys.Max());
			return latestDate;
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="model"></param>
		/// <returns></returns>
		public static bool IsPastECD(QrPresentationModel model) {
			var ecdDates = new List<DateTime>();
			var now = DateTimeHelper.PstNow;
			if (model.NextSteps.Any(e => e.Actual == null)) {
				model.NextSteps.Where(e => e.Actual == null).ToList().ForEach(e => {
					ecdDates.Add(e.Ecd.GetValueOrDefault());
				});
			}
			return ecdDates.Count != 0 && ecdDates.TrueForAll(e => e < now);
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="event"></param>
		public virtual void HandleEvent(Event @event) {
			var docEvent = (PdfDocumentEvent)@event;
			var pdfDoc = docEvent.GetDocument();
			var page = docEvent.GetPage();
			var pageNumber = pdfDoc.GetPageNumber(page);
			var pageSize = page.GetPageSize();
			var pdfCanvas = new PdfCanvas(page.NewContentStreamBefore(), page.GetResources(), pdfDoc);
			using (var canvas = new Canvas(pdfCanvas, pageSize)) {
				var c17Logo = new Image(ImageDataFactory.Create(HostingEnvironment.MapPath(@"~/Content/images/PresentationImages/C17LogoNoText.png")))
					.SetTextAlignment(TextAlignment.CENTER)
					.ScaleToFit(90, 90)
					.SetFixedPosition(25, 535);
				var c17LineSeperator = new Image(ImageDataFactory.Create(HostingEnvironment.MapPath(@"~/Content/images/PresentationImages/C17LineSeparator.png")))
					.SetTextAlignment(TextAlignment.CENTER)
					.ScaleToFit(600, 600)
					.SetFixedPosition(100, 540);
				var footer = new Table(new float[] { 50, 50 })
					.SetFixedLayout()
					.SetFixedPosition(25, 12, 700)
					.AddCell(GetUpdatedDate())
					.AddCell(NewFooterCell().SetTextAlignment(TextAlignment.LEFT).Add(new Paragraph($"Page {pageNumber} of {pdfDoc.GetNumberOfPages()}")));
				canvas.Add(GetHeader())
					.Add(GetHeaderTitle())
					.Add(GetHeaderServices())
					.Add(GetCMTNumber())
					.Add(GetSIBNumber())
					.Add(c17Logo)
					.Add(c17LineSeperator)
					//.Add(GetIPT())
					.Add(GetCOG())
					.Add(GetC17())
					.Add(GetIsNewDr())
					.Add(GetPreviousMbr())
					.Add(GetBase(_presentation))
					.Add(GetJDRSInputDate())
					.Add(GetDRInit())
					.Add(footer);
			}

			pdfCanvas.Release();
		}

		/// <summary>
		///
		/// </summary>
		/// <returns></returns>
		private static Cell NewFooterCell() {
			var cell = new Cell()
				.SetFontSize(8)
				.SetFontColor(DeviceRgb.BLACK)
				.SetBorder(Border.NO_BORDER);
			return cell;
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="model"></param>
		/// <returns></returns>
		private static Paragraph GetBase(QrPresentationModel model) {
			using (var drwfDataAccessAdapter = new DrwfDataAccessAdapter()) {
				var baseLookUpEntityCollection = new EntityCollection<BaseLookupEntity>();
				var dodAac = model.Rcn.Substring(0, 6);
				drwfDataAccessAdapter.FetchEntityCollection(baseLookUpEntityCollection, new RelationPredicateBucket(BaseLookupFields.DodAac == dodAac));
				var dodAacBase = baseLookUpEntityCollection.Any() ? baseLookUpEntityCollection[0].Name : string.Empty;
				var fusePnum = string.IsNullOrEmpty(model.Fuse) && string.IsNullOrEmpty(model.PNum) ? string.Empty : $"{ model.Fuse}/{ model.PNum}";

				var result = string.Empty;
				if (!string.IsNullOrEmpty(dodAacBase) && !string.IsNullOrEmpty(fusePnum)) {
					result = $"Base: {dodAacBase} - {fusePnum}";
				} else if (!string.IsNullOrEmpty(dodAacBase) && string.IsNullOrEmpty(fusePnum)) {
					result = $"Base: {dodAacBase}";
				} else if (string.IsNullOrEmpty(dodAacBase) && !string.IsNullOrEmpty(fusePnum)) {
					result = $"{fusePnum}";
				}
				return new Paragraph(result)
			   .SetTextAlignment(TextAlignment.RIGHT)
			   .SetFontSize(13)
			   .SetFixedPosition(480, 515, 285)
			   .SetFontColor(DeviceRgb.BLACK);
			}
		}

		/// <summary>
		///
		/// </summary>
		/// <returns></returns>
		private Paragraph GetCMTNumber() {
			var result = string.IsNullOrEmpty(_presentation.CmtNumber) ? string.Empty : $"CMT: {_presentation.CmtNumber}\n\n";
			if (string.IsNullOrEmpty(result) && _presentation.DefRep.CmtId.HasValue) {
				result = "FACT FINDING";
			}
			var paragraph = new Paragraph(result)
			.SetTextAlignment(TextAlignment.RIGHT)
			.SetMarginRight(25)
			.SetFontSize(8)
			.SetFontColor(DeviceRgb.RED)
			.SetBold()
			.SetFixedPosition(665, 585, 100);
			return paragraph;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		private Paragraph GetIsNewDr() {
			string result;
			var newDr = _presentation.NewDR;

			result = $"New DR: {newDr}";

			return new Paragraph(result)
			   .SetTextAlignment(TextAlignment.CENTER)
			   .SetFontSize(13)
			   .SetFixedPosition(125, 515, 600)
			   .SetBold()
			   .SetFontColor(DeviceRgb.BLACK);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		private Paragraph GetPreviousMbr() {
			string result;
			var defRepQuarterlyReviewEntityList = _presentation.DefRepQuarterlyReviews
				.Where(e => e.MemberNumber != null && e.QuarterlyReview?.Date != null)
				.OrderByDescending(e => e.QuarterlyReview.Date)
				.ToList();
			if (defRepQuarterlyReviewEntityList.Count >= 2) {
				var defRepQuarterlyReviewEntity = defRepQuarterlyReviewEntityList[1];
				result = $"Previous MBR Number: {defRepQuarterlyReviewEntity.MemberNumber}";
			} else
				result = "Previous MBR Number: ";

				return new Paragraph(result)
				   .SetTextAlignment(TextAlignment.CENTER)
				   .SetFontSize(13)
				   .SetFixedPosition(125, 500, 600)
				   .SetBold()
				   .SetFontColor(DeviceRgb.RED);
		}

		/// <summary>
		///
		/// </summary>
		/// <returns></returns>
		private Paragraph GetCOG() {
			string result;
			var cog = string.IsNullOrEmpty(_presentation.BoeingCogBemsId) ? string.Empty : _presentation.UserBoeingCog?.DisplayName;

			result = "Cog: ";
			if (!string.IsNullOrEmpty(cog)) {
				result = $"Cog: {cog}";
			}

			return new Paragraph(result)
			   .SetTextAlignment(TextAlignment.LEFT)
			   .SetFontSize(13)
			   .SetFixedPosition(25, 515, 600)
			   //.SetBold()
			   .SetFontColor(DeviceRgb.BLACK);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		private Paragraph GetC17() {
			string result;
			var c17 = string.IsNullOrEmpty(_presentation.C17DivisionEngineerBemsId) ? string.Empty : _presentation.UserC17DivisionEngineer?.DisplayName;

			result = string.Empty;
			if (!string.IsNullOrEmpty(c17)) {
				result = $"SPO / DCMA POC: {c17}";
			}

			return new Paragraph(result)
			   .SetTextAlignment(TextAlignment.LEFT)
			   .SetFontSize(13)
			   .SetFixedPosition(25, 500, 600)
			   //.SetBold()
			   .SetFontColor(DeviceRgb.BLACK);
		}

		/// <summary>
		///
		/// </summary>
		/// <returns></returns>
		private Paragraph GetDRInit() {
			var value = _presentation.DefRep.SubmittedDate?.ToString("MM/dd/yyyy");
			var paragraph = new Paragraph($"Boeing Received Date: {value}")
			.SetTextAlignment(TextAlignment.RIGHT)
			.SetFontSize(13)
			.SetFixedPosition(518, 485, 250)
			.SetFontColor(DeviceRgb.BLACK);
			return paragraph;
		}

		/// <summary>
		///
		/// </summary>
		/// <returns></returns>
		private Paragraph GetHeader() {
			string result;
			var mbrNumber = _presentation.DefRepQuarterlyReviews?.OrderByDescending(e => e.InsertedDate).FirstOrDefault()?.MemberNumber;
			var mbr = mbrNumber != null ? $"MBR {mbrNumber} - " : string.Empty;
			var cat = _presentation.DefRep.DefRepCategoryId;
			result = $"{mbr}{_presentation.Rcn} - {_presentation.Type}";
			return new Paragraph(result)
			   .SetTextAlignment(TextAlignment.CENTER)
			   .SetFontSize(20)
			   .SetFixedPosition(65, 577, 650)
			   .SetBold()
			   .SetFontColor(DeviceRgb.BLACK);
		}

		private Paragraph GetHeaderTitle() {
			string result;
			string title = !_presentation.Title.IsNullOrEmpty() ? (_presentation.Title.Length > 90 ? _presentation.Title.Substring(0, 90) + "..." : _presentation.Title) : string.Empty;
			result = $"{title}";
			return new Paragraph(result)
			   .SetTextAlignment(TextAlignment.CENTER)
			   .SetFontSize(14)
			   .SetFixedLeading(13)
			   .SetFixedPosition(95, 550, 620)
			   .SetBold()
			   .SetFontColor(DeviceRgb.BLACK);
		}

		private Paragraph GetHeaderServices() {
			Paragraph services = new Paragraph("C-17 Services")
				.SetFontSize(12)
				.SetBold()
				.SetFontColor(new DeviceRgb(60, 68, 222))
				.SetFixedPosition(450, 585, 300)
				.SetTextAlignment(TextAlignment.RIGHT);

			return services;
		}

		/// <summary>
		///
		/// </summary>
		/// <returns></returns>
		private Paragraph GetIPT() {
			string result;
			var value = _presentation.IptName;
			if (string.IsNullOrEmpty(_presentation.IptName)) {
				result = string.Empty;
			} else if (value == "SE-MEE") {
				result = "SE-Mechanical, Electrical, Electronic";
			} else if (value == "AV/AF") {
				result = "Air Frame IPT";
			} else if (value == "AFC") {
				result = "Avionics/Flight Controls IPT";
			} else if (value == "SE-ATS") {
				result = "SE - Automatic Test Systems IPT";
			} else if (value == "AV/MS") {
				result = "Mission Systems IPT";
			} else if (value == "QA") {
				result = "Support Systems IPT QA";
			} else if (value.StartsWith("AV/")) {
				result = "Air Vehicle Engineering IPT";
			} else {
				result = string.Empty;
			}
			return new Paragraph(result)
			   .SetFontSize(8)
			   .SetTextAlignment(TextAlignment.RIGHT)
			   .SetFixedPosition(615, 535, 150)
			   .SetFontColor(DeviceRgb.BLUE);
		}

		/// <summary>
		///
		/// </summary>
		/// <returns></returns>
		private Paragraph GetJDRSInputDate() {
			var value = _presentation.DefRep.JdrsInputDate?.ToString("MM/dd/yyyy");
			var paragraph = new Paragraph($"JDRS Input Date: {value}")
			.SetTextAlignment(TextAlignment.RIGHT)
			.SetFontSize(13)
			.SetFixedPosition(518, 500, 250)
			.SetFontColor(DeviceRgb.BLACK);
			return paragraph;
		}

		/// <summary>
		///
		/// </summary>
		/// <returns></returns>
		private Paragraph GetSIBNumber() {
			string result;
			result = string.IsNullOrEmpty(_presentation.SibNumber) ? string.Empty : $"SIB: {_presentation.SibNumber}";
			var paragraph = new Paragraph(result)
			.SetTextAlignment(TextAlignment.RIGHT)
			.SetMarginRight(25)
			.SetFontSize(8)
			.SetFontColor(DeviceRgb.RED)
			.SetBold()
			.SetFixedPosition(665, 585, 100);
			return paragraph;
		}

		/// <summary>
		///
		/// </summary>
		/// <returns></returns>
		private Cell GetUpdatedDate() {
			var updatedDate = GetMostRecentUpdated(_presentation).Key.ToString("MM/dd/yyyy");
			var cell = NewFooterCell()
				.SetTextAlignment(TextAlignment.LEFT)
				.SetFontSize(10)
				.SetBold()
				.SetFontColor(DeviceRgb.BLUE)
				.SetPaddingLeft(25);
			cell.Add(new Paragraph("Updated as of: " + updatedDate));
			return cell;
		}
	}
}