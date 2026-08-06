#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("AdditionalParam")]
	public class AdditionalParam: BaseModel {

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

		[SchemaProperty("SubjectColumnUId")]
		public Guid SubjectColumnUId { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ColumnCaption")]
		public string ColumnCaption { get; set; }

		[SchemaProperty("SubjectSchemaUId")]
		public Guid SubjectSchemaUId { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of CommandParams by column AdditionalParamId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CommandParams">See more about the CommandParams model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CommandParams.AdditionalParamId))]
		public virtual List<CommandParams> CollectionOfCommandParamsByAdditionalParam { get; set; }

		/// <summary>
		/// Collection of Macros by column AdditionalParamId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Macros">See more about the Macros model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Macros.AdditionalParamId))]
		public virtual List<Macros> CollectionOfMacrosByAdditionalParam { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
