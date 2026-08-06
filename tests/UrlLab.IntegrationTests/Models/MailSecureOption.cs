#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("MailSecureOption")]
	public class MailSecureOption: BaseModel {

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

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of MailServer by column ImapSecureOptionId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MailServer">See more about the MailServer model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MailServer.ImapSecureOptionId))]
		public virtual List<MailServer> CollectionOfMailServerByImapSecureOption { get; set; }

		/// <summary>
		/// Collection of MailServer by column SmtpSecureOptionId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MailServer">See more about the MailServer model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MailServer.SmtpSecureOptionId))]
		public virtual List<MailServer> CollectionOfMailServerBySmtpSecureOption { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
