#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	/// <summary>
	/// Macros message entity
	/// </summary>
	[ExcludeFromCodeCoverage]
	[Schema("OmniMessageMacros")]
	public class OmniMessageMacros: BaseModel {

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

		/// <summary>
		/// Explanation of macros parameters
		/// </summary>
		[SchemaProperty("Description")]
		public string Description { get; set; }

		/// <summary>
		/// Name of the C# class for processing macros
		/// </summary>
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ConvertorClass")]
		public string ConvertorClass { get; set; }

		/// <summary>
		/// Message template with placeholders (e.g., {0})
		/// </summary>
		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Macros")]
		public string Macros { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Code")]
		public string Code { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of OmniMesMacrosDetails by column MacrosId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmniMesMacrosDetails">See more about the OmniMesMacrosDetails model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmniMesMacrosDetails.MacrosId))]
		public virtual List<OmniMesMacrosDetails> CollectionOfOmniMesMacrosDetailsByMacros { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
