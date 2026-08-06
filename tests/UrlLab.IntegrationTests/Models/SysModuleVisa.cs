#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysModuleVisa")]
	public class SysModuleVisa: BaseModel {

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

		[SchemaProperty("UseCustomNotificationProvider")]
		public bool UseCustomNotificationProvider { get; set; }

		[SchemaProperty("VisaSchemaUId")]
		public Guid VisaSchemaUId { get; set; }

		[SchemaProperty("MasterColumnUId")]
		public Guid MasterColumnUId { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of Portal_SysModule by column SysModuleVisaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Portal_SysModule">See more about the Portal_SysModule model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Portal_SysModule.SysModuleVisaId))]
		public virtual List<Portal_SysModule> CollectionOfPortal_SysModuleBySysModuleVisa { get; set; }

		/// <summary>
		/// Collection of SysModule by column SysModuleVisaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModule">See more about the SysModule model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModule.SysModuleVisaId))]
		public virtual List<SysModule> CollectionOfSysModuleBySysModuleVisa { get; set; }

		/// <summary>
		/// Collection of SysModuleByUIType by column SysModuleVisaId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleByUIType">See more about the SysModuleByUIType model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleByUIType.SysModuleVisaId))]
		public virtual List<SysModuleByUIType> CollectionOfSysModuleByUITypeBySysModuleVisa { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
