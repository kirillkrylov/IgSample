#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	/// <summary>
	/// Captures each person involved in a meeting or scheduled activity, recording their role, invitation status, and response to support coordination, attendance tracking, and calendar synchronization.
	/// </summary>
	[ExcludeFromCodeCoverage]
	[Schema("ActivityParticipant")]
	public class ActivityParticipant: BaseModel {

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
		/// Links the participant to the related meeting or calendar event.
		/// </summary>
		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("Activity")]
		public Guid ActivityId { get; set; }

		/// <inheritdoc cref="ActivityId"/>
		[LookupProperty("Activity")]
		public virtual Activity Activity { get; set; }

		/// <summary>
		/// Specifies the contact invited or included in the meeting.
		/// </summary>
		[SchemaProperty("Participant")]
		public Guid ParticipantId { get; set; }

		/// <inheritdoc cref="ParticipantId"/>
		[LookupProperty("Participant")]
		public virtual Contact Participant { get; set; }

		/// <summary>
		/// Holds optional notes describing the participant’s role or contribution.
		/// </summary>
		[SchemaProperty("Description")]
		public string Description { get; set; }

		/// <summary>
		/// Defines the participant’s role in the meeting, such as organizer, required, or optional attendee.
		/// </summary>
		[SchemaProperty("Role")]
		public Guid RoleId { get; set; }

		/// <inheritdoc cref="RoleId"/>
		[LookupProperty("Role")]
		public virtual ActivityParticipantRole Role { get; set; }

		/// <summary>
		/// Indicates whether the participant has viewed or acknowledged the meeting invitation.
		/// </summary>
		[SchemaProperty("ReadMark")]
		public bool ReadMark { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		/// <summary>
		/// Shows whether an invitation was sent to this participant through a connected calendar.
		/// </summary>
		[SchemaProperty("InviteParticipant")]
		public bool InviteParticipant { get; set; }

		/// <summary>
		/// Captures the participant’s response to the invitation, such as accepted, declined, or tentative.
		/// </summary>
		[SchemaProperty("InviteResponse")]
		public Guid InviteResponseId { get; set; }

		/// <inheritdoc cref="InviteResponseId"/>
		[LookupProperty("InviteResponse")]
		public virtual ParticipantResponse InviteResponse { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
