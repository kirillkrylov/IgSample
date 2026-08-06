#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	/// <summary>
	/// Represents a scheduled or logged interaction (meeting, email, task, or call) to coordinate work, track communication timelines, and measure outcomes.
	/// </summary>
	[ExcludeFromCodeCoverage]
	[Schema("Activity")]
	public class Activity: BaseModel {

		#region Schema Columns

		/// <summary>
		/// Summarizes the activity’s subject to clarify purpose at a glance.
		/// </summary>
		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("Title")]
		public string Title { get; set; }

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
		/// Marks when the activity is planned to begin.
		/// </summary>
		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("StartDate")]
		public DateTime StartDate { get; set; }

		/// <summary>
		/// Indicates the planned end time or deadline.
		/// </summary>
		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("DueDate")]
		public DateTime DueDate { get; set; }

		/// <summary>
		/// Sets the activity’s urgency to guide scheduling.
		/// </summary>
		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("Priority")]
		public Guid PriorityId { get; set; }

		/// <inheritdoc cref="PriorityId"/>
		[LookupProperty("Priority")]
		public virtual ActivityPriority Priority { get; set; }

		/// <summary>
		/// Shows the originator or author of the activity content.
		/// </summary>
		[SchemaProperty("Author")]
		public Guid AuthorId { get; set; }

		/// <inheritdoc cref="AuthorId"/>
		[LookupProperty("Author")]
		public virtual Contact Author { get; set; }

		/// <summary>
		/// Controls whether the author receives a reminder.
		/// </summary>
		[SchemaProperty("RemindToAuthor")]
		public bool RemindToAuthor { get; set; }

		/// <summary>
		/// Specifies when to remind the author.
		/// </summary>
		[SchemaProperty("RemindToAuthorDate")]
		public DateTime RemindToAuthorDate { get; set; }

		/// <summary>
		/// Assigns the person responsible for the activity.
		/// </summary>
		[SchemaProperty("Owner")]
		public Guid OwnerId { get; set; }

		/// <inheritdoc cref="OwnerId"/>
		[LookupProperty("Owner")]
		public virtual Contact Owner { get; set; }

		/// <summary>
		/// Controls whether the owner receives a reminder.
		/// </summary>
		[SchemaProperty("RemindToOwner")]
		public bool RemindToOwner { get; set; }

		/// <summary>
		/// Specifies when to remind the owner.
		/// </summary>
		[SchemaProperty("RemindToOwnerDate")]
		public DateTime RemindToOwnerDate { get; set; }

		/// <summary>
		/// Defines the activity type, such as meeting, email, task, or call.
		/// </summary>
		[SchemaProperty("Type")]
		public Guid TypeId { get; set; }

		/// <inheritdoc cref="TypeId"/>
		[LookupProperty("Type")]
		public virtual ActivityType Type { get; set; }

		/// <summary>
		/// Groups the activity for reporting and planning.
		/// </summary>
		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("ActivityCategory")]
		public Guid ActivityCategoryId { get; set; }

		/// <inheritdoc cref="ActivityCategoryId"/>
		[LookupProperty("ActivityCategory")]
		public virtual ActivityCategory ActivityCategory { get; set; }

		/// <summary>
		/// Defines if the activity should be shown in the calendar.
		/// </summary>
		[SchemaProperty("ShowInScheduler")]
		public bool ShowInScheduler { get; set; }

		/// <summary>
		/// Shows the current state, such as planned, completed, or canceled.
		/// </summary>
		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("Status")]
		public Guid StatusId { get; set; }

		/// <inheritdoc cref="StatusId"/>
		[LookupProperty("Status")]
		public virtual ActivityStatus Status { get; set; }

		/// <summary>
		/// Captures the outcome to evaluate success and next steps.
		/// </summary>
		[SchemaProperty("Result")]
		public Guid ResultId { get; set; }

		/// <inheritdoc cref="ResultId"/>
		[LookupProperty("Result")]
		public virtual ActivityResult Result { get; set; }

		/// <summary>
		/// Provides additional outcome details for context.
		/// </summary>
		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("DetailedResult")]
		public string DetailedResult { get; set; }

		/// <summary>
		/// Specifies the time zone for correct scheduling.
		/// </summary>
		[SchemaProperty("TimeZone")]
		public Guid TimeZoneId { get; set; }

		/// <inheritdoc cref="TimeZoneId"/>
		[LookupProperty("TimeZone")]
		public virtual TimeZone TimeZone { get; set; }

		/// <summary>
		/// Links the activity to the related organization (Account)
		/// </summary>
		[SchemaProperty("Account")]
		public Guid AccountId { get; set; }

		/// <inheritdoc cref="AccountId"/>
		[LookupProperty("Account")]
		public virtual Account Account { get; set; }

		/// <summary>
		/// Links the activity to the related person (Contact)
		/// </summary>
		[SchemaProperty("Contact")]
		public Guid ContactId { get; set; }

		/// <inheritdoc cref="ContactId"/>
		[LookupProperty("Contact")]
		public virtual Contact Contact { get; set; }

		/// <summary>
		/// Shows who sent the email message.
		/// </summary>
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Sender")]
		public string Sender { get; set; }

		/// <summary>
		/// Lists primary recipients of the message.
		/// </summary>
		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Recepient")]
		public string Recepient { get; set; }

		/// <summary>
		/// Lists copied recipients for visibility.
		/// </summary>
		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("CopyRecepient")]
		public string CopyRecepient { get; set; }

		/// <summary>
		/// Lists hidden recipients for discreet sharing (email BCC)
		/// </summary>
		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("BlindCopyRecepient")]
		public string BlindCopyRecepient { get; set; }

		/// <summary>
		/// Contains the message content or meeting description.
		/// </summary>
		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Body")]
		public string Body { get; set; }

		/// <summary>
		/// Holds internal notes or description relevant to the activity.
		/// </summary>
		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Notes")]
		public string Notes { get; set; }

		/// <summary>
		/// Color of task
		/// </summary>
		[SchemaProperty("Color")]
		public string Color { get; set; }

		/// <summary>
		/// Records when the email message was sent.
		/// </summary>
		[SchemaProperty("SendDate")]
		public DateTime SendDate { get; set; }

		/// <summary>
		/// Indicates whether the email was sent successfully.
		/// </summary>
		[SchemaProperty("EmailSendStatus")]
		public Guid EmailSendStatusId { get; set; }

		/// <inheritdoc cref="EmailSendStatusId"/>
		[LookupProperty("EmailSendStatus")]
		public virtual EmailSendStatus EmailSendStatus { get; set; }

		/// <summary>
		/// Shows planned or actual length in minutes to guide time tracking.
		/// </summary>
		[SchemaProperty("DurationInMinutes")]
		public int DurationInMinutes { get; set; }

		/// <summary>
		/// Captures email send errors to support troubleshooting.
		/// </summary>
		[SchemaProperty("ErrorOnSend")]
		public string ErrorOnSend { get; set; }

		/// <summary>
		/// Provides a human-readable duration in minutes and hours for quick review.
		/// </summary>
		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("DurationInMnutesAndHours")]
		public string DurationInMnutesAndHours { get; set; }

		/// <summary>
		/// Limits which outcomes can be selected for this activity.
		/// </summary>
		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("AllowedResult")]
		public string AllowedResult { get; set; }

		[SchemaProperty("CreatedByInvCRM")]
		public bool CreatedByInvCRM { get; set; }

		/// <summary>
		/// Specifies the communication medium, such as email or message.
		/// </summary>
		[SchemaProperty("MessageType")]
		public Guid MessageTypeId { get; set; }

		/// <inheritdoc cref="MessageTypeId"/>
		[LookupProperty("MessageType")]
		public virtual EmailType MessageType { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("IsHtmlBody")]
		public bool IsHtmlBody { get; set; }

		/// <summary>
		/// Helps group related messages into a conversation.
		/// </summary>
		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("MailHash")]
		public string MailHash { get; set; }

		/// <summary>
		/// Links the activity to a workflow step for context.
		/// </summary>
		[SchemaProperty("ProcessElementId")]
		public Guid ProcessElementId { get; set; }

		/// <summary>
		/// Supports cross-system identification of the same activity.
		/// </summary>
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("GlobalActivityID")]
		public string GlobalActivityID { get; set; }

		/// <summary>
		/// Marks processed email messages.
		/// </summary>
		[SchemaProperty("IsNeedProcess")]
		public bool IsNeedProcess { get; set; }

		/// <summary>
		/// Associates the activity with a related business context.
		/// </summary>
		[SchemaProperty("ActivityConnection")]
		public Guid ActivityConnectionId { get; set; }

		/// <inheritdoc cref="ActivityConnectionId"/>
		[LookupProperty("ActivityConnection")]
		public virtual Activity ActivityConnection { get; set; }

		/// <summary>
		/// Identifies the meeting organizer.
		/// </summary>
		[SchemaProperty("Organizer")]
		public Guid OrganizerId { get; set; }

		/// <inheritdoc cref="OrganizerId"/>
		[LookupProperty("Organizer")]
		public virtual Contact Organizer { get; set; }

		[SchemaProperty("CallDirection")]
		public Guid CallDirectionId { get; set; }

		[LookupProperty("CallDirection")]
		public virtual CallDirection CallDirection { get; set; }

		/// <summary>
		/// Stores email message header details used for routing and traceability.
		/// </summary>
		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("HeaderProperties")]
		public string HeaderProperties { get; set; }

		/// <summary>
		/// Flags activities captured automatically from external sources.
		/// </summary>
		[SchemaProperty("IsAutoSubmitted")]
		public bool IsAutoSubmitted { get; set; }

		/// <summary>
		/// Links the sender to a known contact.
		/// </summary>
		[SchemaProperty("SenderContact")]
		public Guid SenderContactId { get; set; }

		/// <inheritdoc cref="SenderContactId"/>
		[LookupProperty("SenderContact")]
		public virtual Contact SenderContact { get; set; }

		/// <summary>
		/// Shows a short snippet of the message content.
		/// </summary>
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Preview")]
		public string Preview { get; set; }

		[SchemaProperty("OmniChat")]
		public Guid OmniChatId { get; set; }

		[LookupProperty("OmniChat")]
		public virtual OmniChat OmniChat { get; set; }

		[SchemaProperty("EnrchEmailData")]
		public Guid EnrchEmailDataId { get; set; }

		[LookupProperty("EnrchEmailData")]
		public virtual EnrchEmailData EnrchEmailData { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("EnrichStatus")]
		public string EnrichStatus { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("UserEmailAddress")]
		public string UserEmailAddress { get; set; }

		[SchemaProperty("Location")]
		public string Location { get; set; }

		/// <summary>
		/// Captures the role of the activity owner for routing.
		/// </summary>
		[SchemaProperty("OwnerRole")]
		public Guid OwnerRoleId { get; set; }

		/// <inheritdoc cref="OwnerRoleId"/>
		[LookupProperty("OwnerRole")]
		public virtual VwSysRole OwnerRole { get; set; }

		[SchemaProperty("RemoteCreatedOn")]
		public DateTime RemoteCreatedOn { get; set; }

		[SchemaProperty("MeetingPlatform")]
		public Guid MeetingPlatformId { get; set; }

		[LookupProperty("MeetingPlatform")]
		public virtual MeetingPlatform MeetingPlatform { get; set; }

		[SchemaProperty("MeetingTranscript")]
		public Guid MeetingTranscriptId { get; set; }

		[LookupProperty("MeetingTranscript")]
		public virtual MeetingTranscript MeetingTranscript { get; set; }

		/// <summary>
		/// Indicates that the reply was generated by AI.
		/// </summary>
		[SchemaProperty("IsAiGenerated")]
		public bool IsAiGenerated { get; set; }

		/// <summary>
		/// Indicates the email body is still the unmodified AI-generated text; cleared on the first body change.
		/// </summary>
		[SchemaProperty("IsAiGeneratedUnchanged")]
		public bool IsAiGeneratedUnchanged { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of Activity by column ActivityConnectionId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Activity">See more about the Activity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Activity.ActivityConnectionId))]
		public virtual List<Activity> CollectionOfActivityByActivityConnection { get; set; }

		/// <summary>
		/// Collection of ActivityCorrespondence by column ActivityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityCorrespondence">See more about the ActivityCorrespondence model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityCorrespondence.ActivityId))]
		public virtual List<ActivityCorrespondence> CollectionOfActivityCorrespondenceByActivity { get; set; }

		/// <summary>
		/// Collection of ActivityFile by column ActivityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityFile">See more about the ActivityFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityFile.ActivityId))]
		public virtual List<ActivityFile> CollectionOfActivityFileByActivity { get; set; }

		/// <summary>
		/// Collection of ActivityInFolder by column ActivityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityInFolder">See more about the ActivityInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityInFolder.ActivityId))]
		public virtual List<ActivityInFolder> CollectionOfActivityInFolderByActivity { get; set; }

		/// <summary>
		/// Collection of ActivityInTag by column EntityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityInTag">See more about the ActivityInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityInTag.EntityId))]
		public virtual List<ActivityInTag> CollectionOfActivityInTagByEntity { get; set; }

		/// <summary>
		/// Collection of ActivityParticipant by column ActivityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityParticipant">See more about the ActivityParticipant model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityParticipant.ActivityId))]
		public virtual List<ActivityParticipant> CollectionOfActivityParticipantByActivity { get; set; }

		/// <summary>
		/// Collection of Call by column ActivityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Call">See more about the Call model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Call.ActivityId))]
		public virtual List<Call> CollectionOfCallByActivity { get; set; }

		/// <summary>
		/// Collection of EmailMessageData by column ActivityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailMessageData">See more about the EmailMessageData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailMessageData.ActivityId))]
		public virtual List<EmailMessageData> CollectionOfEmailMessageDataByActivity { get; set; }

		/// <summary>
		/// Collection of EmailMetadata by column ActivityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailMetadata">See more about the EmailMetadata model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailMetadata.ActivityId))]
		public virtual List<EmailMetadata> CollectionOfEmailMetadataByActivity { get; set; }

		/// <summary>
		/// Collection of EmailRelation by column EmailId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailRelation">See more about the EmailRelation model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailRelation.EmailId))]
		public virtual List<EmailRelation> CollectionOfEmailRelationByEmail { get; set; }

		/// <summary>
		/// Collection of EmailTemplateActivity by column ActivityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailTemplateActivity">See more about the EmailTemplateActivity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailTemplateActivity.ActivityId))]
		public virtual List<EmailTemplateActivity> CollectionOfEmailTemplateActivityByActivity { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
