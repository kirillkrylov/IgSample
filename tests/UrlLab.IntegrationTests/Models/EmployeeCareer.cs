#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("EmployeeCareer")]
	public class EmployeeCareer: BaseModel {

		#region Schema Columns

		[SchemaProperty("CreatedOn")]
		public DateTime CreatedOn { get; set; }

		[SchemaProperty("CreatedBy")]
		public Guid CreatedById { get; set; }

		[LookupProperty("CreatedBy")]
		public virtual Contact CreatedBy { get; set; }

		[SchemaProperty("ModifiedOn")]
		public DateTime ModifiedOn { get; set; }

		[SchemaProperty("ModifiedBy")]
		public Guid ModifiedById { get; set; }

		[LookupProperty("ModifiedBy")]
		public virtual Contact ModifiedBy { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("Employee")]
		public Guid EmployeeId { get; set; }

		[LookupProperty("Employee")]
		public virtual Employee Employee { get; set; }

		[SchemaProperty("Account")]
		public Guid AccountId { get; set; }

		[LookupProperty("Account")]
		public virtual Account Account { get; set; }

		[SchemaProperty("OrgStructureUnit")]
		public Guid OrgStructureUnitId { get; set; }

		[LookupProperty("OrgStructureUnit")]
		public virtual OrgStructureUnit OrgStructureUnit { get; set; }

		[SchemaProperty("EmployeeJob")]
		public Guid EmployeeJobId { get; set; }

		[LookupProperty("EmployeeJob")]
		public virtual EmployeeJob EmployeeJob { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("FullJobTitle")]
		public string FullJobTitle { get; set; }

		[SchemaProperty("StartDate")]
		public DateTime StartDate { get; set; }

		[SchemaProperty("DueDate")]
		public DateTime DueDate { get; set; }

		[SchemaProperty("IsCurrent")]
		public bool IsCurrent { get; set; }

		[SchemaProperty("ProbationDueDate")]
		public DateTime ProbationDueDate { get; set; }

		[SchemaProperty("ReasonForDismissal")]
		public Guid ReasonForDismissalId { get; set; }

		[LookupProperty("ReasonForDismissal")]
		public virtual ReasonForLeaving ReasonForDismissal { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
