#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SenderDomain")]
	public class SenderDomain: BaseModel {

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

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Domain")]
		public string Domain { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Status")]
		public string Status { get; set; }

		[SchemaProperty("SpfKey")]
		public string SpfKey { get; set; }

		[SchemaProperty("Mx")]
		public string Mx { get; set; }

		[SchemaProperty("Key")]
		public string Key { get; set; }

		[SchemaProperty("Error")]
		public string Error { get; set; }

		[SchemaProperty("SenderDomainsInfo")]
		public Guid SenderDomainsInfoId { get; set; }

		[LookupProperty("SenderDomainsInfo")]
		public virtual SenderDomainsInfo SenderDomainsInfo { get; set; }

		[SchemaProperty("SenderDomainStatus")]
		public Guid SenderDomainStatusId { get; set; }

		[LookupProperty("SenderDomainStatus")]
		public virtual SenderDomainStatus SenderDomainStatus { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("SenderProvider")]
		public string SenderProvider { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
