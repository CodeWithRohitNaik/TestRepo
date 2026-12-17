using Boeing.DRWF.App.Areas.Administration.Models;
using System;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace Boeing.DRWF.App.Models {

	[ExcludeFromCodeCoverage]
	public class QRPresentationNextStepsModel : BaseModel {
		public const string ActiveState = "Active";
		public const string ArchivedState = "Archive";

		[Display(Name = "Actual", Description = "Actual")]
		public DateTime? Actual { get; set; }

		[Display(Name = "DefRepId", Description = "DefRepId")]
		public long DefRepId { get; set; }

		[Display(Name = "Description")]
		public string Description { get; set; }

		[Display(Name = "Help Needed")]
		public string HelpNeeded { get; set; }

		[Display(Name = "ECD", Description = "ECD")]
		public DateTime? Ecd { get; set; }

		[Display(Name = "Inserted By BEMSID", Description = "Inserted By BEMSID")]
		public string InsertedByBemsId { get; set; }

		[Display(Name = "Inserted Date", Description = "Inserted Date")]
		public DateTime InsertedDate { get; set; }

		[Display(Name = "OPR")]
		public string Opr { get; set; }

		[Display(Name = "State")]
		public string State { get; set; }

		[Display(Name = "Stated By BEMS ID")]
		public string StatedByBemsId { get; set; }

		[Display(Name = "Stated Date")]
		public DateTime StatedDate { get; set; }

		[Display(Name = "Inserted By", Description = "Inserted By")]
		public UserModel UserInsertedBy { get; set; }

		[Display(Name = "Updated By", Description = "Updated By")]
		public UserModel UserUpdatedBy { get; set; }
	}
}