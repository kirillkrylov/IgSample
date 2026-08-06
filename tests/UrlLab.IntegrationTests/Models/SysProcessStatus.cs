#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysProcessStatus")]
	public class SysProcessStatus: BaseModel {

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

		[SchemaProperty("Value")]
		public int Value { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of SysBasePrcElLog by column StatusId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysBasePrcElLog">See more about the SysBasePrcElLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysBasePrcElLog.StatusId))]
		public virtual List<SysBasePrcElLog> CollectionOfSysBasePrcElLogByStatus { get; set; }

		/// <summary>
		/// Collection of SysPrcElHistoryLog by column StatusId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPrcElHistoryLog">See more about the SysPrcElHistoryLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPrcElHistoryLog.StatusId))]
		public virtual List<SysPrcElHistoryLog> CollectionOfSysPrcElHistoryLogByStatus { get; set; }

		/// <summary>
		/// Collection of SysPrcHistoryLog by column StatusId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysPrcHistoryLog">See more about the SysPrcHistoryLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysPrcHistoryLog.StatusId))]
		public virtual List<SysPrcHistoryLog> CollectionOfSysPrcHistoryLogByStatus { get; set; }

		/// <summary>
		/// Collection of SysProcessElementLog by column StatusId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessElementLog">See more about the SysProcessElementLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessElementLog.StatusId))]
		public virtual List<SysProcessElementLog> CollectionOfSysProcessElementLogByStatus { get; set; }

		/// <summary>
		/// Collection of SysProcessLog by column StatusId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessLog">See more about the SysProcessLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessLog.StatusId))]
		public virtual List<SysProcessLog> CollectionOfSysProcessLogByStatus { get; set; }

		/// <summary>
		/// Collection of VwSysProcessElementLog by column StatusId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysProcessElementLog">See more about the VwSysProcessElementLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysProcessElementLog.StatusId))]
		public virtual List<VwSysProcessElementLog> CollectionOfVwSysProcessElementLogByStatus { get; set; }

		/// <summary>
		/// Collection of VwSysProcessLog by column StatusId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysProcessLog">See more about the VwSysProcessLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysProcessLog.StatusId))]
		public virtual List<VwSysProcessLog> CollectionOfVwSysProcessLogByStatus { get; set; }

		/// <summary>
		/// Collection of VwSysProcessMILog by column StatusId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysProcessMILog">See more about the VwSysProcessMILog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysProcessMILog.StatusId))]
		public virtual List<VwSysProcessMILog> CollectionOfVwSysProcessMILogByStatus { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
