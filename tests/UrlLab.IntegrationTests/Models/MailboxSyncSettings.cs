#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("MailboxSyncSettings")]
	public class MailboxSyncSettings: BaseModel {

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
		[SchemaProperty("SysAdminUnit")]
		public Guid SysAdminUnitId { get; set; }

		[LookupProperty("SysAdminUnit")]
		public virtual SysAdminUnit SysAdminUnit { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("MailServer")]
		public Guid MailServerId { get; set; }

		[LookupProperty("MailServer")]
		public virtual MailServer MailServer { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("UserName")]
		public string UserName { get; set; }

		[SchemaProperty("UserPassword")]
		public String UserPassword { get; set; }

		[SchemaProperty("EnableMailSynhronization")]
		public bool EnableMailSynhronization { get; set; }

		[SchemaProperty("AutomaticallyAddNewEmails")]
		public bool AutomaticallyAddNewEmails { get; set; }

		[SchemaProperty("CyclicallyAddNewEmails")]
		public bool CyclicallyAddNewEmails { get; set; }

		[SchemaProperty("EmailsCyclicallyAddingInterval")]
		public int EmailsCyclicallyAddingInterval { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("IsCustomFlagsNotSuported")]
		public bool IsCustomFlagsNotSuported { get; set; }

		[SchemaProperty("LastSyncDate")]
		public DateTime LastSyncDate { get; set; }

		[SchemaProperty("IsShared")]
		public bool IsShared { get; set; }

		[SchemaProperty("SendEmailsViaThisAccount")]
		public bool SendEmailsViaThisAccount { get; set; }

		[SchemaProperty("IsDefault")]
		public bool IsDefault { get; set; }

		[SchemaProperty("LoadAllEmailsFromMailBox")]
		public bool LoadAllEmailsFromMailBox { get; set; }

		[SchemaProperty("LoadEmailsFromDate")]
		public DateTime LoadEmailsFromDate { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("MailboxName")]
		public string MailboxName { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("SenderEmailAddress")]
		public string SenderEmailAddress { get; set; }

		[SchemaProperty("MailSyncPeriod")]
		public Guid MailSyncPeriodId { get; set; }

		[LookupProperty("MailSyncPeriod")]
		public virtual MailSyncPeriod MailSyncPeriod { get; set; }

		[SchemaProperty("IsAnonymousAuthentication")]
		public bool IsAnonymousAuthentication { get; set; }

		[SchemaProperty("ExchangeAutoSynchronization")]
		public bool ExchangeAutoSynchronization { get; set; }

		[SchemaProperty("ExchangeSyncInterval")]
		public int ExchangeSyncInterval { get; set; }

		[SchemaProperty("ContactSyncInterval")]
		public int ContactSyncInterval { get; set; }

		[SchemaProperty("ExchangeAutoSyncActivity")]
		public bool ExchangeAutoSyncActivity { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("SenderDisplayValue")]
		public string SenderDisplayValue { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Signature")]
		public string Signature { get; set; }

		[SchemaProperty("UseSignature")]
		public bool UseSignature { get; set; }

		[SchemaProperty("ActualizeMessageRelations")]
		public bool ActualizeMessageRelations { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("LastError")]
		public string LastError { get; set; }

		[SchemaProperty("ErrorCode")]
		public Guid ErrorCodeId { get; set; }

		[LookupProperty("ErrorCode")]
		public virtual SyncErrorMessage ErrorCode { get; set; }

		[SchemaProperty("RetryCounter")]
		public int RetryCounter { get; set; }

		[SchemaProperty("OAuthTokenStorage")]
		public Guid OAuthTokenStorageId { get; set; }

		[LookupProperty("OAuthTokenStorage")]
		public virtual OAuthTokenStorage OAuthTokenStorage { get; set; }

		[SchemaProperty("SyncDateMinutesOffset")]
		public int SyncDateMinutesOffset { get; set; }

		[SchemaProperty("SendWebsocketNotifications")]
		public bool SendWebsocketNotifications { get; set; }

		[SchemaProperty("PersonalMetrics")]
		public bool PersonalMetrics { get; set; }

		[SchemaProperty("SynchronizationStopped")]
		public bool SynchronizationStopped { get; set; }

		[SchemaProperty("MarkEmailsAsSynchronized")]
		public bool MarkEmailsAsSynchronized { get; set; }

		[SchemaProperty("WarningCode")]
		public Guid WarningCodeId { get; set; }

		[LookupProperty("WarningCode")]
		public virtual SyncErrorMessage WarningCode { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of ActivitySyncSettings by column MailboxSyncSettingsId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivitySyncSettings">See more about the ActivitySyncSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivitySyncSettings.MailboxSyncSettingsId))]
		public virtual List<ActivitySyncSettings> CollectionOfActivitySyncSettingsByMailboxSyncSettings { get; set; }

		/// <summary>
		/// Collection of ContactSyncSettings by column MailboxSyncSettingsId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactSyncSettings">See more about the ContactSyncSettings model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactSyncSettings.MailboxSyncSettingsId))]
		public virtual List<ContactSyncSettings> CollectionOfContactSyncSettingsByMailboxSyncSettings { get; set; }

		/// <summary>
		/// Collection of EmailDefRights by column RecordId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailDefRights">See more about the EmailDefRights model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailDefRights.RecordId))]
		public virtual List<EmailDefRights> CollectionOfEmailDefRightsByRecord { get; set; }

		/// <summary>
		/// Collection of EmailMessageData by column MailboxSyncSettingsId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailMessageData">See more about the EmailMessageData model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailMessageData.MailboxSyncSettingsId))]
		public virtual List<EmailMessageData> CollectionOfEmailMessageDataByMailboxSyncSettings { get; set; }

		/// <summary>
		/// Collection of EmailSyncQueue by column MailboxId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailSyncQueue">See more about the EmailSyncQueue model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailSyncQueue.MailboxId))]
		public virtual List<EmailSyncQueue> CollectionOfEmailSyncQueueByMailbox { get; set; }

		/// <summary>
		/// Collection of MailboxContactFolder by column MailboxSyncSettingsId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MailboxContactFolder">See more about the MailboxContactFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MailboxContactFolder.MailboxSyncSettingsId))]
		public virtual List<MailboxContactFolder> CollectionOfMailboxContactFolderByMailboxSyncSettings { get; set; }

		/// <summary>
		/// Collection of MailboxFoldersCorrespondence by column MailboxId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MailboxFoldersCorrespondence">See more about the MailboxFoldersCorrespondence model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MailboxFoldersCorrespondence.MailboxId))]
		public virtual List<MailboxFoldersCorrespondence> CollectionOfMailboxFoldersCorrespondenceByMailbox { get; set; }

		/// <summary>
		/// Collection of MailboxSettingsFile by column MailboxSyncSettingsId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MailboxSettingsFile">See more about the MailboxSettingsFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MailboxSettingsFile.MailboxSyncSettingsId))]
		public virtual List<MailboxSettingsFile> CollectionOfMailboxSettingsFileByMailboxSyncSettings { get; set; }

		/// <summary>
		/// Collection of SocialAccount by column MailboxSyncSettingsId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialAccount">See more about the SocialAccount model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialAccount.MailboxSyncSettingsId))]
		public virtual List<SocialAccount> CollectionOfSocialAccountByMailboxSyncSettings { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
