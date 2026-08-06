#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("VwVisa")]
	public class VwVisa: BaseModel {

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

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Title")]
		public string Title { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("VisaSchemaName")]
		public string VisaSchemaName { get; set; }

		[SchemaProperty("VisaObjectId")]
		public Guid VisaObjectId { get; set; }

		[SchemaProperty("VisaSchemaTypeId")]
		public Guid VisaSchemaTypeId { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("VisaTypeName")]
		public string VisaTypeName { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("VisaSchemaCaption")]
		public string VisaSchemaCaption { get; set; }

		[SchemaProperty("IsRequiredDigitalSignature")]
		public bool IsRequiredDigitalSignature { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
