#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysRepository")]
	public class SysRepository: BaseModel {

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

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Address")]
		public string Address { get; set; }

		[SchemaProperty("IsActive")]
		public bool IsActive { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of SysInactivePackage by column SysRepositoryId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysInactivePackage">See more about the SysInactivePackage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysInactivePackage.SysRepositoryId))]
		public virtual List<SysInactivePackage> CollectionOfSysInactivePackageBySysRepository { get; set; }

		/// <summary>
		/// Collection of SysPackage by column SysRepositoryId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPackage">See more about the SysPackage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPackage.SysRepositoryId))]
		public virtual List<SysPackage> CollectionOfSysPackageBySysRepository { get; set; }

		/// <summary>
		/// Collection of SysRepositoryUser by column SysRepositoryId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysRepositoryUser">See more about the SysRepositoryUser model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysRepositoryUser.SysRepositoryId))]
		public virtual List<SysRepositoryUser> CollectionOfSysRepositoryUserBySysRepository { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
