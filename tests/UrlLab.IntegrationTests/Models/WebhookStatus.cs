#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("WebhookStatus")]
	public class WebhookStatus: BaseModel {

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

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		/// <summary>
		/// Disaster recovery after N minutes
		/// </summary>
		[SchemaProperty("DisasterRecoveryAfter")]
		public int DisasterRecoveryAfter { get; set; }

		/// <summary>
		/// Delete webhooks in this status after N days
		/// </summary>
		[SchemaProperty("DeleteAfterDays")]
		public int DeleteAfterDays { get; set; }

		[SchemaProperty("Color")]
		public string Color { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of Webhook by column StatusId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Webhook">See more about the Webhook model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Webhook.StatusId))]
		public virtual List<Webhook> CollectionOfWebhookByStatus { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
