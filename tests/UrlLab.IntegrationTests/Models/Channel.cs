#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	/// <summary>
	/// Defines the list of chat channels to receive messages from various messengers and social media platforms for centralized communication management.
	/// </summary>
	[ExcludeFromCodeCoverage]
	[Schema("Channel")]
	public class Channel: BaseModel {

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

		[SchemaProperty("Name")]
		public string Name { get; set; }

		[SchemaProperty("Provider")]
		public Guid ProviderId { get; set; }

		[LookupProperty("Provider")]
		public virtual ChannelProvider Provider { get; set; }

		[SchemaProperty("MsgSettingsId")]
		public Guid MsgSettingsId { get; set; }

		[SchemaProperty("ChatQueue")]
		public Guid ChatQueueId { get; set; }

		[LookupProperty("ChatQueue")]
		public virtual ChatQueue ChatQueue { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Source")]
		public string Source { get; set; }

		[SchemaProperty("IsActive")]
		public bool IsActive { get; set; }

		[SchemaProperty("Language")]
		public Guid LanguageId { get; set; }

		[LookupProperty("Language")]
		public virtual SysLanguage Language { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ErrorCode")]
		public string ErrorCode { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of ChatMessages by column ChannelId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ChatMessages">See more about the ChatMessages model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ChatMessages.ChannelId))]
		public virtual List<ChatMessages> CollectionOfChatMessagesByChannel { get; set; }

		/// <summary>
		/// Collection of ContactIdentity by column ChannelId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactIdentity">See more about the ContactIdentity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactIdentity.ChannelId))]
		public virtual List<ContactIdentity> CollectionOfContactIdentityByChannel { get; set; }

		/// <summary>
		/// Collection of OmniChat by column ChannelId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmniChat">See more about the OmniChat model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmniChat.ChannelId))]
		public virtual List<OmniChat> CollectionOfOmniChatByChannel { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
