#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysPackageSqlScript")]
	public class SysPackageSqlScript: BaseModel {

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

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("SysPackage")]
		public Guid SysPackageId { get; set; }

		[LookupProperty("SysPackage")]
		public virtual SysPackage SysPackage { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("DBEngineType")]
		public int DBEngineType { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("InstallType")]
		public int InstallType { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("IsChanged")]
		public bool IsChanged { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("IsLocked")]
		public bool IsLocked { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("NeedInstall")]
		public bool NeedInstall { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("LastError")]
		public string LastError { get; set; }

		[SchemaProperty("BackwardCompatibilityConfirmed")]
		public bool BackwardCompatibilityConfirmed { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of SysSqlScriptDependency by column DependOnSqlScriptId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSqlScriptDependency">See more about the SysSqlScriptDependency model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSqlScriptDependency.DependOnSqlScriptId))]
		public virtual List<SysSqlScriptDependency> CollectionOfSysSqlScriptDependencyByDependOnSqlScript { get; set; }

		/// <summary>
		/// Collection of SysSqlScriptDependency by column SysSqlScriptId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSqlScriptDependency">See more about the SysSqlScriptDependency model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSqlScriptDependency.SysSqlScriptId))]
		public virtual List<SysSqlScriptDependency> CollectionOfSysSqlScriptDependencyBySysSqlScript { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
