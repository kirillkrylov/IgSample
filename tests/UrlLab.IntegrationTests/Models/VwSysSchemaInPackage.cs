#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("VwSysSchemaInPackage")]
	public class VwSysSchemaInPackage: BaseModel {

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
		[SchemaProperty("UId")]
		public Guid UId { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Caption")]
		public string Caption { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ManagerName")]
		public string ManagerName { get; set; }

		[SchemaProperty("Parent")]
		public Guid ParentId { get; set; }

		[LookupProperty("Parent")]
		public virtual VwSysSchemaInPackage Parent { get; set; }

		[SchemaProperty("SysWorkspace")]
		public Guid SysWorkspaceId { get; set; }

		[LookupProperty("SysWorkspace")]
		public virtual SysWorkspace SysWorkspace { get; set; }

		[SchemaProperty("SysPackage")]
		public Guid SysPackageId { get; set; }

		[LookupProperty("SysPackage")]
		public virtual SysPackage SysPackage { get; set; }

		[SchemaProperty("SysPackageUId")]
		public Guid SysPackageUId { get; set; }

		[SchemaProperty("SysPackageLevel")]
		public int SysPackageLevel { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of VwSysClientUnitSchemaInPackage by column ParentId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysClientUnitSchemaInPackage">See more about the VwSysClientUnitSchemaInPackage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysClientUnitSchemaInPackage.ParentId))]
		public virtual List<VwSysClientUnitSchemaInPackage> CollectionOfVwSysClientUnitSchemaInPackageByParent { get; set; }

		/// <summary>
		/// Collection of VwSysEntitySchemaInPackage by column ParentId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysEntitySchemaInPackage">See more about the VwSysEntitySchemaInPackage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysEntitySchemaInPackage.ParentId))]
		public virtual List<VwSysEntitySchemaInPackage> CollectionOfVwSysEntitySchemaInPackageByParent { get; set; }

		/// <summary>
		/// Collection of VwSysSchemaInPackage by column ParentId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysSchemaInPackage">See more about the VwSysSchemaInPackage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysSchemaInPackage.ParentId))]
		public virtual List<VwSysSchemaInPackage> CollectionOfVwSysSchemaInPackageByParent { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
