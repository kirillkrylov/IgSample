#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	/// <summary>
	/// Manages the queue of incoming chats to distribute conversations among available agents and ensure timely customer responses.
	/// </summary>
	[ExcludeFromCodeCoverage]
	[Schema("ChatQueue")]
	public class ChatQueue: BaseModel {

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

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("OperatorRoutingRule")]
		public Guid OperatorRoutingRuleId { get; set; }

		[LookupProperty("OperatorRoutingRule")]
		public virtual OperatorRoutingRules OperatorRoutingRule { get; set; }

		[SchemaProperty("SimultaneousChats")]
		public int SimultaneousChats { get; set; }

		[SchemaProperty("ChatTimeout")]
		public int ChatTimeout { get; set; }

		[SchemaProperty("TimeToWaitInQueue")]
		public int TimeToWaitInQueue { get; set; }

		/// <summary>
		/// Maximum time allowed for the agent to reply to customer messages during an active chat before it becomes overdue
		/// </summary>
		[SchemaProperty("OngoingResponseTime")]
		public int OngoingResponseTime { get; set; }

		/// <summary>
		/// Maximum time allowed for the agent to send the first reply before the chat becomes overdue
		/// </summary>
		[SchemaProperty("FirstResponseTime")]
		public int FirstResponseTime { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of Channel by column ChatQueueId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Channel">See more about the Channel model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Channel.ChatQueueId))]
		public virtual List<Channel> CollectionOfChannelByChatQueue { get; set; }

		/// <summary>
		/// Collection of ChatQueueOperator by column ChatQueueId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ChatQueueOperator">See more about the ChatQueueOperator model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ChatQueueOperator.ChatQueueId))]
		public virtual List<ChatQueueOperator> CollectionOfChatQueueOperatorByChatQueue { get; set; }

		/// <summary>
		/// Collection of OmniChatAction by column ChatQueueId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmniChatAction">See more about the OmniChatAction model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmniChatAction.ChatQueueId))]
		public virtual List<OmniChatAction> CollectionOfOmniChatActionByChatQueue { get; set; }

		/// <summary>
		/// Collection of OmniChat by column QueueId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmniChat">See more about the OmniChat model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmniChat.QueueId))]
		public virtual List<OmniChat> CollectionOfOmniChatByQueue { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
