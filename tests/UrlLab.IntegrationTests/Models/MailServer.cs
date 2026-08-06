#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("MailServer")]
	public class MailServer: BaseModel {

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

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[SchemaProperty("Address")]
		public string Address { get; set; }

		[SchemaProperty("Port")]
		public int Port { get; set; }

		[SchemaProperty("UseSSL")]
		public bool UseSSL { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("EmailProtocol")]
		public Guid EmailProtocolId { get; set; }

		[LookupProperty("EmailProtocol")]
		public virtual EmailProtocol EmailProtocol { get; set; }

		[SchemaProperty("AllowEmailDownloading")]
		public bool AllowEmailDownloading { get; set; }

		[SchemaProperty("AllowEmailSending")]
		public bool AllowEmailSending { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("SMTPServerAddress")]
		public string SMTPServerAddress { get; set; }

		[SchemaProperty("SMTPPort")]
		public int SMTPPort { get; set; }

		[SchemaProperty("SMTPServerTimeout")]
		public int SMTPServerTimeout { get; set; }

		[SchemaProperty("UseSSLforSending")]
		public bool UseSSLforSending { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ExchangeEmailAddress")]
		public string ExchangeEmailAddress { get; set; }

		[SchemaProperty("IsExchengeAutodiscover")]
		public bool IsExchengeAutodiscover { get; set; }

		[SchemaProperty("IsStartTls")]
		public bool IsStartTls { get; set; }

		[SchemaProperty("Type")]
		public Guid TypeId { get; set; }

		[LookupProperty("Type")]
		public virtual MailServerType Type { get; set; }

		[SchemaProperty("UseLogin")]
		public bool UseLogin { get; set; }

		[SchemaProperty("Logo")]
		public string LogoId { get; set; }

		[LookupProperty("Logo")]
		public virtual SysImage Logo { get; set; }

		[SchemaProperty("UseUserNameAsLogin")]
		public bool UseUserNameAsLogin { get; set; }

		[SchemaProperty("UseEmailAddressAsLogin")]
		public bool UseEmailAddressAsLogin { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Strategy")]
		public string Strategy { get; set; }

		[SchemaProperty("OAuthApplication")]
		public Guid OAuthApplicationId { get; set; }

		[LookupProperty("OAuthApplication")]
		public virtual OAuthApplications OAuthApplication { get; set; }

		[SchemaProperty("SubscriptionTtl")]
		public int SubscriptionTtl { get; set; }

		[SchemaProperty("SmtpSecureOption")]
		public Guid SmtpSecureOptionId { get; set; }

		[LookupProperty("SmtpSecureOption")]
		public virtual MailSecureOption SmtpSecureOption { get; set; }

		[SchemaProperty("ImapSecureOption")]
		public Guid ImapSecureOptionId { get; set; }

		[LookupProperty("ImapSecureOption")]
		public virtual MailSecureOption ImapSecureOption { get; set; }

		[SchemaProperty("IsLimitMode")]
		public bool IsLimitMode { get; set; }

		[SchemaProperty("ServiceAccountPassword")]
		public String ServiceAccountPassword { get; set; }

		[SchemaProperty("ServiceAccountLogin")]
		public string ServiceAccountLogin { get; set; }

		[SchemaProperty("UseImpersonation")]
		public bool UseImpersonation { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of MailboxSyncSettings by column MailServerId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MailboxSyncSettings">See more about the MailboxSyncSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MailboxSyncSettings.MailServerId))]
		public virtual List<MailboxSyncSettings> CollectionOfMailboxSyncSettingsByMailServer { get; set; }

		/// <summary>
		/// Collection of MailServerDomain by column MailServerId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MailServerDomain">See more about the MailServerDomain model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MailServerDomain.MailServerId))]
		public virtual List<MailServerDomain> CollectionOfMailServerDomainByMailServer { get; set; }

		/// <summary>
		/// Collection of SocialAccount by column MailServerId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialAccount">See more about the SocialAccount model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialAccount.MailServerId))]
		public virtual List<SocialAccount> CollectionOfSocialAccountByMailServer { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
