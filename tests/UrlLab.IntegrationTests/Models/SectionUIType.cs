#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	/// <summary>
	/// Section UI type
	/// </summary>
	[ExcludeFromCodeCoverage]
	[Schema("SectionUIType")]
	public class SectionUIType: BaseModel {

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

		/// <summary>
		/// Code
		/// </summary>
		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Code")]
		public string Code { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of SysModuleByUIType by column SectionUITypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleByUIType">See more about the SysModuleByUIType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleByUIType.SectionUITypeId))]
		public virtual List<SysModuleByUIType> CollectionOfSysModuleByUITypeBySectionUIType { get; set; }

		/// <summary>
		/// Collection of SysModuleInWorkplaceByUIType by column SectionUITypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleInWorkplaceByUIType">See more about the SysModuleInWorkplaceByUIType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleInWorkplaceByUIType.SectionUITypeId))]
		public virtual List<SysModuleInWorkplaceByUIType> CollectionOfSysModuleInWorkplaceByUITypeBySectionUIType { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
