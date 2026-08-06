#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("ContactCareer")]
	public class ContactCareer: BaseModel {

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

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("Contact")]
		public Guid ContactId { get; set; }

		[LookupProperty("Contact")]
		public virtual Contact Contact { get; set; }

		[SchemaProperty("Account")]
		public Guid AccountId { get; set; }

		[LookupProperty("Account")]
		public virtual Account Account { get; set; }

		[SchemaProperty("Department")]
		public Guid DepartmentId { get; set; }

		[LookupProperty("Department")]
		public virtual Department Department { get; set; }

		[SchemaProperty("Job")]
		public Guid JobId { get; set; }

		[LookupProperty("Job")]
		public virtual Job Job { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("JobTitle")]
		public string JobTitle { get; set; }

		[SchemaProperty("Primary")]
		public bool Primary { get; set; }

		[SchemaProperty("Current")]
		public bool Current { get; set; }

		[SchemaProperty("StartDate")]
		public DateTime StartDate { get; set; }

		[SchemaProperty("DueDate")]
		public DateTime DueDate { get; set; }

		[SchemaProperty("JobChangeReason")]
		public Guid JobChangeReasonId { get; set; }

		[LookupProperty("JobChangeReason")]
		public virtual JobChangeReason JobChangeReason { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Description")]
		public string Description { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("DecisionRole")]
		public Guid DecisionRoleId { get; set; }

		[LookupProperty("DecisionRole")]
		public virtual ContactDecisionRole DecisionRole { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
