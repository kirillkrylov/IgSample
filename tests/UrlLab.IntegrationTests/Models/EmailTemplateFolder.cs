#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("EmailTemplateFolder")]
	public class EmailTemplateFolder: BaseModel {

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
		public virtual EmailTemplateFolder Parent { get; set; }

		[SchemaProperty("FolderType")]
		public Guid FolderTypeId { get; set; }

		[LookupProperty("FolderType")]
		public virtual FolderType FolderType { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("OptimizationType")]
		public int OptimizationType { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of EmailTemplateFolder by column ParentId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailTemplateFolder">See more about the EmailTemplateFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailTemplateFolder.ParentId))]
		public virtual List<EmailTemplateFolder> CollectionOfEmailTemplateFolderByParent { get; set; }

		/// <summary>
		/// Collection of EmailTemplateInFolder by column FolderId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailTemplateInFolder">See more about the EmailTemplateInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailTemplateInFolder.FolderId))]
		public virtual List<EmailTemplateInFolder> CollectionOfEmailTemplateInFolderByFolder { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
