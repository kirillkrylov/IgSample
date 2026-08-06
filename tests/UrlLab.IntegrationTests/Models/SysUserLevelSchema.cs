#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysUserLevelSchema")]
	public class SysUserLevelSchema: BaseModel {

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
		[SchemaProperty("Description")]
		public string Description { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Checksum")]
		public string Checksum { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Caption")]
		public string Caption { get; set; }

		[SchemaProperty("UId")]
		public Guid UId { get; set; }

		[SchemaProperty("ExtendParent")]
		public bool ExtendParent { get; set; }

		[SchemaProperty("ClientContentModifiedOn")]
		public DateTime ClientContentModifiedOn { get; set; }

		[SchemaProperty("ParentUId")]
		public Guid ParentUId { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[SchemaProperty("MetaDataModifiedOn")]
		public DateTime MetaDataModifiedOn { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ManagerName")]
		public string ManagerName { get; set; }

		[SchemaProperty("SysAdminUnit")]
		public Guid SysAdminUnitId { get; set; }

		[LookupProperty("SysAdminUnit")]
		public virtual SysAdminUnit SysAdminUnit { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of SysUserLevelLocalizableValue by column SysSchemaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysUserLevelLocalizableValue">See more about the SysUserLevelLocalizableValue model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysUserLevelLocalizableValue.SysSchemaId))]
		public virtual List<SysUserLevelLocalizableValue> CollectionOfSysUserLevelLocalizableValueBySysSchema { get; set; }

		/// <summary>
		/// Collection of SysUserLevelSchemaClientSource by column SysSchemaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysUserLevelSchemaClientSource">See more about the SysUserLevelSchemaClientSource model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysUserLevelSchemaClientSource.SysSchemaId))]
		public virtual List<SysUserLevelSchemaClientSource> CollectionOfSysUserLevelSchemaClientSourceBySysSchema { get; set; }

		/// <summary>
		/// Collection of SysUserLevelSchemaContent by column SysSchemaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysUserLevelSchemaContent">See more about the SysUserLevelSchemaContent model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysUserLevelSchemaContent.SysSchemaId))]
		public virtual List<SysUserLevelSchemaContent> CollectionOfSysUserLevelSchemaContentBySysSchema { get; set; }

		/// <summary>
		/// Collection of SysUserLevelSchemaProperty by column SysSchemaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysUserLevelSchemaProperty">See more about the SysUserLevelSchemaProperty model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysUserLevelSchemaProperty.SysSchemaId))]
		public virtual List<SysUserLevelSchemaProperty> CollectionOfSysUserLevelSchemaPropertyBySysSchema { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
