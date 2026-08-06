#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("ActivityFolder")]
	public class ActivityFolder: BaseModel {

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
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Description")]
		public string Description { get; set; }

		[SchemaProperty("Parent")]
		public Guid ParentId { get; set; }

		[LookupProperty("Parent")]
		public virtual ActivityFolder Parent { get; set; }

		[SchemaProperty("FolderType")]
		public Guid FolderTypeId { get; set; }

		[LookupProperty("FolderType")]
		public virtual FolderType FolderType { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("FolderEmbeddedProcessId")]
		public Guid FolderEmbeddedProcessId { get; set; }

		[SchemaProperty("Synchronize")]
		public bool Synchronize { get; set; }

		[SchemaProperty("OptimizationType")]
		public int OptimizationType { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of ActivityFolder by column ParentId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityFolder">See more about the ActivityFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityFolder.ParentId))]
		public virtual List<ActivityFolder> CollectionOfActivityFolderByParent { get; set; }

		/// <summary>
		/// Collection of ActivityInFolder by column FolderId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityInFolder">See more about the ActivityInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityInFolder.FolderId))]
		public virtual List<ActivityInFolder> CollectionOfActivityInFolderByFolder { get; set; }

		/// <summary>
		/// Collection of EmailFolderColumnValuesSetting by column EmailFolderId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailFolderColumnValuesSetting">See more about the EmailFolderColumnValuesSetting model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailFolderColumnValuesSetting.EmailFolderId))]
		public virtual List<EmailFolderColumnValuesSetting> CollectionOfEmailFolderColumnValuesSettingByEmailFolder { get; set; }

		/// <summary>
		/// Collection of MailboxFoldersCorrespondence by column ActivityFolderId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MailboxFoldersCorrespondence">See more about the MailboxFoldersCorrespondence model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MailboxFoldersCorrespondence.ActivityFolderId))]
		public virtual List<MailboxFoldersCorrespondence> CollectionOfMailboxFoldersCorrespondenceByActivityFolder { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
