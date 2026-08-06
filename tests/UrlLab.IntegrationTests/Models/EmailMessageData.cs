#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("EmailMessageData")]
	public class EmailMessageData: BaseModel {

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

		[SchemaProperty("Activity")]
		public Guid ActivityId { get; set; }

		[LookupProperty("Activity")]
		public virtual Activity Activity { get; set; }

		[SchemaProperty("Owner")]
		public Guid OwnerId { get; set; }

		[LookupProperty("Owner")]
		public virtual Contact Owner { get; set; }

		[SchemaProperty("Role")]
		public Guid RoleId { get; set; }

		[LookupProperty("Role")]
		public virtual ActivityParticipantRole Role { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Headers")]
		public string Headers { get; set; }

		[SchemaProperty("IsNeedProcess")]
		public bool IsNeedProcess { get; set; }

		[SchemaProperty("MailboxSyncSettings")]
		public Guid MailboxSyncSettingsId { get; set; }

		[LookupProperty("MailboxSyncSettings")]
		public virtual MailboxSyncSettings MailboxSyncSettings { get; set; }

		[SchemaProperty("MessageId")]
		public string MessageId { get; set; }

		[SchemaProperty("InReplyTo")]
		public string InReplyTo { get; set; }

		[SchemaProperty("ParentMessage")]
		public Guid ParentMessageId { get; set; }

		[LookupProperty("ParentMessage")]
		public virtual EmailMessageData ParentMessage { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("SyncSessionId")]
		public string SyncSessionId { get; set; }

		[SchemaProperty("ExchangeThreadId")]
		public Guid ExchangeThreadId { get; set; }

		[SchemaProperty("ExchangeThreadPosition")]
		public int ExchangeThreadPosition { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("References")]
		public string References { get; set; }

		[SchemaProperty("ConversationId")]
		public Guid ConversationId { get; set; }

		[SchemaProperty("SendDate")]
		public DateTime SendDate { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of EmailMessageData by column ParentMessageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailMessageData">See more about the EmailMessageData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailMessageData.ParentMessageId))]
		public virtual List<EmailMessageData> CollectionOfEmailMessageDataByParentMessage { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
