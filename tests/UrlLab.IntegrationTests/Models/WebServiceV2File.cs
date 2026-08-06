#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("WebServiceV2File")]
	public class WebServiceV2File: BaseModel {

		#region Schema Columns

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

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

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Notes")]
		public string Notes { get; set; }

		[SchemaProperty("LockedBy")]
		public Guid LockedById { get; set; }

		[LookupProperty("LockedBy")]
		public virtual Contact LockedBy { get; set; }

		[SchemaProperty("LockedOn")]
		public DateTime LockedOn { get; set; }

		[SchemaProperty("Type")]
		public Guid TypeId { get; set; }

		[LookupProperty("Type")]
		public virtual FileType Type { get; set; }

		[SchemaProperty("Version")]
		public int Version { get; set; }

		[SchemaProperty("Size")]
		public int Size { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("WebServiceV2")]
		public Guid WebServiceV2Id { get; set; }

		[LookupProperty("WebServiceV2")]
		public virtual VwWebServiceV2 WebServiceV2 { get; set; }

		[SchemaProperty("SysFileStorage")]
		public Guid SysFileStorageId { get; set; }

		[LookupProperty("SysFileStorage")]
		public virtual SysFileContentStorage SysFileStorage { get; set; }

		[SchemaProperty("FileGroup")]
		public Guid FileGroupId { get; set; }

		[LookupProperty("FileGroup")]
		public virtual FileGroup FileGroup { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Tag")]
		public string Tag { get; set; }

		[SchemaProperty("TotalSize")]
		public int TotalSize { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
