#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	/// <summary>
	/// Stores legacy landing pages built with the old web-to-object mechanism for capturing leads or event registrations. This object is deprecated — use the modern LandingPage object instead for better tracking, integration, and performance
	/// </summary>
	[ExcludeFromCodeCoverage]
	[Schema("GeneratedWebForm")]
	public class GeneratedWebForm: BaseModel {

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
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[SchemaProperty("Description")]
		public string Description { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ExternalURL")]
		public string ExternalURL { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ReturnURL")]
		public string ReturnURL { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("EntityDefaultValues")]
		public string EntityDefaultValues { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("FormFields")]
		public string FormFields { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Body")]
		public string Body { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("State")]
		public Guid StateId { get; set; }

		[LookupProperty("State")]
		public virtual LendingState State { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Notes")]
		public string Notes { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("Owner")]
		public Guid OwnerId { get; set; }

		[LookupProperty("Owner")]
		public virtual Contact Owner { get; set; }

		[SchemaProperty("CreateContact")]
		public bool CreateContact { get; set; }

		[SchemaProperty("Type")]
		public Guid TypeId { get; set; }

		[LookupProperty("Type")]
		public virtual LandingType Type { get; set; }

		[SchemaProperty("IdentificationProcess")]
		public Guid IdentificationProcessId { get; set; }

		[LookupProperty("IdentificationProcess")]
		public virtual WebFormContactIdentifier IdentificationProcess { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of GeneratedWebFormFile by column GeneratedWebFormId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.GeneratedWebFormFile">See more about the GeneratedWebFormFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.GeneratedWebFormFile.GeneratedWebFormId))]
		public virtual List<GeneratedWebFormFile> CollectionOfGeneratedWebFormFileByGeneratedWebForm { get; set; }

		/// <summary>
		/// Collection of GeneratedWebFormInFolder by column GeneratedWebFormId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.GeneratedWebFormInFolder">See more about the GeneratedWebFormInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.GeneratedWebFormInFolder.GeneratedWebFormId))]
		public virtual List<GeneratedWebFormInFolder> CollectionOfGeneratedWebFormInFolderByGeneratedWebForm { get; set; }

		/// <summary>
		/// Collection of GeneratedWebFormInTag by column EntityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.GeneratedWebFormInTag">See more about the GeneratedWebFormInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.GeneratedWebFormInTag.EntityId))]
		public virtual List<GeneratedWebFormInTag> CollectionOfGeneratedWebFormInTagByEntity { get; set; }

		/// <summary>
		/// Collection of LandingObjectDefaults by column LandingId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LandingObjectDefaults">See more about the LandingObjectDefaults model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LandingObjectDefaults.LandingId))]
		public virtual List<LandingObjectDefaults> CollectionOfLandingObjectDefaultsByLanding { get; set; }

		/// <summary>
		/// Collection of WebFormData by column WebFormId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebFormData">See more about the WebFormData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebFormData.WebFormId))]
		public virtual List<WebFormData> CollectionOfWebFormDataByWebForm { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
