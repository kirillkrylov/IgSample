#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	/// <summary>
	/// Lists unique customer identifiers from chat channels to link incoming messages with the correct contact and maintain a unified communication history.
	/// </summary>
	[ExcludeFromCodeCoverage]
	[Schema("ContactIdentity")]
	public class ContactIdentity: BaseModel {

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

		[SchemaProperty("Contact")]
		public Guid ContactId { get; set; }

		[LookupProperty("Contact")]
		public virtual Contact Contact { get; set; }

		[SchemaProperty("Channel")]
		public Guid ChannelId { get; set; }

		[LookupProperty("Channel")]
		public virtual Channel Channel { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ChannelIdentity")]
		public string ChannelIdentity { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("AlternateChannelIdentity")]
		public string AlternateChannelIdentity { get; set; }

		/// <summary>
		/// Determines is user in guest mode
		/// </summary>
		[SchemaProperty("IsGuestUser")]
		public bool IsGuestUser { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
