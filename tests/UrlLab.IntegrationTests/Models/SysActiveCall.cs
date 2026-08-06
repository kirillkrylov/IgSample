#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysActiveCall")]
	public class SysActiveCall: BaseModel {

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

		[SchemaProperty("IntegrationId")]
		public string IntegrationId { get; set; }

		[SchemaProperty("Call")]
		public Guid CallId { get; set; }

		[LookupProperty("Call")]
		public virtual Call Call { get; set; }

		[SchemaProperty("ParentCall")]
		public Guid ParentCallId { get; set; }

		[LookupProperty("ParentCall")]
		public virtual Call ParentCall { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("CallerId")]
		public string CallerId { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("CalledId")]
		public string CalledId { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("RedirectingId")]
		public string RedirectingId { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("RedirectionId")]
		public string RedirectionId { get; set; }

		[SchemaProperty("StartDate")]
		public DateTime StartDate { get; set; }

		[SchemaProperty("EndDate")]
		public DateTime EndDate { get; set; }

		[SchemaProperty("CurrentHoldStartTime")]
		public DateTime CurrentHoldStartTime { get; set; }

		[SchemaProperty("CurrentTalkStartTime")]
		public DateTime CurrentTalkStartTime { get; set; }

		[SchemaProperty("ConnectionStartTime")]
		public DateTime ConnectionStartTime { get; set; }

		[SchemaProperty("Duration")]
		public int Duration { get; set; }

		[SchemaProperty("BeforeConnectionTime")]
		public int BeforeConnectionTime { get; set; }

		[SchemaProperty("TalkTime")]
		public int TalkTime { get; set; }

		[SchemaProperty("HoldTime")]
		public int HoldTime { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("State")]
		public string State { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("CallContext")]
		public string CallContext { get; set; }

		[SchemaProperty("CallContextType")]
		public string CallContextType { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("Direction")]
		public Guid DirectionId { get; set; }

		[LookupProperty("Direction")]
		public virtual CallDirection Direction { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
