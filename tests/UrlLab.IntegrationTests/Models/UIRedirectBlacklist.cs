#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	/// <summary>
	/// A collection of URLs that are prohibited from being automatically redirected from the Classic UI to the new Freedom UI. When an end-user opens the direct URL to the Classic UI (ViewModule.aspx or .html), the system will first check if the requested URL is included in the blacklist. If it is, the URL will be opened without any changes. If it's not, the user will be automatically redirected to the corresponding page in the Freedom UI.
	/// 
	/// The purpose of the blacklist is to prevent certain pages from being redirected for various reasons, such as ensuring that certain features or functionality are preserved or avoiding conflicts with other systems or applications.
	/// </summary>
	[ExcludeFromCodeCoverage]
	[Schema("UIRedirectBlacklist")]
	public class UIRedirectBlacklist: BaseModel {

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
		[SchemaProperty("Url")]
		public string Url { get; set; }

		[SchemaProperty("Description")]
		public string Description { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
