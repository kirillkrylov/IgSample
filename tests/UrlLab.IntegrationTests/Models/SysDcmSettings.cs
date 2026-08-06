#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysDcmSettings")]
	public class SysDcmSettings: BaseModel {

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

		[SchemaProperty("SysModuleEntity")]
		public Guid SysModuleEntityId { get; set; }

		[LookupProperty("SysModuleEntity")]
		public virtual SysModuleEntity SysModuleEntity { get; set; }

		[SchemaProperty("StageColumnUId")]
		public Guid StageColumnUId { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Filters")]
		public string Filters { get; set; }

		[SchemaProperty("DefaultSchemaUId")]
		public Guid DefaultSchemaUId { get; set; }

		[SchemaProperty("SysSchemaUId")]
		public Guid SysSchemaUId { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of SysDcmSchemaInSettings by column SysDcmSettingsId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysDcmSchemaInSettings">See more about the SysDcmSchemaInSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysDcmSchemaInSettings.SysDcmSettingsId))]
		public virtual List<SysDcmSchemaInSettings> CollectionOfSysDcmSchemaInSettingsBySysDcmSettings { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
