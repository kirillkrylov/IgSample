#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SocialAccount")]
	public class SocialAccount: BaseModel {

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

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Notes")]
		public string Notes { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Login")]
		public string Login { get; set; }

		[SchemaProperty("Public")]
		public bool Public { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("AccessToken")]
		public string AccessToken { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("AccessSecretToken")]
		public string AccessSecretToken { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ConsumerKey")]
		public string ConsumerKey { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("Type")]
		public Guid TypeId { get; set; }

		[LookupProperty("Type")]
		public virtual CommunicationType Type { get; set; }

		[SchemaProperty("User")]
		public Guid UserId { get; set; }

		[LookupProperty("User")]
		public virtual SysAdminUnit User { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("SocialId")]
		public string SocialId { get; set; }

		[SchemaProperty("IsExpired")]
		public bool IsExpired { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("MailServer")]
		public Guid MailServerId { get; set; }

		[LookupProperty("MailServer")]
		public virtual MailServer MailServer { get; set; }

		[SchemaProperty("Enable")]
		public bool Enable { get; set; }

		[SchemaProperty("MailboxSyncSettings")]
		public Guid MailboxSyncSettingsId { get; set; }

		[LookupProperty("MailboxSyncSettings")]
		public virtual MailboxSyncSettings MailboxSyncSettings { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of ActivityCorrespondence by column SourceAccountId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityCorrespondence">See more about the ActivityCorrespondence model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityCorrespondence.SourceAccountId))]
		public virtual List<ActivityCorrespondence> CollectionOfActivityCorrespondenceBySourceAccount { get; set; }

		/// <summary>
		/// Collection of Contact by column FacebookAFDAId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Contact">See more about the Contact model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Contact.FacebookAFDAId))]
		public virtual List<Contact> CollectionOfContactByFacebookAFDA { get; set; }

		/// <summary>
		/// Collection of Contact by column LinkedInAFDAId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Contact">See more about the Contact model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Contact.LinkedInAFDAId))]
		public virtual List<Contact> CollectionOfContactByLinkedInAFDA { get; set; }

		/// <summary>
		/// Collection of Contact by column TwitterAFDAId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Contact">See more about the Contact model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Contact.TwitterAFDAId))]
		public virtual List<Contact> CollectionOfContactByTwitterAFDA { get; set; }

		/// <summary>
		/// Collection of ContactCorrespondence by column SourceAccountId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactCorrespondence">See more about the ContactCorrespondence model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactCorrespondence.SourceAccountId))]
		public virtual List<ContactCorrespondence> CollectionOfContactCorrespondenceBySourceAccount { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
