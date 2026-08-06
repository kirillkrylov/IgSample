#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	/// <summary>
	/// Represents chat conversations between customers and support agents across integrated channels to manage real-time communication and issue resolution.
	/// </summary>
	[ExcludeFromCodeCoverage]
	[Schema("OmniChat")]
	public class OmniChat: BaseModel {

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

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Notes")]
		public string Notes { get; set; }

		[SchemaProperty("Status")]
		public Guid StatusId { get; set; }

		[LookupProperty("Status")]
		public virtual OmnichannelChatStatus Status { get; set; }

		[SchemaProperty("CloseDate")]
		public DateTime CloseDate { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ChatPreview")]
		public string ChatPreview { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Conversation")]
		public string Conversation { get; set; }

		[SchemaProperty("Contact")]
		public Guid ContactId { get; set; }

		[LookupProperty("Contact")]
		public virtual Contact Contact { get; set; }

		[SchemaProperty("Channel")]
		public Guid ChannelId { get; set; }

		[LookupProperty("Channel")]
		public virtual Channel Channel { get; set; }

		[SchemaProperty("Operator")]
		public Guid OperatorId { get; set; }

		[LookupProperty("Operator")]
		public virtual SysAdminUnit Operator { get; set; }

		[SchemaProperty("UnprocessedMsgCount")]
		public int UnprocessedMsgCount { get; set; }

		[SchemaProperty("ChatStartDate")]
		public DateTime ChatStartDate { get; set; }

		[SchemaProperty("ChatEndDate")]
		public DateTime ChatEndDate { get; set; }

		[SchemaProperty("FirstReplyTime")]
		public int FirstReplyTime { get; set; }

		[SchemaProperty("AcceptDate")]
		public DateTime AcceptDate { get; set; }

		[SchemaProperty("DirectedOperator")]
		public Guid DirectedOperatorId { get; set; }

		[LookupProperty("DirectedOperator")]
		public virtual SysAdminUnit DirectedOperator { get; set; }

		[SchemaProperty("ChatDuration")]
		public int ChatDuration { get; set; }

		[SchemaProperty("CompletionDate")]
		public DateTime CompletionDate { get; set; }

		/// <summary>
		/// Parent chat for current chat
		/// </summary>
		[SchemaProperty("Parent")]
		public Guid ParentId { get; set; }

		/// <inheritdoc cref="ParentId"/>
		[LookupProperty("Parent")]
		public virtual OmniChat Parent { get; set; }

		[SchemaProperty("LastMessageDirection")]
		public int LastMessageDirection { get; set; }

		/// <summary>
		/// Queue of the Chat
		/// </summary>
		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("Queue")]
		public Guid QueueId { get; set; }

		/// <inheritdoc cref="QueueId"/>
		[LookupProperty("Queue")]
		public virtual ChatQueue Queue { get; set; }

		/// <summary>
		/// Indicates whether the chat requires translation
		/// </summary>
		[SchemaProperty("NeedsTranslation")]
		public bool NeedsTranslation { get; set; }

		/// <summary>
		/// The language in which the contact from this chat communicates
		/// </summary>
		[SchemaProperty("Language")]
		public Guid LanguageId { get; set; }

		/// <inheritdoc cref="LanguageId"/>
		[LookupProperty("Language")]
		public virtual SysLanguage Language { get; set; }

		/// <summary>
		/// The language the chat was translated into at that time
		/// </summary>
		[SchemaProperty("TranslatedLang")]
		public Guid TranslatedLangId { get; set; }

		/// <inheritdoc cref="TranslatedLangId"/>
		[LookupProperty("TranslatedLang")]
		public virtual SysLanguage TranslatedLang { get; set; }

		[SchemaProperty("LastMessageDate")]
		public DateTime LastMessageDate { get; set; }

		/// <summary>
		/// External sender identifier (e.g. WebChat visitorId) used for anonymous chat matching
		/// </summary>
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("SenderIdentity")]
		public string SenderIdentity { get; set; }

		[SchemaProperty("ClosureReason")]
		public Guid ClosureReasonId { get; set; }

		[LookupProperty("ClosureReason")]
		public virtual ChatClosureReason ClosureReason { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of Activity by column OmniChatId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Activity">See more about the Activity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Activity.OmniChatId))]
		public virtual List<Activity> CollectionOfActivityByOmniChat { get; set; }

		/// <summary>
		/// Collection of ChatMessages by column OmniChatId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ChatMessages">See more about the ChatMessages model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ChatMessages.OmniChatId))]
		public virtual List<ChatMessages> CollectionOfChatMessagesByOmniChat { get; set; }

		/// <summary>
		/// Collection of OmniChat by column ParentId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmniChat">See more about the OmniChat model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmniChat.ParentId))]
		public virtual List<OmniChat> CollectionOfOmniChatByParent { get; set; }

		/// <summary>
		/// Collection of OmniChatFile by column OmniChatId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmniChatFile">See more about the OmniChatFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmniChatFile.OmniChatId))]
		public virtual List<OmniChatFile> CollectionOfOmniChatFileByOmniChat { get; set; }

		/// <summary>
		/// Collection of OmniChatInFolder by column OmniChatId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmniChatInFolder">See more about the OmniChatInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmniChatInFolder.OmniChatId))]
		public virtual List<OmniChatInFolder> CollectionOfOmniChatInFolderByOmniChat { get; set; }

		/// <summary>
		/// Collection of OmniChatInTag by column EntityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmniChatInTag">See more about the OmniChatInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmniChatInTag.EntityId))]
		public virtual List<OmniChatInTag> CollectionOfOmniChatInTagByEntity { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
