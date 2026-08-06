#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("ContactSyncSettings")]
	public class ContactSyncSettings: BaseModel {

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

		[SchemaProperty("ImportContacts")]
		public bool ImportContacts { get; set; }

		[SchemaProperty("ImportContactsAll")]
		public bool ImportContactsAll { get; set; }

		[SchemaProperty("ImportContactsFromFolders")]
		public bool ImportContactsFromFolders { get; set; }

		[SchemaProperty("ImportContactsFromCategories")]
		public bool ImportContactsFromCategories { get; set; }

		[SchemaProperty("LinkContactToAccount")]
		public Guid LinkContactToAccountId { get; set; }

		[LookupProperty("LinkContactToAccount")]
		public virtual LinkContactToAccount LinkContactToAccount { get; set; }

		[SchemaProperty("ExportContactsAll")]
		public bool ExportContactsAll { get; set; }

		[SchemaProperty("ExportContactsSelected")]
		public bool ExportContactsSelected { get; set; }

		[SchemaProperty("ExportContactsEmployers")]
		public bool ExportContactsEmployers { get; set; }

		[SchemaProperty("ExportContactsCustomers")]
		public bool ExportContactsCustomers { get; set; }

		[SchemaProperty("ExportContactsOwner")]
		public bool ExportContactsOwner { get; set; }

		[SchemaProperty("ExportContactsFromGroups")]
		public bool ExportContactsFromGroups { get; set; }

		[SchemaProperty("MailboxSyncSettings")]
		public Guid MailboxSyncSettingsId { get; set; }

		[LookupProperty("MailboxSyncSettings")]
		public virtual MailboxSyncSettings MailboxSyncSettings { get; set; }

		[SchemaProperty("LastSyncDate")]
		public DateTime LastSyncDate { get; set; }

		[SchemaProperty("LoadContactsFromDate")]
		public DateTime LoadContactsFromDate { get; set; }

		[SchemaProperty("ExportContacts")]
		public bool ExportContacts { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ImportContactsFolders")]
		public string ImportContactsFolders { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ImportContactsCategories")]
		public string ImportContactsCategories { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ExportContactsGroups")]
		public string ExportContactsGroups { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
