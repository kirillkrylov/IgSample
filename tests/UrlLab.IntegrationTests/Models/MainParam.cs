#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("MainParam")]
	public class MainParam: BaseModel {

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

		[SchemaProperty("SubjectSchemaUId")]
		public Guid SubjectSchemaUId { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of CommandParams by column MainParamId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CommandParams">See more about the CommandParams model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CommandParams.MainParamId))]
		public virtual List<CommandParams> CollectionOfCommandParamsByMainParam { get; set; }

		/// <summary>
		/// Collection of Macros by column MainParamId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Macros">See more about the Macros model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Macros.MainParamId))]
		public virtual List<Macros> CollectionOfMacrosByMainParam { get; set; }

		/// <summary>
		/// Collection of MainParamLczOld by column RecordId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MainParamLczOld">See more about the MainParamLczOld model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MainParamLczOld.RecordId))]
		public virtual List<MainParamLczOld> CollectionOfMainParamLczOldByRecord { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
