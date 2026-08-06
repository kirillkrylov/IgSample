#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysLicPackage")]
	public class SysLicPackage: BaseModel {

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

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("PublicKey")]
		public string PublicKey { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Operations")]
		public string Operations { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Key")]
		public string Key { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("UseUserAssociation")]
		public bool UseUserAssociation { get; set; }

		[SchemaProperty("IsSsp")]
		public bool IsSsp { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of SysLic by column SysLicPackageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysLic">See more about the SysLic model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysLic.SysLicPackageId))]
		public virtual List<SysLic> CollectionOfSysLicBySysLicPackage { get; set; }

		/// <summary>
		/// Collection of SysLicPackageInRole by column SysLicPackageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysLicPackageInRole">See more about the SysLicPackageInRole model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysLicPackageInRole.SysLicPackageId))]
		public virtual List<SysLicPackageInRole> CollectionOfSysLicPackageInRoleBySysLicPackage { get; set; }

		/// <summary>
		/// Collection of SysLicUser by column SysLicPackageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysLicUser">See more about the SysLicUser model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysLicUser.SysLicPackageId))]
		public virtual List<SysLicUser> CollectionOfSysLicUserBySysLicPackage { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
