using Boeing.DRWF.App.Areas.Administration.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace Boeing.DRWF.App.Models {

	[ExcludeFromCodeCoverage]
	public class QrPresentationModel {

		[Display(Name = "Base")]
		public string AssignedBase { get; set; }

		[Display(Name = "Boeing Responsible Engineer / QA")]
		[StringLength(10, MinimumLength = 0, ErrorMessage = "{0}'s maximum length is {1} characters.")]
		public string BoeingCogBemsId { get; set; }

		[Display(Name = "C-17 SPO Engineer")]
		[StringLength(10, MinimumLength = 0, ErrorMessage = "{0}'s maximum length is {1} characters.")]
		public string C17DivisionEngineerBemsId { get; set; }

		[Display(Name = "C-17 SPO DR Focal")]
		[StringLength(10, MinimumLength = 0, ErrorMessage = "{0}'s maximum length is {1} characters.")]
		public string C17DrFocalBemsId { get; set; }

		[Display(Name = "ChartLocked")]
		public bool? ChartLocked { get; set; }

		[Display(Name = "CMT Number")]
		public string CmtNumber { get; set; }

		[Display(Name = "Completed Since Last Review")]
		public IEnumerable<QRPresentationTextEntryModel> CompletedSinceLastReviews { get; set; }

		[Display(Name = "Current Status")]
		public IEnumerable<QRPresentationTextEntryModel> CurrentStatuses { get; set; }

		[Display(Name = "CRC/RCN")]
		public IEnumerable<QRPresentationTextEntryModel> CrcRcnEntries { get; set; }

		[Display(Name = "Quarterly Review Date")]
		public DateTime Date { get; set; }

		public DefRepModel DefRep { get; set; }

		[Display(Name = "DefRep ID")]
		[Required(ErrorMessage = "{0} is required.")]
		public long DefRepId { get; set; }

		public IEnumerable<DefRepQuarterlyReviewModel> DefRepQuarterlyReviews { get; set; }

		[Display(Name = "Fuse")]
		public string Fuse { get; set; }

		[Display(Name = "Inserted By BEMSID", Description = "Inserted By BEMSID")]
		public string InsertedByBemsId { get; set; }

		[Display(Name = "Inserted Date", Description = "Inserted Date")]
		public DateTime InsertedDate { get; set; }

		public string IptName { get; set; }

		[Display(Name = "IsInRole")]
		public bool? IsInRole { get; set; }

		[Display(Name = "Long Beach")]
		public bool? LongBeach { get; set; }

		[Display(Name = "Long Beach")]
		public int? LongBeachPageNum { get; set; }

		[Display(Name = "MBR")]
		public string Mbr { get; set; }

		[Display(Name = "MICAP Data")]
		public string MicapPartStatement { get; set; }

		[Display(Name = "Next Steps")]
		public IEnumerable<QRPresentationNextStepsModel> NextSteps { get; set; }

		[Display(Name = "P#")]
		public string PNum { get; set; }

		[Display(Name = "Problem")]
		public string Problem { get; set; }

		[Display(Name = "Summarized Problem")]
		public string ProblemBrief { get; set; }

		[Display(Name = "New DR")]
		[Required(ErrorMessage = "{0} is required.")]
		public string NewDR { get; set; }

		[Display(Name = "Recommendation")]
		[Required(ErrorMessage = "{0} is required.")]
		public string Recommendation { get; set; }

		[Display(Name = "SPO Cog Concurrence Obtained?")]
		[Required(ErrorMessage = "{0} is required.")]
		public string SpoCogConcurrenceObtained { get; set; }

		[Display(Name = "Basis for closure recommendation")]
		public string ClosureRecommendation { get; set; }

		[Display(Name = "Show All Parts")]
		public bool QrShowAllParts { get; set; }

		[Display(Name = "RCN")]
		public string Rcn { get; set; }

		[Display(Name = "Recommended Fix")]
		public IEnumerable<QRPresentationTextEntryModel> RecommendedFixes { get; set; }

		[Display(Name = "Root Cause")]
		public IEnumerable<QRPresentationTextEntryModel> RootCauses { get; set; }

		[Display(Name = "SIB Number")]
		public string SibNumber { get; set; }

		[Display(Name = "Supplier")]
		public bool? Supplier { get; set; }

		[Display(Name = "Supplier Name")]
		public string SupplierName { get; set; }

		[Display(Name = "Supplier")]
		public int? SupplierPageNum { get; set; }

		[Display(Name = "Title")]
		public string Title { get; set; }

		[Display(Name = "Type")]
		public string Type { get; set; }

		public DateTime UpdatedDate { get; set; }

		[Display(Name = "Uploads")]
		public IEnumerable<QRPresentationUploadModel> Uploads { get; set; }

		[Display(Name = "Boeing Responsible Engineer / QA", Description = "Boeing Responsible Engineer / QA")]
		public UserModel UserBoeingCog { get; set; }

		[Display(Name = "C-17 SPO Engineer", Description = "C-17 System Program Office Engineer")]
		public UserModel UserC17DivisionEngineer { get; set; }

		[Display(Name = "C-17 SPO DR Focal", Description = "C-17 System Program Office DR Focal")]
		public UserModel UserC17DrFocal { get; set; }

		[Display(Name = "Inserted By", Description = "Inserted By")]
		public UserModel UserInsertedBy { get; set; }

		[Display(Name = "Updated By", Description = "Updated By")]
		public UserModel UserUpdatedBy { get; set; }

		[Display(Name = "Status Quo", Description = "Status Quo")]
		public bool? StatusQuo { get; set; }

		[Display(Name = "Status Quo Date", Description = "Status Quo Date")]
		[DisplayFormat(DataFormatString = "{0:MM/dd/yyyy hh:mm tt 'PST'}")]
		public DateTime? StatusQuoDate { get; set; }
	}
}