#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysProcessLog")]
	public class SysProcessLog: BaseModel {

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

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[SchemaProperty("StartDate")]
		public DateTime StartDate { get; set; }

		[SchemaProperty("CompleteDate")]
		public DateTime CompleteDate { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("SysSchema")]
		public Guid SysSchemaId { get; set; }

		[LookupProperty("SysSchema")]
		public virtual SysSchema SysSchema { get; set; }

		[SchemaProperty("Parent")]
		public Guid ParentId { get; set; }

		[LookupProperty("Parent")]
		public virtual SysProcessLog Parent { get; set; }

		[SchemaProperty("Status")]
		public Guid StatusId { get; set; }

		[LookupProperty("Status")]
		public virtual SysProcessStatus Status { get; set; }

		[SchemaProperty("Owner")]
		public Guid OwnerId { get; set; }

		[LookupProperty("Owner")]
		public virtual Contact Owner { get; set; }

		[SchemaProperty("SysWorkspace")]
		public Guid SysWorkspaceId { get; set; }

		[LookupProperty("SysWorkspace")]
		public virtual SysWorkspace SysWorkspace { get; set; }

		[SchemaProperty("DurationInMinutes")]
		public decimal DurationInMinutes { get; set; }

		[SchemaProperty("DurationInDays")]
		public decimal DurationInDays { get; set; }

		[SchemaProperty("DurationInHours")]
		public decimal DurationInHours { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("PackageName")]
		public string PackageName { get; set; }

		[SchemaProperty("Version")]
		public int Version { get; set; }

		[SchemaProperty("DurationInMilliseconds")]
		public decimal DurationInMilliseconds { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ErrorDescription")]
		public string ErrorDescription { get; set; }

		[SchemaProperty("Root")]
		public Guid RootId { get; set; }

		[LookupProperty("Root")]
		public virtual SysProcessLog Root { get; set; }

		[SchemaProperty("PartitionKey")]
		public DateTime PartitionKey { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of SysProcessElementLog by column SysProcessId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessElementLog">See more about the SysProcessElementLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessElementLog.SysProcessId))]
		public virtual List<SysProcessElementLog> CollectionOfSysProcessElementLogBySysProcess { get; set; }

		/// <summary>
		/// Collection of SysProcessEntity by column SysProcessId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessEntity">See more about the SysProcessEntity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessEntity.SysProcessId))]
		public virtual List<SysProcessEntity> CollectionOfSysProcessEntityBySysProcess { get; set; }

		/// <summary>
		/// Collection of SysProcessLog by column ParentId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessLog">See more about the SysProcessLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessLog.ParentId))]
		public virtual List<SysProcessLog> CollectionOfSysProcessLogByParent { get; set; }

		/// <summary>
		/// Collection of SysProcessLog by column RootId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessLog">See more about the SysProcessLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessLog.RootId))]
		public virtual List<SysProcessLog> CollectionOfSysProcessLogByRoot { get; set; }

		/// <summary>
		/// Collection of SysProcessLogInFolder by column SysProcessLogId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessLogInFolder">See more about the SysProcessLogInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessLogInFolder.SysProcessLogId))]
		public virtual List<SysProcessLogInFolder> CollectionOfSysProcessLogInFolderBySysProcessLog { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
