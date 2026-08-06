#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysApproval")]
	public class SysApproval: BaseModel {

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

		[SchemaProperty("Objective")]
		public string Objective { get; set; }

		[SchemaProperty("VisaOwner")]
		public Guid VisaOwnerId { get; set; }

		[LookupProperty("VisaOwner")]
		public virtual SysAdminUnit VisaOwner { get; set; }

		[SchemaProperty("IsAllowedToDelegate")]
		public bool IsAllowedToDelegate { get; set; }

		[SchemaProperty("DelegatedFrom")]
		public Guid DelegatedFromId { get; set; }

		[LookupProperty("DelegatedFrom")]
		public virtual SysAdminUnit DelegatedFrom { get; set; }

		[SchemaProperty("Status")]
		public Guid StatusId { get; set; }

		[LookupProperty("Status")]
		public virtual VisaStatus Status { get; set; }

		[SchemaProperty("SetBy")]
		public Guid SetById { get; set; }

		[LookupProperty("SetBy")]
		public virtual Contact SetBy { get; set; }

		[SchemaProperty("SetDate")]
		public DateTime SetDate { get; set; }

		[SchemaProperty("IsCanceled")]
		public bool IsCanceled { get; set; }

		[SchemaProperty("Comment")]
		public string Comment { get; set; }

		[SchemaProperty("IsRequiredDigitalSignature")]
		public bool IsRequiredDigitalSignature { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("ReferenceSchemaName")]
		public string ReferenceSchemaName { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("EntityId")]
		public Guid EntityId { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
