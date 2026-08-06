#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysModuleReport")]
	public class SysModuleReport: BaseModel {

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
		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Caption")]
		public string Caption { get; set; }

		[SchemaProperty("SysModule")]
		public Guid SysModuleId { get; set; }

		[LookupProperty("SysModule")]
		public virtual SysModule SysModule { get; set; }

		[SchemaProperty("AutoPreview")]
		public bool AutoPreview { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("HelpContextId")]
		public string HelpContextId { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("MacrosList")]
		public string MacrosList { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("Type")]
		public Guid TypeId { get; set; }

		[LookupProperty("Type")]
		public virtual SysModuleReportType Type { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("FileName")]
		public string FileName { get; set; }

		[SchemaProperty("SysReportSchemaUId")]
		public Guid SysReportSchemaUId { get; set; }

		[SchemaProperty("SysOptionsPageSchemaUId")]
		public Guid SysOptionsPageSchemaUId { get; set; }

		[SchemaProperty("ShowInSection")]
		public bool ShowInSection { get; set; }

		[SchemaProperty("ShowInCard")]
		public bool ShowInCard { get; set; }

		[SchemaProperty("ConvertInPDF")]
		public bool ConvertInPDF { get; set; }

		[SchemaProperty("TypeColumnValue")]
		public Guid TypeColumnValue { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("MacrosSettings")]
		public string MacrosSettings { get; set; }

		[SchemaProperty("SysEntitySchema")]
		public Guid SysEntitySchemaId { get; set; }

		[LookupProperty("SysEntitySchema")]
		public virtual VwEntityObjects SysEntitySchema { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of SysModuleReportInPackage by column SysModuleReportId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleReportInPackage">See more about the SysModuleReportInPackage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleReportInPackage.SysModuleReportId))]
		public virtual List<SysModuleReportInPackage> CollectionOfSysModuleReportInPackageBySysModuleReport { get; set; }

		/// <summary>
		/// Collection of SysModuleReportLczOld by column RecordId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleReportLczOld">See more about the SysModuleReportLczOld model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleReportLczOld.RecordId))]
		public virtual List<SysModuleReportLczOld> CollectionOfSysModuleReportLczOldByRecord { get; set; }

		/// <summary>
		/// Collection of SysModuleReportTable by column SysModuleReportId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysModuleReportTable">See more about the SysModuleReportTable model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysModuleReportTable.SysModuleReportId))]
		public virtual List<SysModuleReportTable> CollectionOfSysModuleReportTableBySysModuleReport { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
