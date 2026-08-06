#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysDataSegment")]
	public class SysDataSegment: BaseModel {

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
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("SegmentDataTableName")]
		public string SegmentDataTableName { get; set; }

		[SchemaProperty("SysStatus")]
		public Guid SysStatusId { get; set; }

		[LookupProperty("SysStatus")]
		public virtual SysSegmentSystemStatus SysStatus { get; set; }

		[SchemaProperty("SysRefreshMode")]
		public Guid SysRefreshModeId { get; set; }

		[LookupProperty("SysRefreshMode")]
		public virtual SysSegmentRefreshMode SysRefreshMode { get; set; }

		[SchemaProperty("SysExitMode")]
		public Guid SysExitModeId { get; set; }

		[LookupProperty("SysExitMode")]
		public virtual SysSegmentExitMode SysExitMode { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ExitFilterData")]
		public string ExitFilterData { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("EntryFilterData")]
		public string EntryFilterData { get; set; }

		[SchemaProperty("EntitySchema")]
		public Guid EntitySchemaId { get; set; }

		[LookupProperty("EntitySchema")]
		public virtual VwEntityObjects EntitySchema { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Description")]
		public string Description { get; set; }

		[SchemaProperty("SysUserStatus")]
		public Guid SysUserStatusId { get; set; }

		[LookupProperty("SysUserStatus")]
		public virtual SysSegmentUserStatus SysUserStatus { get; set; }

		[SchemaProperty("RecordCount")]
		public int RecordCount { get; set; }

		[SchemaProperty("LastActualizationDuration")]
		public int LastActualizationDuration { get; set; }

		[SchemaProperty("LastActualizationDate")]
		public DateTime LastActualizationDate { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("LastActualizationError")]
		public string LastActualizationError { get; set; }

		[SchemaProperty("IsUsableWhileUpdating")]
		public bool IsUsableWhileUpdating { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
