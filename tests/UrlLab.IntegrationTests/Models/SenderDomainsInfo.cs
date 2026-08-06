#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SenderDomainsInfo")]
	public class SenderDomainsInfo: BaseModel {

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

		[SchemaProperty("Message")]
		public string Message { get; set; }

		[SchemaProperty("Code")]
		public int Code { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Status")]
		public string Status { get; set; }

		[SchemaProperty("DomainValidationRecord")]
		public string DomainValidationRecord { get; set; }

		[SchemaProperty("DmarkValue")]
		public string DmarkValue { get; set; }

		[SchemaProperty("SpfValue")]
		public string SpfValue { get; set; }

		[SchemaProperty("DKIMRecord")]
		public string DKIMRecord { get; set; }

		[SchemaProperty("DefaultDKIMKey")]
		public string DefaultDKIMKey { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("CacheKey")]
		public string CacheKey { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of SenderDomain by column SenderDomainsInfoId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SenderDomain">See more about the SenderDomain model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SenderDomain.SenderDomainsInfoId))]
		public virtual List<SenderDomain> CollectionOfSenderDomainBySenderDomainsInfo { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
