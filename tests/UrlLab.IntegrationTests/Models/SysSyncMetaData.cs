#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysSyncMetaData")]
	public class SysSyncMetaData: BaseModel {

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
		[SchemaProperty("SyncSchemaName")]
		public string SyncSchemaName { get; set; }

		[SchemaProperty("RemoteId")]
		public string RemoteId { get; set; }

		[SchemaProperty("LocalId")]
		public Guid LocalId { get; set; }

		[SchemaProperty("RemoteStoreId")]
		public Guid RemoteStoreId { get; set; }

		[SchemaProperty("IsLocalDeleted")]
		public bool IsLocalDeleted { get; set; }

		[SchemaProperty("IsRemoteDeleted")]
		public bool IsRemoteDeleted { get; set; }

		[SchemaProperty("ModifiedInStoreId")]
		public Guid ModifiedInStoreId { get; set; }

		[SchemaProperty("Version")]
		public DateTime Version { get; set; }

		[SchemaProperty("CreatedInStoreId")]
		public Guid CreatedInStoreId { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("RemoteItemName")]
		public string RemoteItemName { get; set; }

		[SchemaProperty("SchemaOrder")]
		public int SchemaOrder { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ExtraParameters")]
		public string ExtraParameters { get; set; }

		[SchemaProperty("LocalState")]
		public int LocalState { get; set; }

		[SchemaProperty("RemoteState")]
		public int RemoteState { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
