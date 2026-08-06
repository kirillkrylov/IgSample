#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("ComTypebyCommunication")]
	public class ComTypebyCommunication: BaseModel {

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

		[SchemaProperty("CommunicationType")]
		public Guid CommunicationTypeId { get; set; }

		[LookupProperty("CommunicationType")]
		public virtual CommunicationType CommunicationType { get; set; }

		[SchemaProperty("Communication")]
		public Guid CommunicationId { get; set; }

		[LookupProperty("Communication")]
		public virtual Communication Communication { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
