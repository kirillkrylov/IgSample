#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysInactivePackage")]
	public class SysInactivePackage: BaseModel {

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

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Description")]
		public string Description { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("Position")]
		public int Position { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("SysWorkspace")]
		public Guid SysWorkspaceId { get; set; }

		[LookupProperty("SysWorkspace")]
		public virtual SysWorkspace SysWorkspace { get; set; }

		[SchemaProperty("UId")]
		public Guid UId { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Version")]
		public string Version { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Maintainer")]
		public string Maintainer { get; set; }

		[SchemaProperty("Essential")]
		public bool Essential { get; set; }

		[SchemaProperty("Annotation")]
		public string Annotation { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("IsChanged")]
		public bool IsChanged { get; set; }

		[SchemaProperty("IsLocked")]
		public bool IsLocked { get; set; }

		[SchemaProperty("InstallType")]
		public string InstallType { get; set; }

		[SchemaProperty("RepositoryRevisionNumber")]
		public int RepositoryRevisionNumber { get; set; }

		[SchemaProperty("SysRepository")]
		public Guid SysRepositoryId { get; set; }

		[LookupProperty("SysRepository")]
		public virtual SysRepository SysRepository { get; set; }

		/// <summary>
		/// 0 - General, 1 - Assembly
		/// </summary>
		[SchemaProperty("Type")]
		public int Type { get; set; }

		/// <summary>
		/// Path relative to location of package descriptor
		/// </summary>
		[SchemaProperty("ProjectPath")]
		public string ProjectPath { get; set; }

		/// <summary>
		/// Install behavior
		/// </summary>
		[SchemaProperty("InstallBehavior")]
		public int InstallBehavior { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("LicOperations")]
		public string LicOperations { get; set; }

		[SchemaProperty("HierarchyLevel")]
		public int HierarchyLevel { get; set; }

		/// <summary>
		/// Auto = 0, Manual = 1
		/// </summary>
		[SchemaProperty("DeactivationSource")]
		public int DeactivationSource { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of SysInactivePackageInApp by column SysInactivePackageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysInactivePackageInApp">See more about the SysInactivePackageInApp model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysInactivePackageInApp.SysInactivePackageId))]
		public virtual List<SysInactivePackageInApp> CollectionOfSysInactivePackageInAppBySysInactivePackage { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
