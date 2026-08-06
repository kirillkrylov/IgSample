#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("KnwSource")]
	public class KnwSource: BaseModel {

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
		[SchemaProperty("KnwProviderConnection")]
		public Guid KnwProviderConnectionId { get; set; }

		[LookupProperty("KnwProviderConnection")]
		public virtual KnwProviderConnection KnwProviderConnection { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("KnwProvider")]
		public Guid KnwProviderId { get; set; }

		[LookupProperty("KnwProvider")]
		public virtual KnwProvider KnwProvider { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("Description")]
		public string Description { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[SchemaProperty("KnwSourceStatus")]
		public Guid KnwSourceStatusId { get; set; }

		[LookupProperty("KnwSourceStatus")]
		public virtual KnwSourceStatus KnwSourceStatus { get; set; }

		[SchemaProperty("LastIndexedOn")]
		public DateTime LastIndexedOn { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("KnwSourceConfig")]
		public string KnwSourceConfig { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of KnwIndexingSession by column KnwSourceId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnwIndexingSession">See more about the KnwIndexingSession model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnwIndexingSession.KnwSourceId))]
		public virtual List<KnwIndexingSession> CollectionOfKnwIndexingSessionByKnwSource { get; set; }

		/// <summary>
		/// Collection of KnwSourceFile by column KnwSourceId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnwSourceFile">See more about the KnwSourceFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnwSourceFile.KnwSourceId))]
		public virtual List<KnwSourceFile> CollectionOfKnwSourceFileByKnwSource { get; set; }

		/// <summary>
		/// Collection of KnwSourceInSkill by column KnwSourceId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnwSourceInSkill">See more about the KnwSourceInSkill model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnwSourceInSkill.KnwSourceId))]
		public virtual List<KnwSourceInSkill> CollectionOfKnwSourceInSkillByKnwSource { get; set; }

		/// <summary>
		/// Collection of KnwSrcEventsOutbox by column KnwSourceId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnwSrcEventsOutbox">See more about the KnwSrcEventsOutbox model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnwSrcEventsOutbox.KnwSourceId))]
		public virtual List<KnwSrcEventsOutbox> CollectionOfKnwSrcEventsOutboxByKnwSource { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
