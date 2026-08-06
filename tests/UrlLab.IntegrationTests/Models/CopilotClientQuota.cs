#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	/// <summary>
	/// The usage and limit for client
	/// </summary>
	[ExcludeFromCodeCoverage]
	[Schema("CopilotClientQuota")]
	public class CopilotClientQuota: BaseModel {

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
		/// The maximum number of allocated tokens
		/// </summary>
		[SchemaProperty("TokensLimit")]
		public int TokensLimit { get; set; }

		/// <summary>
		/// The number of client tokens used
		/// </summary>
		[SchemaProperty("TokensUsage")]
		public int TokensUsage { get; set; }

		/// <summary>
		/// The remaining number of available tokens
		/// </summary>
		[SchemaProperty("TokensAvailable")]
		public int TokensAvailable { get; set; }

		/// <summary>
		/// The number of client actions used
		/// </summary>
		[SchemaProperty("ActionsUsage")]
		public int ActionsUsage { get; set; }

		/// <summary>
		/// The maximum number of allocated actions
		/// </summary>
		[SchemaProperty("ActionsLimit")]
		public int ActionsLimit { get; set; }

		/// <summary>
		/// The remaining number of available actions
		/// </summary>
		[SchemaProperty("ActionsAvailable")]
		public int ActionsAvailable { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
