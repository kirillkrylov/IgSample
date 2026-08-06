#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	/// <summary>
	/// Captures all customer and internal phone interactions to provide a complete view of communication history, support service quality monitoring, and enable performance and engagement analysis across teams.
	/// </summary>
	[ExcludeFromCodeCoverage]
	[Schema("Call")]
	public class Call: BaseModel {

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

		/// <summary>
		/// Connects the call to its telephony source to verify call authenticity and origin.
		/// </summary>
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("IntegrationId")]
		public string IntegrationId { get; set; }

		/// <summary>
		/// Links related calls, such as transfers or escalations, to show the full customer conversation path.
		/// </summary>
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ParentCallId")]
		public string ParentCallId { get; set; }

		/// <summary>
		/// Represents the person or agent who initiated the call for engagement tracking.
		/// </summary>
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[Phone(ErrorMessage = "The {0} field is not a valid e-mail address.")]
		[SchemaProperty("CallerId")]
		public string CallerId { get; set; }

		/// <summary>
		/// Represents the person or customer who received the call for interaction analysis.
		/// </summary>
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[Phone(ErrorMessage = "The {0} field is not a valid e-mail address.")]
		[SchemaProperty("CalledId")]
		public string CalledId { get; set; }

		/// <summary>
		/// The subscriber extension, which transferred the call.
		/// </summary>
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("RedirectingId")]
		public string RedirectingId { get; set; }

		/// <summary>
		/// The subscriber extension at which the call was transferred.
		/// </summary>
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("RedirectionId")]
		public string RedirectionId { get; set; }

		/// <summary>
		/// Marks when the customer conversation began for scheduling and service metrics.
		/// </summary>
		[SchemaProperty("StartDate")]
		public DateTime StartDate { get; set; }

		/// <summary>
		/// Marks when the call ended to measure total interaction time.
		/// </summary>
		[SchemaProperty("EndDate")]
		public DateTime EndDate { get; set; }

		/// <summary>
		/// Reflects full call length in seconds to gauge responsiveness and customer engagement.
		/// </summary>
		[SchemaProperty("Duration")]
		public int Duration { get; set; }

		/// <summary>
		/// Shows how long the caller waited before speaking to an agent to assess service speed.
		/// </summary>
		[SchemaProperty("BeforeConnectionTime")]
		public int BeforeConnectionTime { get; set; }

		/// <summary>
		/// Captures active conversation time in seconds to measure customer engagement quality.
		/// </summary>
		[SchemaProperty("TalkTime")]
		public int TalkTime { get; set; }

		/// <summary>
		/// Tracks how long the customer was on hold to monitor experience and satisfaction.
		/// </summary>
		[SchemaProperty("HoldTime")]
		public int HoldTime { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		/// <summary>
		/// Specifies whether the call was inbound or outbound to analyze engagement patterns.
		/// </summary>
		[SchemaProperty("Direction")]
		public Guid DirectionId { get; set; }

		/// <inheritdoc cref="DirectionId"/>
		[LookupProperty("Direction")]
		public virtual CallDirection Direction { get; set; }

		/// <summary>
		/// Provides a brief title or summary describing the purpose or subject of the call.
		/// </summary>
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Caption")]
		public string Caption { get; set; }

		/// <summary>
		/// Connects the call to the customer contact to build a complete communication history.
		/// </summary>
		[SchemaProperty("Contact")]
		public Guid ContactId { get; set; }

		/// <inheritdoc cref="ContactId"/>
		[LookupProperty("Contact")]
		public virtual Contact Contact { get; set; }

		/// <summary>
		/// Associates the call with the customer’s organization (Account) for account-level insights.
		/// </summary>
		[SchemaProperty("Account")]
		public Guid AccountId { get; set; }

		/// <inheritdoc cref="AccountId"/>
		[LookupProperty("Account")]
		public virtual Account Account { get; set; }

		/// <summary>
		/// Summarizes the call outcome to evaluate success, resolution, or next steps. Usually it is filled in by the agent.
		/// </summary>
		[SchemaProperty("Result")]
		public Guid ResultId { get; set; }

		/// <inheritdoc cref="ResultId"/>
		[LookupProperty("Result")]
		public virtual ActivityResult Result { get; set; }

		/// <summary>
		/// Captures short notes or key highlights from the customer conversation.
		/// </summary>
		[SchemaProperty("Comment")]
		public string Comment { get; set; }

		/// <summary>
		/// Stores detailed observations or context from the call for deeper understanding. Usually it is filled in by the agent.
		/// </summary>
		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Notes")]
		public string Notes { get; set; }

		/// <summary>
		/// Links the call to a related customer activity to view the broader relationship context.
		/// </summary>
		[SchemaProperty("Activity")]
		public Guid ActivityId { get; set; }

		/// <inheritdoc cref="ActivityId"/>
		[LookupProperty("Activity")]
		public virtual Activity Activity { get; set; }

		/// <summary>
		/// Ensures consistent tracking of the same call across telephony systems for complete interaction history.
		/// </summary>
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("GloballyUniqueCallLinkageId")]
		public string GloballyUniqueCallLinkageId { get; set; }

		/// <summary>
		/// Deterministic string IntegrationId|CallerId|CalledId|yyyy-MM-dd, used by UpdateCall to deduplicate concurrent create requests. Sized 500 chars: holds realistic concatenations of the contributing telephony id columns. Pathological inputs at the 250-char source limit can truncate beyond 500.
		/// </summary>
		[SchemaProperty("CorrelationKey")]
		public string CorrelationKey { get; set; }

		[SchemaProperty("Version")]
		public int Version { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of CallEventInbox by column CallId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CallEventInbox">See more about the CallEventInbox model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CallEventInbox.CallId))]
		public virtual List<CallEventInbox> CollectionOfCallEventInboxByCall { get; set; }

		/// <summary>
		/// Collection of CallFile by column CallId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CallFile">See more about the CallFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CallFile.CallId))]
		public virtual List<CallFile> CollectionOfCallFileByCall { get; set; }

		/// <summary>
		/// Collection of CallInFolder by column CallId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CallInFolder">See more about the CallInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CallInFolder.CallId))]
		public virtual List<CallInFolder> CollectionOfCallInFolderByCall { get; set; }

		/// <summary>
		/// Collection of CallInTag by column EntityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CallInTag">See more about the CallInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CallInTag.EntityId))]
		public virtual List<CallInTag> CollectionOfCallInTagByEntity { get; set; }

		/// <summary>
		/// Collection of SysActiveCall by column CallId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysActiveCall">See more about the SysActiveCall model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysActiveCall.CallId))]
		public virtual List<SysActiveCall> CollectionOfSysActiveCallByCall { get; set; }

		/// <summary>
		/// Collection of SysActiveCall by column ParentCallId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysActiveCall">See more about the SysActiveCall model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysActiveCall.ParentCallId))]
		public virtual List<SysActiveCall> CollectionOfSysActiveCallByParentCall { get; set; }

		/// <summary>
		/// Collection of VwRecentCall by column CallId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwRecentCall">See more about the VwRecentCall model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwRecentCall.CallId))]
		public virtual List<VwRecentCall> CollectionOfVwRecentCallByCall { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
