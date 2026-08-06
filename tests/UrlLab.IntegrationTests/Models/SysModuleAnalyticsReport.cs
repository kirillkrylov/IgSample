#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysModuleAnalyticsReport")]
	public class SysModuleAnalyticsReport: BaseModel {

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
		[SchemaProperty("Caption")]
		public string Caption { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("SysModule")]
		public Guid SysModuleId { get; set; }

		[LookupProperty("SysModule")]
		public virtual SysModule SysModule { get; set; }

		[SchemaProperty("AutoPreview")]
		public bool AutoPreview { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("HelpContextId")]
		public string HelpContextId { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("SysSchemaUId")]
		public Guid SysSchemaUId { get; set; }

		[SchemaProperty("SysOptionsPageSchemaUId")]
		public Guid SysOptionsPageSchemaUId { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ModuleSchemaName")]
		public string ModuleSchemaName { get; set; }

		[SchemaProperty("Logo")]
		public string LogoId { get; set; }

		[LookupProperty("Logo")]
		public virtual SysImage Logo { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("Type")]
		public Guid TypeId { get; set; }

		[LookupProperty("Type")]
		public virtual SysModuleReportType Type { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of SysModuleAnalyticsReportLczOld by column RecordId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleAnalyticsReportLczOld">See more about the SysModuleAnalyticsReportLczOld model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleAnalyticsReportLczOld.RecordId))]
		public virtual List<SysModuleAnalyticsReportLczOld> CollectionOfSysModuleAnalyticsReportLczOldByRecord { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
