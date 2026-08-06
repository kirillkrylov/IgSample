#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysSettings")]
	public class SysSettings: BaseModel {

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

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Description")]
		public string Description { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Code")]
		public string Code { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ValueTypeName")]
		public string ValueTypeName { get; set; }

		[SchemaProperty("SysFolder")]
		public Guid SysFolderId { get; set; }

		[LookupProperty("SysFolder")]
		public virtual SysSettingsFolder SysFolder { get; set; }

		[SchemaProperty("IsPersonal")]
		public bool IsPersonal { get; set; }

		[SchemaProperty("IsCacheable")]
		public bool IsCacheable { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("ReferenceSchemaUId")]
		public Guid ReferenceSchemaUId { get; set; }

		[SchemaProperty("IsSSPAvailable")]
		public bool IsSSPAvailable { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of SysSettingsInFolder by column SysSettingsId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSettingsInFolder">See more about the SysSettingsInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSettingsInFolder.SysSettingsId))]
		public virtual List<SysSettingsInFolder> CollectionOfSysSettingsInFolderBySysSettings { get; set; }

		/// <summary>
		/// Collection of SysSettingsReferenceSchema by column SysSettingsId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSettingsReferenceSchema">See more about the SysSettingsReferenceSchema model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSettingsReferenceSchema.SysSettingsId))]
		public virtual List<SysSettingsReferenceSchema> CollectionOfSysSettingsReferenceSchemaBySysSettings { get; set; }

		/// <summary>
		/// Collection of SysSettingsValue by column SysSettingsId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSettingsValue">See more about the SysSettingsValue model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSettingsValue.SysSettingsId))]
		public virtual List<SysSettingsValue> CollectionOfSysSettingsValueBySysSettings { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
