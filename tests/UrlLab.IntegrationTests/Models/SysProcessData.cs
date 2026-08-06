#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysProcessData")]
	public class SysProcessData: BaseModel {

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
		[SchemaProperty("SysSchema")]
		public Guid SysSchemaId { get; set; }

		[LookupProperty("SysSchema")]
		public virtual SysSchema SysSchema { get; set; }

		[SchemaProperty("Parent")]
		public Guid ParentId { get; set; }

		[LookupProperty("Parent")]
		public virtual SysProcessData Parent { get; set; }

		[SchemaProperty("Owner")]
		public Guid OwnerId { get; set; }

		[LookupProperty("Owner")]
		public virtual Contact Owner { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("Status")]
		public int Status { get; set; }

		[SchemaProperty("SchemaElementUId")]
		public Guid SchemaElementUId { get; set; }

		[SchemaProperty("DataVersion")]
		public int DataVersion { get; set; }

		[SchemaProperty("Root")]
		public Guid RootId { get; set; }

		[LookupProperty("Root")]
		public virtual SysProcessData Root { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of SysProcessData by column ParentId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessData">See more about the SysProcessData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessData.ParentId))]
		public virtual List<SysProcessData> CollectionOfSysProcessDataByParent { get; set; }

		/// <summary>
		/// Collection of SysProcessData by column RootId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessData">See more about the SysProcessData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessData.RootId))]
		public virtual List<SysProcessData> CollectionOfSysProcessDataByRoot { get; set; }

		/// <summary>
		/// Collection of SysProcessElementData by column SysProcessId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessElementData">See more about the SysProcessElementData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessElementData.SysProcessId))]
		public virtual List<SysProcessElementData> CollectionOfSysProcessElementDataBySysProcess { get; set; }

		/// <summary>
		/// Collection of SysProcessFile by column SysProcessId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessFile">See more about the SysProcessFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessFile.SysProcessId))]
		public virtual List<SysProcessFile> CollectionOfSysProcessFileBySysProcess { get; set; }

		/// <summary>
		/// Collection of VwProcessDashboard by column ProcessDataId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwProcessDashboard">See more about the VwProcessDashboard model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwProcessDashboard.ProcessDataId))]
		public virtual List<VwProcessDashboard> CollectionOfVwProcessDashboardByProcessData { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
