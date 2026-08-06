#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("PortalSchemaAccessList")]
	public class PortalSchemaAccessList: BaseModel {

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

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("AccessEntitySchemaName")]
		public string AccessEntitySchemaName { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("SchemaUId")]
		public Guid SchemaUId { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of PortalColumnAccessList by column PortalSchemaListId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.PortalColumnAccessList">See more about the PortalColumnAccessList model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.PortalColumnAccessList.PortalSchemaListId))]
		public virtual List<PortalColumnAccessList> CollectionOfPortalColumnAccessListByPortalSchemaList { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
