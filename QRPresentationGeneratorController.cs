using Boeing.DRWF.App.Helpers;
using Boeing.DRWF.App.Models;
using Boeing.DRWF.Data.Sql;
using Boeing.DRWF.Data.Sql.Common;
using Boeing.DRWF.Data.Sql.EntityClasses;
using Boeing.DRWF.Data.Sql.HelperClasses;
using iText.IO.Image;
using iText.Kernel.Colors;
using iText.Kernel.Events;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Kernel.Utils;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Borders;
using iText.Layout.Properties;
using Microsoft.Ajax.Utilities;
using SD.LLBLGen.Pro.ORMSupportClasses;
using SD.LLBLGen.Pro.QuerySpec;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Hosting;
using System.Web.Mvc;
using DocumentFormat.OpenXml.Drawing.Charts;

namespace Boeing.DRWF.App.Controllers {

	/// <inheritdoc />
	/// <summary>
	/// </summary>
	public class QRPresentationGeneratorController : BaseController {
		private readonly PrefetchPath2 _prefetchPath;

		/// <summary>
		///
		/// </summary>
		public QRPresentationGeneratorController() {
			_prefetchPath = new PrefetchPath2(EntityType.DefRepEntity);
			if (DefRepEntity.PrefetchPathCombinedDefReps != null) {
				_prefetchPath.Add(DefRepEntity.PrefetchPathCombinedDefReps);
			}
			if (DefRepEntity.PrefetchPathCurrentStatusCode != null) {
				_prefetchPath.Add(DefRepEntity.PrefetchPathCurrentStatusCode);
			}
			if (DefRepEntity.PrefetchPathDefRepParts != null) {
				var prefetchPathDefRepParts = _prefetchPath.Add(DefRepEntity.PrefetchPathDefRepParts);
				if (prefetchPathDefRepParts != null && DefRepPartEntity.PrefetchPathPart != null) {
					var prefetchPathPart = prefetchPathDefRepParts.SubPath.Add(DefRepPartEntity.PrefetchPathPart);
					if (prefetchPathPart != null && PartEntity.PrefetchPathReadinessDriverProgram != null) {
						prefetchPathPart.SubPath.Add(PartEntity.PrefetchPathReadinessDriverProgram);
					}
				}
			}
			if (DefRepEntity.PrefetchPathDefRepQuarterlyReviews != null) {
				var prefetchQuarterlyReviews = _prefetchPath.Add(DefRepEntity.PrefetchPathDefRepQuarterlyReviews);
				if (prefetchQuarterlyReviews != null && DefRepQuarterlyReviewEntity.PrefetchPathQuarterlyReview != null) {
					prefetchQuarterlyReviews.SubPath.Add(DefRepQuarterlyReviewEntity.PrefetchPathQuarterlyReview);
				}
			}
			if (DefRepEntity.PrefetchPathQRPresentationNextSteps != null) {
				_prefetchPath.Add(DefRepEntity.PrefetchPathQRPresentationNextSteps);
			}
			if (DefRepEntity.PrefetchPathQRPresentationTextEntries != null) {
				_prefetchPath.Add(DefRepEntity.PrefetchPathQRPresentationTextEntries);
			}
			if (DefRepEntity.PrefetchPathQRPresentationUploads != null) { //Expand upload
				var prefetchPathQRPresentationUploads = _prefetchPath.Add(DefRepEntity.PrefetchPathQRPresentationUploads);
				if (prefetchPathQRPresentationUploads != null && QRPresentationUploadEntity.PrefetchPathUpload != null) {
					prefetchPathQRPresentationUploads.SubPath.Add(QRPresentationUploadEntity.PrefetchPathUpload);
				}
			}
			if (DefRepEntity.PrefetchPathUserBoeingCog != null) {
				_prefetchPath.Add(DefRepEntity.PrefetchPathUserBoeingCog);
			}
			if (DefRepEntity.PrefetchPathUserInsertedBy != null) {
				_prefetchPath.Add(DefRepEntity.PrefetchPathUserInsertedBy);
			}
			if (DefRepEntity.PrefetchPathUserUpdatedBy != null) {
				_prefetchPath.Add(DefRepEntity.PrefetchPathUserUpdatedBy);
			}
			if (DefRepEntity.PrefetchPathUserC17DivisionEngineer != null) {
				_prefetchPath.Add(DefRepEntity.PrefetchPathUserC17DivisionEngineer);
			}
			if (DefRepEntity.PrefetchPathUserC17DrFocal != null) {
				_prefetchPath.Add(DefRepEntity.PrefetchPathUserC17DrFocal);
			}
			if (DefRepEntity.PrefetchPathWorkflows != null) {
				var prefetchPathWorkflows = _prefetchPath.Add(DefRepEntity.PrefetchPathWorkflows);
				if (prefetchPathWorkflows != null && WorkflowEntity.PrefetchPathStatusCode != null) {
					prefetchPathWorkflows.SubPath.Add(WorkflowEntity.PrefetchPathStatusCode);
				}
				if (prefetchPathWorkflows != null && WorkflowEntity.PrefetchPathRecommendedStatusCode != null) {
					prefetchPathWorkflows.SubPath.Add(WorkflowEntity.PrefetchPathRecommendedStatusCode);
				}
			}
		}

		/// <summary>
		/// GET: QRPresentationGenerator
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>
		[HttpGet]
		public ActionResult Create(int id) {
			var entity = new DefRepEntity(id);
			if (DrwfDataAccessAdapter.FetchEntity(entity, _prefetchPath)) {
				var qrPresentationModel = entity.ToQrPresentationModel();
				byte[] pdfBytes;
				MemoryStream stream;
				using (stream = new MemoryStream())
				using (var wri = new PdfWriter(stream))
				using (var pdf = new PdfDocument(wri))
				using (var document = new Document(pdf)) {
					pdf.AddEventHandler(PdfDocumentEvent.END_PAGE, new ITextEvents(qrPresentationModel));
					pdf.SetDefaultPageSize(PageSize.LETTER.Rotate());
					document.SetMargins(130, 25, 50, 25);
					//Body
					var partEntity = entity.DefRepParts.FirstOrDefault(e => e.LinkType == Constants.LinkType.Original)?.Part;
					var pageHasMarking = new Dictionary<int, bool>();
					AddDocElementsWithProprietary(qrPresentationModel, pdf, document, Constants.QuarterlyReview.Presentation.Other, pageHasMarking);
					document.Add(GetRecommendation(qrPresentationModel.Recommendation));
					string problemText = !string.IsNullOrEmpty(qrPresentationModel.ProblemBrief) ? qrPresentationModel.ProblemBrief : qrPresentationModel.Problem;
					problemText = problemText.Length > 700 ? problemText.Substring(0, 700): problemText;
					document.Add(GetProblem(TruncateProblem(problemText)));
					document.Add(GetChildDRs(entity.CombinedDefReps));
					Div leftDiv = new Div();
					leftDiv.Add(GetPartNumber(partEntity));
					if (!string.IsNullOrEmpty(entity.SmrCode))
						leftDiv.Add(GetSMRCode(entity));
					if (!string.IsNullOrEmpty(entity.SosCode))
						leftDiv.Add(GetSOSCode(entity));
					leftDiv.Add(GetSerialNumber(partEntity));
					leftDiv.Add(GetSupplierName(qrPresentationModel));
					leftDiv.Add(GetMicapPartStatement(qrPresentationModel));
					document.Add(leftDiv);
					if (entity.Workflows != null && entity.Workflows.Any()) {
						var lastWorkflow = entity.Workflows.OrderBy(x => x.Id).LastOrDefault();
						var status = string.Empty;
						var numberDays = 0;
						var recommendedStatus = string.Empty;
						if (lastWorkflow.StatusCode != null) {
							status = $"{lastWorkflow.StatusCode.Id.ToString("D2")} {lastWorkflow.StatusCode.Description}";
						}
						if (lastWorkflow.RecommendedStatusCode != null) {
							recommendedStatus = $"{lastWorkflow.RecommendedStatusCode.Id.ToString("D2")} {lastWorkflow.RecommendedStatusCode.Description}";
						}
						if (lastWorkflow.DaysOpen > 0) {
							numberDays = lastWorkflow.DaysOpen;
						}
						Table rightTable = new Table(new float[] { 3, 3 });
						rightTable.AddCell("Current Status");
						rightTable.AddCell($"{status} - {numberDays} days");
						rightTable.AddCell("Proposed Status");
						rightTable.AddCell(recommendedStatus);
						rightTable.AddCell("SPO Cog Concurrence Obtained?");
						rightTable.AddCell(qrPresentationModel.SpoCogConcurrenceObtained);
						rightTable.SetWidth(500);
						rightTable.SetMarginLeft(25);

						document.Add(rightTable);
					}

					document.Add(new AreaBreak(AreaBreakType.NEXT_PAGE));
					if (qrPresentationModel.Recommendation == "Close") {
						document.Add(NewSection("Basis for closure recommendation"));
						document.Add(GetClosureRecommendation(qrPresentationModel.ClosureRecommendation));
					}
					if (qrPresentationModel.RootCauses.Any()) {
						document.Add(NewSection("Root Cause/Finding"));
						AddDocElementsWithProprietary(qrPresentationModel, pdf, document, Constants.QuarterlyReview.Presentation.RootCauses, pageHasMarking, partEntity);
					}
					if (qrPresentationModel.RecommendedFixes.Any()) {
						document.Add(NewSection("Recommended Fix"));
						AddDocElementsWithProprietary(qrPresentationModel, pdf, document, Constants.QuarterlyReview.Presentation.RecommendedFixes, pageHasMarking, partEntity);
					}
					AddDocElementsWithProprietary(qrPresentationModel, pdf, document, Constants.QuarterlyReview.Presentation.Other, pageHasMarking);
					if (qrPresentationModel.CompletedSinceLastReviews.Any()) {
						document.Add(NewSection("Completed Since Last Review"));
						document.Add(GetCompletedSinceLastReview(qrPresentationModel));
					}
					if (qrPresentationModel.CurrentStatuses.Any()) {
						document.Add(NewSection($"Current Status: {GetCurrentStatusDaysElapsed(entity)}"));
						document.Add(GetCurrentStatus(qrPresentationModel));
					}
					AddDocElementsWithProprietary(qrPresentationModel, pdf, document, Constants.QuarterlyReview.Presentation.Other, pageHasMarking);
					document.Add(new AreaBreak(AreaBreakType.NEXT_PAGE));
					document.Add(NewSection("Demand rate based on the NSN"));
					document.Add(GetDemandRateNsn(entity));
					document.Add(GetTableDataCitation("NSL = Non-Stocked Listed"));
					document.Add(GetTableDataCitation("Source Data: Service Parts Management (SPM)"));
					document.Add(GetTableDataCitation($"Data pulled as of {DateTimeHelper.PstNow:MMMM yyyy}"));
					document.Add(NewSection("Spares Posture based on the NSN"));
					if (partEntity != null)
						document.Add(GetSparesPostureNsn(partEntity));
					AddCrcRcnEntries(document, qrPresentationModel);
					document.Add(new AreaBreak(AreaBreakType.NEXT_PAGE));
					if (qrPresentationModel.NextSteps.Any()) {
						document.Add(NewSection("Next Step"));
						document.Add(GetNextSteps(qrPresentationModel));
					}
					AddDocElementsWithProprietary(qrPresentationModel, pdf, document, Constants.QuarterlyReview.Presentation.Other, pageHasMarking);
					GetUploadImages(qrPresentationModel, document);
				}
				pdfBytes = stream.ToArray();
				return File(pdfBytes, "application/pdf", entity.Rcn + ".pdf");
			}
			return default;
		}

		/// <summary>
		/// GET: QRPresentationGenerator
		/// </summary>
		/// <param name="selectionType"></param>
		/// <param name="selectionValue"></param>
		/// <param name="longBeach"></param>
		/// <param name="supplier"></param>
		/// <returns></returns>
		[HttpGet]
		public ActionResult CreateMerge(string selectionType, string selectionValue, int? longBeach, int? supplier) {
			//Deletes any temp files
			var directory = HostingEnvironment.MapPath(@"~/TempData/");
			var di = new DirectoryInfo(directory);
			foreach (var file in di.EnumerateFiles()) {
				file.Delete();
			}
			foreach (var dir in di.EnumerateDirectories()) {
				dir.Delete(true);
			}

			var modelList = new List<QrPresentationModel>();
			var quarterlyReviewEntityCollection = new EntityCollection<QuarterlyReviewEntity>();
			var prefetchPathQuarterlyReview = new PrefetchPath2(EntityType.QuarterlyReviewEntity);

			if (QuarterlyReviewEntity.PrefetchPathDefRepQuarterlyReviews != null) {
				prefetchPathQuarterlyReview.Add(QuarterlyReviewEntity.PrefetchPathDefRepQuarterlyReviews);
			}

			DrwfDataAccessAdapter.FetchEntityCollection(quarterlyReviewEntityCollection, null, 1, new SortExpression(QuarterlyReviewFields.Date.Descending()), prefetchPathQuarterlyReview);

			var quarterlyReviewEntity = quarterlyReviewEntityCollection.FirstOrDefault();
			var defRepIds = quarterlyReviewEntity?.DefRepQuarterlyReviews.Select(r => r.DefRepId).ToList() ?? new List<long>();

			var defRepEntityCollection = new EntityCollection<DefRepEntity>();
			var prefetchDefRep = new PrefetchPath2(EntityType.DefRepEntity);

			if (DefRepEntity.PrefetchPathCombinedDefReps != null) {
				prefetchDefRep.Add(DefRepEntity.PrefetchPathCombinedDefReps);
			}
			if (DefRepEntity.PrefetchPathCurrentStatusCode != null) {
				prefetchDefRep.Add(DefRepEntity.PrefetchPathCurrentStatusCode);
			}
			if (DefRepEntity.PrefetchPathDefRepParts != null) {
				var prefetchPathDefRepParts = prefetchDefRep.Add(DefRepEntity.PrefetchPathDefRepParts);
				if (prefetchPathDefRepParts != null && DefRepPartEntity.PrefetchPathPart != null) {
					var prefetchPathPart = prefetchPathDefRepParts.SubPath.Add(DefRepPartEntity.PrefetchPathPart);
					if (prefetchPathPart != null && PartEntity.PrefetchPathReadinessDriverProgram != null) {
						prefetchPathPart.SubPath.Add(PartEntity.PrefetchPathReadinessDriverProgram);
					}
				}
			}
			if (DefRepEntity.PrefetchPathQRPresentationNextSteps != null) {
				prefetchDefRep.Add(DefRepEntity.PrefetchPathQRPresentationNextSteps);
			}
			if (DefRepEntity.PrefetchPathDefRepQuarterlyReviews != null) {
				var prefetchQuarterlyReviews = prefetchDefRep.Add(DefRepEntity.PrefetchPathDefRepQuarterlyReviews);
				if (prefetchQuarterlyReviews != null && DefRepQuarterlyReviewEntity.PrefetchPathQuarterlyReview != null) {
					prefetchQuarterlyReviews.SubPath.Add(DefRepQuarterlyReviewEntity.PrefetchPathQuarterlyReview);
				}
			}
			if (DefRepEntity.PrefetchPathQRPresentationTextEntries != null) {
				prefetchDefRep.Add(DefRepEntity.PrefetchPathQRPresentationTextEntries);
			}
			if (DefRepEntity.PrefetchPathQRPresentationUploads != null) {
				//Expand upload
				var prefetchPathQRPresentationUploads = prefetchDefRep.Add(DefRepEntity.PrefetchPathQRPresentationUploads);
				if (prefetchPathQRPresentationUploads != null && QRPresentationUploadEntity.PrefetchPathUpload != null) {
					prefetchPathQRPresentationUploads.SubPath.Add(QRPresentationUploadEntity.PrefetchPathUpload);
				}
			}
			if (DefRepEntity.PrefetchPathUserBoeingCog != null) {
				prefetchDefRep.Add(DefRepEntity.PrefetchPathUserBoeingCog);
			}
			if (DefRepEntity.PrefetchPathUserC17DivisionEngineer != null) {
				prefetchDefRep.Add(DefRepEntity.PrefetchPathUserC17DivisionEngineer);
			}
			if (DefRepEntity.PrefetchPathUserC17DrFocal != null) {
				prefetchDefRep.Add(DefRepEntity.PrefetchPathUserC17DrFocal);
			}
			if (DefRepEntity.PrefetchPathUserInsertedBy != null) {
				prefetchDefRep.Add(DefRepEntity.PrefetchPathUserInsertedBy);
			}
			if (DefRepEntity.PrefetchPathUserUpdatedBy != null) {
				prefetchDefRep.Add(DefRepEntity.PrefetchPathUserUpdatedBy);
			}
			if (DefRepEntity.PrefetchPathWorkflows != null) {
				var prefetchPathWorkflows = prefetchDefRep.Add(DefRepEntity.PrefetchPathWorkflows);
				if (prefetchPathWorkflows != null && WorkflowEntity.PrefetchPathStatusCode != null) {
					prefetchPathWorkflows.SubPath.Add(WorkflowEntity.PrefetchPathStatusCode);
				}
			}

			DrwfDataAccessAdapter.FetchEntityCollection(defRepEntityCollection, new RelationPredicateBucket(DefRepFields.Id.In(defRepIds)), prefetchDefRep);

			var selectionValuesList = GetSelectionValuesList(selectionValue);
			switch (selectionType) {
				case Constants.CombineQrPresentations.C17DivisionEngineer:
					var c17BemsIds = selectionValue.Split(',');
					modelList = defRepEntityCollection
							 .Where(e => e != null
									  && e.QRPresentationTextEntries.Any()
									  && c17BemsIds.Contains(e.C17DivisionEngineerBemsId)
							 )
							 .Select(d => d.ToQrPresentationModel())
							 .ToList();
					break;

				case Constants.CombineQrPresentations.COG:
					var cogBemsIds = selectionValue.Split(',');
					modelList = defRepEntityCollection
							 .Where(e => e != null
									  && e.QRPresentationTextEntries.Any()
									  && cogBemsIds.Contains(e.BoeingCogBemsId)
							 )
							 .Select(d => d.ToQrPresentationModel())
							 .ToList();
					break;

				case Constants.CombineQrPresentations.Custom:
					var customDefRepEntityCollection = new EntityCollection<DefRepEntity>();
					DrwfDataAccessAdapter.FetchEntityCollection(customDefRepEntityCollection, new RelationPredicateBucket(DefRepFields.Rcn.In(selectionValuesList)), _prefetchPath);
					modelList = customDefRepEntityCollection
							 .Select(e => e.ToQrPresentationModel())
							 .ToList();
					break;

				case Constants.CombineQrPresentations.IntegrityProgram:
					modelList = defRepEntityCollection
							 .Where(e => e != null
									  && e.QRPresentationTextEntries.Any()
									  && selectionValuesList.Contains(e.IntegrityProgram)
							 )
							 .Select(d => d.ToQrPresentationModel())
							 .ToList();
					break;

				case Constants.CombineQrPresentations.IPT:
					modelList = defRepEntityCollection
							 .Where(e => e != null
									  && e.QRPresentationTextEntries.Any()
									  && selectionValuesList.Contains(e.IptName)
							 )
							 .Select(d => d.ToQrPresentationModel())
							 .ToList();
					break;

				case Constants.CombineQrPresentations.Agenda:
					modelList = defRepEntityCollection
							 .Where(d => d.QRPresentationTextEntries != null
									  && d.QRPresentationTextEntries.Any()
							 )
							 .Select(d => d.ToQrPresentationModel())
							 .ToList();
					break;
			}

			var i = 0;
			if (modelList.Any(m => !string.IsNullOrEmpty(m.Mbr))) {
				modelList.OrderBy(m => int.Parse(m.Mbr)).ThenBy(m => m.Rcn).ToList().ForEach(model => {
					DefRepEntityPdfCreation(model, longBeach, supplier, i);
					i++;
				});
			} else {
				modelList.OrderBy(m => m.Rcn).ForEach(model => {
					DefRepEntityPdfCreation(model, longBeach, supplier, i);
					i++;
				});
			}

			var pdfDocList = new List<PdfDocument>();
			foreach (var file in di.EnumerateFiles()) {
				var path = directory + file.Name;
				var srcDocument = new PdfDocument(new PdfReader(path));
				pdfDocList.Add(srcDocument);
			}
			//New Document stream for merged document creation
			byte[] pdfBytes;
			using (var stream = new MemoryStream())
			using (var wri = new PdfWriter(stream))
			using (var pdf = new PdfDocument(wri))
			using (var document = new Document(pdf)) {
				var merger = new PdfMerger(pdf);
				pdfDocList.ForEach(pdfItem => {
					merger.Merge(pdfItem, 1, pdfItem.GetNumberOfPages());
					pdfItem.Close();
				});
				merger.Close();
				pdfBytes = stream.ToArray();
			}
			return File(pdfBytes, "application/pdf", $"{DateTimeHelper.PstNow:yyyy MMM} Final Presentations Combine.pdf");
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="disposing"></param>
		protected override void Dispose(bool disposing) {
			base.Dispose(disposing);
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="model"></param>
		/// <param name="pdf"></param>
		/// <param name="document"></param>
		/// <param name="type"></param>
		/// <param name="pageHasMarking"></param>
		/// <param name="partEntity"></param>
		/// <returns></returns>
		private static void AddDocElementsWithProprietary(QrPresentationModel model, PdfDocument pdf, Document document, string type, Dictionary<int, bool> pageHasMarking, PartEntity partEntity = null) {
			if (string.IsNullOrEmpty(type)) {
				return;
			}
			if (type == Constants.QuarterlyReview.Presentation.RootCauses || type == Constants.QuarterlyReview.Presentation.RecommendedFixes) {
				var textEntries = type == Constants.QuarterlyReview.Presentation.RootCauses ? model.RootCauses.ToList() : model.RecommendedFixes.ToList();
				if (!model.QrShowAllParts && textEntries.Any() && partEntity != null) {
					textEntries.RemoveAll(e => e.PartId != partEntity.Id);
				}
				AddTextEntriesWithProprietary(model, pdf, document, textEntries, pageHasMarking);
			} else if (type == Constants.QuarterlyReview.Presentation.Other) {
				var pageCount = pdf.GetNumberOfPages();
				if (!pageHasMarking.ContainsKey(pageCount)) {
					pageHasMarking.Add(pageCount, false);
				}
				if (pageHasMarking.ContainsKey(pageCount) && !pageHasMarking[pageCount]) {
					AddProprietaryMarking(document, model);
					pageHasMarking[pageCount] = true;
				}
			}
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="document"></param>
		/// <param name="model"></param>
		private static void AddProprietaryMarking(Document document, QrPresentationModel model) {
			var boeingProprietary = model.LongBeach != null && model.LongBeach == true;
			var thirdPartyProprietary = model.Supplier != null && model.Supplier == true;
			if (boeingProprietary && thirdPartyProprietary) {
				document.Add(NewPropietaryMarking(Constants.QuarterlyReview.Presentation.BoeingThirdExport, model.LongBeachPageNum));
			} else if (boeingProprietary) {
				document.Add(NewPropietaryMarking(Constants.QuarterlyReview.Presentation.Boeing, model.LongBeachPageNum));
			} else if (thirdPartyProprietary) {
				document.Add(NewPropietaryMarking(Constants.QuarterlyReview.Presentation.ThirdExport, model.LongBeachPageNum));
			} else {
				document.Add(NewPropietaryMarking(Constants.QuarterlyReview.Presentation.Export, model.LongBeachPageNum));
			}
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="model"></param>
		/// <param name="pdf"></param>
		/// <param name="document"></param>
		/// <param name="textEntryList"></param>
		/// <param name="pageHasMarking"></param>
		private static void AddTextEntriesWithProprietary(QrPresentationModel model, PdfDocument pdf, Document document, List<QRPresentationTextEntryModel> textEntryList, Dictionary<int, bool> pageHasMarking) {
			var defRepPartModels = model.DefRep.DefRepParts;
			var pageCount = pdf.GetNumberOfPages();
			if (!pageHasMarking.ContainsKey(pageCount)) {
				pageHasMarking.Add(pageCount, false);
			}
			textEntryList.Where(textEnty => textEnty.Visible).ToList().ForEach(textEntry => {
				if (pageHasMarking.ContainsKey(pageCount) && !pageHasMarking[pageCount]) {
					AddProprietaryMarking(document, model);
					pageHasMarking[pageCount] = true;
				} else if (pdf.GetNumberOfPages() > pageCount) {
					pageCount = pdf.GetNumberOfPages();
					if (!pageHasMarking.ContainsKey(pageCount)) {
						AddProprietaryMarking(document, model);
						pageHasMarking.Add(pageCount, true);
					}
				}
				if (textEntry.VisiblePart && defRepPartModels.Any()) {
					textEntry.Text = GetPartSerialString(defRepPartModels, textEntry.PartId) + " - " + textEntry.Text;
				}
				var paragraph = new Paragraph()
					.SetTextAlignment(TextAlignment.LEFT)
					.SetFontSize(16)
					.SetBold()
					.SetPaddingLeft(25)
					.SetPaddingRight(25)
					.SetFixedLeading(18.0F)
					.SetFontColor(DeviceRgb.BLUE);
				paragraph.Add("• " + textEntry.Text);
				document.Add(paragraph);
			});
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="model"></param>
		/// <param name="longBeach"></param>
		/// <param name="supplier"></param>
		/// <param name="iter"></param>
		private void DefRepEntityPdfCreation(QrPresentationModel model, int? longBeach, int? supplier, int iter) {
			if (model is null) {
				throw new ArgumentNullException(nameof(model));
			}
			var entity = new DefRepEntity(model.DefRepId);
			if (DrwfDataAccessAdapter.FetchEntity(entity, _prefetchPath)) {
				var partEntity = entity.DefRepParts.FirstOrDefault(e => e.LinkType == Constants.LinkType.Original)?.Part;
				var dest = HostingEnvironment.MapPath(@"~/TempData/" + $"{iter:000}.pdf");
				using (var wri = new PdfWriter(dest))
				using (var pdf = new PdfDocument(wri))
				using (var document = new Document(pdf)) {
					pdf.AddEventHandler(PdfDocumentEvent.END_PAGE, new ITextEvents(model));
					pdf.SetDefaultPageSize(PageSize.LETTER.Rotate());
					document.SetMargins(130, 25, 50, 25);
					//Body
					var pageHasMarking = new Dictionary<int, bool>();
					model.LongBeachPageNum = longBeach is null ? -1 : longBeach;
					model.SupplierPageNum = supplier is null ? -1 : supplier;
					document.Add(GetRecommendation(model.Recommendation));
					string problemText = !string.IsNullOrEmpty(model.ProblemBrief) ? model.ProblemBrief : model.Problem;
					problemText = problemText.Length > 700 ? problemText.Substring(0, 700) : problemText;
					document.Add(GetProblem(TruncateProblem(problemText)));
					document.Add(GetChildDRs(entity.CombinedDefReps));

					Div leftDiv = new Div();
					leftDiv.Add(GetPartNumber(partEntity));

					if (!string.IsNullOrEmpty(entity.SmrCode))
						leftDiv.Add(GetSMRCode(entity));

					if (!string.IsNullOrEmpty(entity.SosCode))
						leftDiv.Add(GetSOSCode(entity));

					leftDiv.Add(GetSerialNumber(partEntity));
					leftDiv.Add(GetSupplierName(model));
					leftDiv.Add(GetMicapPartStatement(model));
					//leftDiv.Add(GetPreviousMemberNumber(model));
					document.Add(leftDiv);

					if (entity.Workflows != null && entity.Workflows.Any()) {
						var lastWorkflow = entity.Workflows.OrderBy(x => x.Id).LastOrDefault();
						var status = string.Empty;
						var numberDays = 0;
						var recommendedStatus = string.Empty;
						
						if (lastWorkflow.DaysOpen > 0) {
							numberDays = lastWorkflow.DaysOpen;
						}

						if (lastWorkflow.StatusCode != null) {
							status = $"{lastWorkflow.StatusCode.Id.ToString("D2")} {lastWorkflow.StatusCode.Description}";
						}
						if (lastWorkflow.RecommendedStatusCode != null) {
							recommendedStatus = $"{lastWorkflow.RecommendedStatusCode.Id.ToString("D2")} {lastWorkflow.RecommendedStatusCode.Description}";
						}

						Table rightTable = new Table(new float[] { 3, 3 });
						rightTable.AddCell("Current Status");
						rightTable.AddCell($"{status} - {numberDays} days");
						rightTable.AddCell("Proposed Status");
						rightTable.AddCell(recommendedStatus);
						rightTable.AddCell("SPO Cog Concurrence Obtained?");
						rightTable.AddCell(model.SpoCogConcurrenceObtained);
						rightTable.SetWidth(500);
						rightTable.SetMarginLeft(25);

						document.Add(rightTable);
					}

					document.Add(new AreaBreak(AreaBreakType.NEXT_PAGE));
					if(model.Recommendation == "Close") {
						document.Add(NewSection("Basis for closure recommendation"));
						document.Add(GetClosureRecommendation(model.ClosureRecommendation));
					}
					if (model.RootCauses.Any()) {
						document.Add(NewSection("Root Cause/Finding"));
						AddDocElementsWithProprietary(model, pdf, document, Constants.QuarterlyReview.Presentation.RootCauses, pageHasMarking, partEntity);
					}
					if (model.RecommendedFixes.Any()) {
						document.Add(NewSection("Recommended Fix"));
						AddDocElementsWithProprietary(model, pdf, document, Constants.QuarterlyReview.Presentation.RecommendedFixes, pageHasMarking, partEntity);
					}
					if (model.CompletedSinceLastReviews.Any()) {
						document.Add(NewSection("Completed Since Last Review"));
						document.Add(GetCompletedSinceLastReview(model));
					}
					if (model.CurrentStatuses.Any()) {
						document.Add(NewSection($"Current Status: {GetCurrentStatusDaysElapsed(entity)}"));
						document.Add(GetCurrentStatus(model));
					}
					AddDocElementsWithProprietary(model, pdf, document, Constants.QuarterlyReview.Presentation.Other, pageHasMarking);
					document.Add(new AreaBreak(AreaBreakType.NEXT_PAGE));
					document.Add(NewSection("Demand rate based on the NSN"));
					document.Add(GetDemandRateNsn(entity));
					document.Add(GetTableDataCitation("NSL = Non-Stocked Listed"));
					document.Add(GetTableDataCitation("Source Data: Service Parts Management (SPM)"));
					document.Add(GetTableDataCitation($"Data pulled as of {DateTimeHelper.PstNow:MMMM yyyy}"));
					document.Add(NewSection("Spares Posture based on the NSN"));
					if (partEntity != null)
						document.Add(GetSparesPostureNsn(partEntity));
					AddCrcRcnEntries(document, model);
					document.Add(new AreaBreak(AreaBreakType.NEXT_PAGE));
					if (model.NextSteps.Any()) {
						document.Add(NewSection("Next Step"));
						document.Add(GetNextSteps(model));
					}
					AddDocElementsWithProprietary(model, pdf, document, Constants.QuarterlyReview.Presentation.Other, pageHasMarking);
					GetUploadImages(model, document);
				}
			}
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="table"></param>
		/// <param name="amountByYear"></param>
		private static void DemandNsnTableBody(Table table, Dictionary<int, decimal> amountByYear) {
			var currentYear = DateTimeHelper.PstToday.Year;
			table.AddCell(new Cell()
				.Add(new Paragraph("Demand Rate(Monthly AVG): "))
				.SetBold()
				.SetFontColor(DeviceRgb.BLACK)
				.SetFontSize(14)
				.SetTextAlignment(TextAlignment.CENTER)
			);
			table.AddCell(new Cell()
				.Add(new Paragraph(GetMonthlyAverageDemand(amountByYear, currentYear - 3)))
				.SetBold()
				.SetFontColor(DeviceRgb.BLUE)
				.SetFontSize(14)
				.SetPaddingLeft(5)
				.SetTextAlignment(TextAlignment.CENTER)
			);
			table.AddCell(new Cell()
				.Add(new Paragraph(GetMonthlyAverageDemand(amountByYear, currentYear - 2)))
				.SetBold()
				.SetFontColor(DeviceRgb.BLUE)
				.SetFontSize(14)
				.SetPaddingLeft(5)
				.SetTextAlignment(TextAlignment.CENTER)
			);
			table.AddCell(new Cell()
				.Add(new Paragraph(GetMonthlyAverageDemand(amountByYear, currentYear - 1)))
				.SetBold()
				.SetFontColor(DeviceRgb.BLUE)
				.SetFontSize(14)
				.SetTextAlignment(TextAlignment.CENTER)
			);
			table.AddCell(new Cell()
				.Add(new Paragraph(GetMonthlyAverageDemand(amountByYear, currentYear)))
				.SetBold()
				.SetFontColor(DeviceRgb.BLUE)
				.SetFontSize(14)
				.SetTextAlignment(TextAlignment.CENTER)
			);
		}

		private static string GetMonthlyAverageDemand(Dictionary<int, decimal> amountByYear, int year) {
			return amountByYear.TryGetValue(year, out var yearlyAmount)
				? (yearlyAmount / 12m).ToString("F2")
				: "N/A";
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="table"></param>
		private static void DemandNsnTableHeader(Table table) {
			var yearMin3 = DateTimeHelper.PstToday.Year - 3;
			var yearMin2 = DateTimeHelper.PstToday.Year - 2;
			var yearMin1 = DateTimeHelper.PstToday.Year - 1;
			var yearCurrent = DateTimeHelper.PstToday.Year;
			table.AddCell(new Cell()
				.Add(new Paragraph("Years: "))
				.SetBold()
				.SetFontColor(DeviceRgb.BLACK)
				.SetFontSize(16)
				.SetTextAlignment(TextAlignment.CENTER)
			);
			table.AddCell(new Cell()
				.Add(new Paragraph(yearMin3.ToString()))
				.SetBold()
				.SetFontColor(DeviceRgb.BLACK)
				.SetFontSize(16)
				.SetTextAlignment(TextAlignment.CENTER)
			);
			table.AddCell(new Cell()
				.Add(new Paragraph(yearMin2.ToString()))
				.SetBold()
				.SetFontColor(DeviceRgb.BLACK)
				.SetFontSize(16)
				.SetTextAlignment(TextAlignment.CENTER)
			);
			table.AddCell(new Cell()
				.Add(new Paragraph(yearMin1.ToString()))
				.SetBold()
				.SetFontColor(DeviceRgb.BLACK)
				.SetFontSize(16)
				.SetTextAlignment(TextAlignment.CENTER)
			);
			table.AddCell(new Cell()
				.Add(new Paragraph(yearCurrent.ToString()))
				.SetBold()
				.SetFontColor(DeviceRgb.BLACK)
				.SetFontSize(16)
				.SetTextAlignment(TextAlignment.CENTER)
			);
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="childDrs"></param>
		/// <returns></returns>
		private static Paragraph GetChildDRs(IEnumerable<DefRepEntity> childDrs) {
			var paragraph = NewSubPararaph().SetMarginTop(5);
			var childDrList = childDrs?.ToList() ?? new List<DefRepEntity>();
			if (childDrList.Any()) {
				var childRcns = childDrList
					.Select(childDr => childDr.Rcn)
					.Where(rcn => !string.IsNullOrWhiteSpace(rcn))
					.ToList();
				var childRcnsText = childRcns.Any() ? $" ({string.Join(", ", childRcns)})" : string.Empty;
				paragraph.Add($"Child DRs: {childDrList.Count}{childRcnsText}");
			}
			return paragraph;
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="model"></param>
		/// <returns></returns>
		private static List GetCompletedSinceLastReview(QrPresentationModel model) {
			return GetTextEntryList(model.CompletedSinceLastReviews.ToList());
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="model"></param>
		/// <returns></returns>
		private static List GetCurrentStatus(QrPresentationModel model) {
			return GetTextEntryList(model.CurrentStatuses.ToList());
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="entity"></param>
		/// <returns></returns>
		private static string GetCurrentStatusDaysElapsed(DefRepEntity entity) {
			if (entity is null) {
				return null;
			}
			var workflowEntity = entity.Workflows.FirstOrDefault(e => e.EndDate is null);
			if (workflowEntity is null) {
				return null;
			}
			return $"{workflowEntity.StatusCode.StatusDescription} ({workflowEntity.DaysOpen} days)";
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="entity"></param>
		/// <returns></returns>
		private Table GetDemandRateNsn(DefRepEntity entity) {
			var boeingNsn = entity.DefRepParts.FirstOrDefault(e => e.LinkType == Constants.LinkType.Original)?.Part?.BoeingNsn.Replace("-", string.Empty) ?? string.Empty;
			if (boeingNsn.Length > 13) {
				boeingNsn = boeingNsn.Substring(0, 13);
			}
			var entityCollection = new EntityCollection<SpmfIpcsEntity>();
			DrwfDataAccessAdapter.FetchEntityCollection(entityCollection, new RelationPredicateBucket(SpmfIpcsFields.PartCustom == boeingNsn));
			var amountByYear = entityCollection.GroupBy(e => e.HistoryBeginDate.Year).ToDictionary(g => g.Key, g => g.Sum(e => e.HistoryAmount ?? 0));
			var table = new Table(new float[] { 50, 12.5f, 12.5f, 12.5f, 12.5f })
				.SetFixedLayout()
				.SetHorizontalAlignment(HorizontalAlignment.CENTER)
				.SetWidth(UnitValue.CreatePercentValue(95));
			DemandNsnTableHeader(table);
			DemandNsnTableBody(table, amountByYear);
			return table;
		}

		private static void AddCrcRcnEntries(Document document, QrPresentationModel model) {
			var entries = model.CrcRcnEntries?
				.Where(entry => entry.Visible && !string.IsNullOrWhiteSpace(entry.Text))
				.OrderBy(entry => entry.Index)
				.Select(entry => entry.Text)
				.ToList();
			if (entries is null || !entries.Any()) {
				return;
			}

			document.Add(NewSection("CRC/RCN"));
			var list = new List()
				.SetFontColor(DeviceRgb.BLUE)
				.SetFontSize(14)
				.SetPaddingLeft(25)
				.SetPaddingRight(25);
			entries.ForEach(entry => list.Add(NewListItem(entry)));
			document.Add(list);
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="model"></param>
		/// <returns></returns>
		private static Paragraph GetMicapPartStatement(QrPresentationModel model) {
			if (model is null) {
				return null;
			}
			return NewSubPararaph()
				.SetMarginTop(-10)
				.Add($"MICAP Data: {model.MicapPartStatement}");
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="model"></param>
		/// <returns></returns>
		private static Table GetNextSteps(QrPresentationModel model) {
			var table = new Table(new float[] { 45, 20, 15, 15, 30 })
				.SetFixedLayout()
				.SetHorizontalAlignment(HorizontalAlignment.CENTER)
				.SetWidth(UnitValue.CreatePercentValue(95));
			NextStepsTableHeader(table);
			NextStepsTableBody(model, table);
			return table;
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="partEntity"></param>
		/// <returns></returns>
		private Paragraph GetPartNumber(PartEntity partEntity) {
			var paragraph = NewSubPararaph();
			if (partEntity is null) {
				return paragraph;
			}
			if (!string.IsNullOrEmpty(partEntity.PartNumber)) {
				var readinessDriverProgramEntity = partEntity.ReadinessDriverProgram;
				if (readinessDriverProgramEntity is null) {
					readinessDriverProgramEntity = new ReadinessDriverProgramEntity(partEntity.BoeingNsn.Replace("-", string.Empty));
					if (DrwfDataAccessAdapter.FetchEntity(readinessDriverProgramEntity)) {
						paragraph.Add($"Part#: {partEntity.PartNumber} (RDP Rank {readinessDriverProgramEntity.Rank} - {readinessDriverProgramEntity.RankingDate: MMM yyyy})");
					} else {
						paragraph.Add($"Part#: {partEntity.PartNumber}");
					}
				} else {
					paragraph.Add($"Part#: {partEntity.PartNumber} (RDP Rank {readinessDriverProgramEntity.Rank} - {readinessDriverProgramEntity.RankingDate: MMM yyyy})");
				}
			}
			return paragraph;
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="defRepPartModelList"></param>
		/// <param name="partId"></param>
		/// <returns></returns>
		private static string GetPartSerialString(IEnumerable<DefRepPartModel> defRepPartModelList, long? partId) {
			if (!defRepPartModelList.Any()) {
				return null;
			}
			var partModel = defRepPartModelList.FirstOrDefault(m => m.PartId == partId)?.Part;
			if (partModel is null) {
				return string.Empty;
			}
			if (!string.IsNullOrEmpty(partModel.PartNumber) && !string.IsNullOrEmpty(partModel.SerialNumber)) {
				return $"Part/Serial Number: {partModel.PartNumber} / {partModel.SerialNumber}";
			} else if (string.IsNullOrEmpty(partModel.PartNumber) && !string.IsNullOrEmpty(partModel.SerialNumber)) {
				return $"Serial Number: {partModel.SerialNumber}";
			} else if (!string.IsNullOrEmpty(partModel.PartNumber) && string.IsNullOrEmpty(partModel.SerialNumber)) {
				return $"Part Number: {partModel.PartNumber}";
			} else {
				return string.Empty;
			}
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="model"></param>
		/// <returns></returns>
		private static Paragraph GetPreviousMemberNumber(QrPresentationModel model) {
			var paragraph = NewSubPararaph();
			var defRepQuarterlyReviewEntityList = model.DefRepQuarterlyReviews
				.Where(e => e.MemberNumber != null && e.QuarterlyReview?.Date != null)
				.OrderByDescending(e => e.QuarterlyReview.Date)
				.ToList();
			if (defRepQuarterlyReviewEntityList.Count >= 2) {
				var defRepQuarterlyReviewEntity = defRepQuarterlyReviewEntityList[1];
				paragraph.Add($"Previous Member#: {defRepQuarterlyReviewEntity.MemberNumber} {defRepQuarterlyReviewEntity.QuarterlyReview.Date:MMM yyyy}");
			}
			return paragraph;
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="value"></param>
		/// <returns></returns>
		private static string TruncateProblem(string value) {
			if (string.IsNullOrWhiteSpace(value)) {
				return value ?? string.Empty;
			}
			var words = value.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
			return words.Length > 75 ? string.Join(" ", words.Take(75)) + "..." : value;
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="value"></param>
		/// <returns></returns>
		private static Paragraph GetProblem(string value) {
			Text boldPart = new Text("Problem: ").SetBold();
			Text normalPart = new Text(value);
			return new Paragraph()
				.SetFixedLeading(18.0F)
				.SetFontColor(DeviceRgb.BLACK)
				.SetFontSize(16)
				.SetPaddingLeft(25)
				.SetPaddingRight(25)
				.SetTextAlignment(TextAlignment.LEFT)
				.Add(boldPart)
				.Add(normalPart);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="value"></param>
		/// <returns></returns>
		private static Paragraph GetClosureRecommendation(string value) {
			Text normalPart = new Text(value);
			return new Paragraph()
				.SetFixedLeading(18.0F)
				.SetFontColor(DeviceRgb.BLUE)
				.SetFontSize(16)
				.SetPaddingLeft(25)
				.SetPaddingRight(25)
				.SetTextAlignment(TextAlignment.LEFT)
				.SetBold()
				.Add(normalPart);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="value"></param>
		/// <returns></returns>
		private static Paragraph GetRecommendation(string value) {
			Text boldPart = new Text("Recommendation:").SetBold().SetUnderline();
			Text normalPart = new Text(value);
			return new Paragraph()
				.SetFixedLeading(18.0F)
				.SetFontColor(DeviceRgb.BLACK)
				.SetFontSize(16)
				.SetPaddingLeft(25)
				.SetPaddingRight(25)
				.SetTextAlignment(TextAlignment.LEFT)
				.Add(boldPart)
				.Add(normalPart);
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="selectionValue"></param>
		/// <returns></returns>
		private static List<string> GetSelectionValuesList(string selectionValue) {
			if (string.IsNullOrEmpty(selectionValue)) {
				return new List<string>();
			}
			return selectionValue.Split(',').ToList();
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="partEntity"></param>
		/// <returns></returns>
		private static Paragraph GetSerialNumber(PartEntity partEntity) {
			var paragraph = NewSubPararaph();
			if (partEntity is null) {
				return paragraph;
			}
			if (!string.IsNullOrEmpty(partEntity.SerialNumber)) {
				paragraph.Add($"Serial#: {partEntity.SerialNumber}");
			}
			return paragraph;
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="defRepEntity"></param>
		/// <returns></returns>
		private static Paragraph GetSMRCode(DefRepEntity defRepEntity) {
			var paragraph = NewSubPararaph();
			if (defRepEntity is null) {
				return paragraph;
			}
			if (!string.IsNullOrEmpty(defRepEntity.SmrCode)) {
				paragraph.Add($"SMR Code: {defRepEntity.SmrCode}");
			}

			return paragraph;
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="defRepEntity"></param>
		/// <returns></returns>
		private static Paragraph GetSOSCode(DefRepEntity defRepEntity) {
			var paragraph = NewSubPararaph();
			if (defRepEntity is null) {
				return paragraph;
			}
			if (!string.IsNullOrEmpty(defRepEntity.SosCode)) {
				paragraph.Add($"SOS Code: {defRepEntity.SosCode}");
			}

			return paragraph;
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="partEntity"></param>
		/// <returns></returns>
		private Table GetSparesPostureNsn(PartEntity partEntity) {
			var table = new Table(new float[] { 50, 50 })
				.SetFixedLayout()
				.SetHorizontalAlignment(HorizontalAlignment.LEFT)
				.SetMarginLeft(20)
				.SetWidth(UnitValue.CreatePercentValue(50)
			);
			table.AddCell(new Cell()
				.Add(new Paragraph("Total World Wide Assets"))
				.SetBold()
				.SetFontColor(DeviceRgb.BLACK)
				.SetFontSize(16)
				.SetTextAlignment(TextAlignment.CENTER)
			);
			table.AddCell(new Cell()
				.Add(new Paragraph("Serviceable Parts"))
				.SetBold()
				.SetFontColor(DeviceRgb.BLACK)
				.SetFontSize(16)
				.SetTextAlignment(TextAlignment.CENTER)
			);
			var sparesPostureEntity = new SparesPostureEntity(partEntity.PartNumber);
			var isFetched = DrwfDataAccessAdapter.FetchEntity(sparesPostureEntity);
			table.AddCell(new Cell()
				.Add(new Paragraph(isFetched ? (sparesPostureEntity.Serviceable + sparesPostureEntity.Unserviceable).ToString() : "N/A"))
				.SetBold()
				.SetFontColor(DeviceRgb.BLUE)
				.SetFontSize(14)
				.SetTextAlignment(TextAlignment.CENTER)
			);
			table.AddCell(new Cell()
				.Add(new Paragraph(isFetched ? sparesPostureEntity.Serviceable.ToString() : "N/A"))
				.SetBold()
				.SetFontColor(DeviceRgb.BLUE)
				.SetFontSize(14)
				.SetPaddingLeft(5)
				.SetTextAlignment(TextAlignment.CENTER)
			);
			return table;
		}

		private static Paragraph GetSupplierName(QrPresentationModel model) {
			var paragraph = NewSubPararaph();
			if (model is null) {
				return paragraph;
			}
			if (!string.IsNullOrEmpty(model.SupplierName)) {
				paragraph.Add($"Supplier Name: {model.SupplierName}");
			}
			return paragraph;
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="value"></param>
		/// <returns></returns>
		private static Paragraph GetTableDataCitation(string value) {
			return new Paragraph()
				.Add(value)
				.SetFixedLeading(3.0F)
				.SetFontColor(DeviceRgb.BLACK)
				.SetFontSize(11)
				.SetPaddingLeft(25)
				.SetPaddingRight(25)
				.SetTextAlignment(TextAlignment.LEFT);
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="textEntryList"></param>
		/// <returns></returns>
		private static List GetTextEntryList(List<QRPresentationTextEntryModel> textEntryList) {
			if (textEntryList is null || !textEntryList.Any()) {
				return null;
			}
			var listParent = new List()
				.SetBold()
				.SetFontColor(DeviceRgb.BLUE)
				.SetFontSize(16)
				.SetPaddingLeft(25)
				.SetPaddingRight(25);
			var listChild = new List();
			ListItem lastParentListItem = null;
			foreach (var item in textEntryList.Where(i => i.Visible)) {
				if (item.Tab) {
					listChild.Add(NewListItem(item.Text, true));
				} else {
					if (lastParentListItem != null) {
						if (!listChild.IsEmpty()) {
							lastParentListItem.Add(listChild);
							listChild = new List();
						}
						listParent.Add(lastParentListItem);
					}

					lastParentListItem = NewListItem(item.Text);
				}
			}

			// Explicitly handle the case where no parent items were created
			if (lastParentListItem == null) {
				return null;
			}

			if (!listChild.IsEmpty()) {
				lastParentListItem.Add(listChild);
				listParent.Add(lastParentListItem);
			}

			listParent.Add(lastParentListItem);

			return listParent;
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="model"></param>
		/// <param name="document"></param>
		private static void GetUploadImages(QrPresentationModel model, Document document) {
			model.Uploads.Where(m => m.Upload != null)
				.ToList()
				.ForEach(m => {
					document.Add(new AreaBreak());
					document.Add(new Paragraph().SetMarginTop(12));
					document.Add(
						new Image(ImageDataFactory.Create(m.Upload.FileBinary))
						.ScaleToFit(742, 389)
						.SetHorizontalAlignment(HorizontalAlignment.CENTER)
					);
					document.Add(
						new Paragraph(m.Caption)
						.SetFontSize(13)
						.SetTextAlignment(TextAlignment.CENTER)
					);
					if (m.LongBeach && m.Supplier) {
						document.Add(NewPropietaryMarking(Constants.QuarterlyReview.Presentation.BoeingThirdExport, model.LongBeachPageNum));
					} else if (m.LongBeach) {
						document.Add(NewPropietaryMarking(Constants.QuarterlyReview.Presentation.Boeing, model.LongBeachPageNum));
					} else if (m.Supplier) {
						document.Add(NewPropietaryMarking(Constants.QuarterlyReview.Presentation.ThirdExport, model.LongBeachPageNum));
					} else {
						document.Add(NewPropietaryMarking(Constants.QuarterlyReview.Presentation.Export, model.LongBeachPageNum));
					}
				});
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="value"></param>
		/// <param name="child"></param>
		/// <returns></returns>
		private static ListItem NewListItem(string value, bool child = false) {
			var listItem = new ListItem()
				.SetListSymbol(child ? "\u2013" : "\u2022");
			listItem.SetPaddingTop(-5);
			listItem.SetPaddingLeft(5);
			var listValue = new Paragraph().SetFixedLeading(18.0F);
			listItem.Add(listValue.Add(value));
			return listItem;
		}

		/// <summary>
		///
		/// </summary>
		/// <returns></returns>
		private static Paragraph NewPararaph() {
			return new Paragraph()
				.SetBold()
				.SetFixedLeading(18.0F)
				.SetFontColor(DeviceRgb.BLACK)
				.SetFontSize(16)
				.SetPaddingLeft(25)
				.SetPaddingRight(25)
				.SetTextAlignment(TextAlignment.LEFT);
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="value"></param>
		/// <param name="page"></param>
		/// <returns></returns>
		private static Paragraph NewPropietaryMarking(string value, int? page = null) {
			return NewPararaph()
				.Add(value + (page is null || page < 0 ? string.Empty : $"[{page}]"))
				.SetFixedPosition(400, 12, 350)
				.SetFontSize(8)
				.SetFontColor(DeviceRgb.BLUE);
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="value"></param>
		/// <returns></returns>
		private static Paragraph NewSection(string value) {
			return NewPararaph().SetMarginTop(10).Add(value + ":");
		}

		/// <summary>
		///
		/// </summary>
		/// <returns></returns>
		private static Paragraph NewSubPararaph() {
			return new Paragraph()
				.SetBold()
				.SetFontColor(DeviceRgb.BLACK)
				.SetFontSize(13)
				.SetMarginTop(-7)
				.SetPaddingLeft(25)
				.SetPaddingRight(25)
				.SetTextAlignment(TextAlignment.LEFT);
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="model"></param>
		/// <param name="table"></param>
		private static void NextStepsTableBody(QrPresentationModel model, Table table) {
			model.NextSteps.ToList().ForEach(e => {
				var isArchived = e.State == QRPresentationNextStepsModel.ArchivedState;
				table.AddCell(new Cell()
					.Add(GetNextStepText(e.Description, isArchived))
					.SetBold()
					.SetFontColor(DeviceRgb.BLUE)
					.SetFontSize(14)
					.SetPaddingLeft(5)
				);
				table.AddCell(new Cell()
					.Add(GetNextStepText(e.Opr, isArchived))
					.SetBold()
					.SetFontColor(DeviceRgb.BLUE)
					.SetFontSize(14)
					.SetPaddingLeft(5)
				);
				table.AddCell(new Cell()
					.Add(GetNextStepText(e.Ecd is null ? string.Empty : e.Ecd?.ToString("MM/dd/yyyy"), isArchived))
					.SetBold()
					.SetFontColor(DeviceRgb.BLUE)
					.SetFontSize(14)
				);
				table.AddCell(new Cell()
					.Add(GetNextStepText(e.Actual is null ? string.Empty : e.Actual?.ToString("MM/dd/yyyy"), isArchived))
					.SetBold()
					.SetFontColor(DeviceRgb.BLUE)
					.SetFontSize(14)
				);
				table.AddCell(new Cell()
					.Add(GetNextStepText(e.HelpNeeded, isArchived))
					.SetBold()
					.SetFontColor(DeviceRgb.BLUE)
					.SetFontSize(14)
					.SetPaddingLeft(5)
				);
			});
		}

		private static Paragraph GetNextStepText(string value, bool isArchived) {
			var text = new Text(value ?? string.Empty);
			if (isArchived) {
				text.SetLineThrough();
			}
			return new Paragraph(text);
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="table"></param>
		private static void NextStepsTableHeader(Table table) {
			table.AddCell(new Cell()
				.Add(new Paragraph("Task Description"))
				.SetBold()
				.SetFontColor(DeviceRgb.BLACK)
				.SetFontSize(16)
				.SetTextAlignment(TextAlignment.CENTER)
			);
			table.AddCell(new Cell()
				.Add(new Paragraph("OPR"))
				.SetBold()
				.SetFontColor(DeviceRgb.BLACK)
				.SetFontSize(16)
				.SetTextAlignment(TextAlignment.CENTER)
			);
			table.AddCell(new Cell()
				.Add(new Paragraph("ECD"))
				.SetBold()
				.SetFontColor(DeviceRgb.BLACK)
				.SetFontSize(16)
				.SetTextAlignment(TextAlignment.CENTER)
			);
			table.AddCell(new Cell()
				.Add(new Paragraph("Actual"))
				.SetBold()
				.SetFontColor(DeviceRgb.BLACK)
				.SetFontSize(16)
				.SetTextAlignment(TextAlignment.CENTER)
			);
			table.AddCell(new Cell()
				.Add(new Paragraph("Help Needed"))
				.SetBold()
				.SetFontColor(DeviceRgb.BLACK)
				.SetFontSize(16)
				.SetTextAlignment(TextAlignment.CENTER)
			);
		}
	}
}