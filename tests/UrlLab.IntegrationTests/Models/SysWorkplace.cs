#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysWorkplace")]
	public class SysWorkplace: BaseModel {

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

		[SchemaProperty("Position")]
		public int Position { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[SchemaProperty("IsPersonal")]
		public bool IsPersonal { get; set; }

		[SchemaProperty("LoaderId")]
		public Guid LoaderId { get; set; }

		[SchemaProperty("SysApplicationClientType")]
		public Guid SysApplicationClientTypeId { get; set; }

		[LookupProperty("SysApplicationClientType")]
		public virtual SysApplicationClientType SysApplicationClientType { get; set; }

		[SchemaProperty("Type")]
		public Guid TypeId { get; set; }

		[LookupProperty("Type")]
		public virtual SysWorkplaceType Type { get; set; }

		[SchemaProperty("HomePageUId")]
		public Guid HomePageUId { get; set; }

		[SchemaProperty("UseOnlyShell")]
		public bool UseOnlyShell { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of SysAdminUnitInWorkplace by column SysWorkplaceId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminUnitInWorkplace">See more about the SysAdminUnitInWorkplace model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminUnitInWorkplace.SysWorkplaceId))]
		public virtual List<SysAdminUnitInWorkplace> CollectionOfSysAdminUnitInWorkplaceBySysWorkplace { get; set; }

		/// <summary>
		/// Collection of SysModuleInWorkplace by column SysWorkplaceId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleInWorkplace">See more about the SysModuleInWorkplace model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleInWorkplace.SysWorkplaceId))]
		public virtual List<SysModuleInWorkplace> CollectionOfSysModuleInWorkplaceBySysWorkplace { get; set; }

		/// <summary>
		/// Collection of SysModuleInWorkplaceByUIType by column SysWorkplaceId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleInWorkplaceByUIType">See more about the SysModuleInWorkplaceByUIType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleInWorkplaceByUIType.SysWorkplaceId))]
		public virtual List<SysModuleInWorkplaceByUIType> CollectionOfSysModuleInWorkplaceByUITypeBySysWorkplace { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
