#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	/// <summary>
	/// Represents incoming webhooks from third-party services to extend Creatio functionality through automated callbacks, enabling event-driven data imports and process execution without custom coding.
	/// </summary>
	[ExcludeFromCodeCoverage]
	[Schema("Webhook")]
	public class Webhook: BaseModel {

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
		[SchemaProperty("ApiKey")]
		public string ApiKey { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("SourceUrl")]
		public string SourceUrl { get; set; }

		/// <summary>
		/// Indicates the external platform or system that triggered the webhook, helping teams trace data origin and monitor integration performance.
		/// </summary>
		[SchemaProperty("WebhookSource")]
		public string WebhookSource { get; set; }

		[SchemaProperty("ContentType")]
		public string ContentType { get; set; }

		/// <summary>
		/// Specifies the data format used in the webhook payload, ensuring recipients know how to interpret and process incoming information.
		/// </summary>
		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Headers")]
		public string Headers { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("QueryParameters")]
		public string QueryParameters { get; set; }

		/// <summary>
		/// Contains the full data payload sent by the webhook, showing the information passed from the source system to support event handling or record updates.
		/// </summary>
		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("RequestBody")]
		public string RequestBody { get; set; }

		[SchemaProperty("Status")]
		public Guid StatusId { get; set; }

		[LookupProperty("Status")]
		public virtual WebhookStatus Status { get; set; }

		[SchemaProperty("BatchId")]
		public Guid BatchId { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of WebhookLog by column WebhookId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebhookLog">See more about the WebhookLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebhookLog.WebhookId))]
		public virtual List<WebhookLog> CollectionOfWebhookLogByWebhook { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
