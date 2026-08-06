#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("FolderTree")]
	public class FolderTree: BaseModel {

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
		public virtual FolderTree Parent { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("EntitySchemaName")]
		public string EntitySchemaName { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of FolderTree by column ParentId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FolderTree">See more about the FolderTree model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FolderTree.ParentId))]
		public virtual List<FolderTree> CollectionOfFolderTreeByParent { get; set; }

		/// <summary>
		/// Collection of FolderTreeFavorite by column FolderTreeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FolderTreeFavorite">See more about the FolderTreeFavorite model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FolderTreeFavorite.FolderTreeId))]
		public virtual List<FolderTreeFavorite> CollectionOfFolderTreeFavoriteByFolderTree { get; set; }

		/// <summary>
		/// Collection of SecFolderTreeFavorite by column FolderTreeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SecFolderTreeFavorite">See more about the SecFolderTreeFavorite model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SecFolderTreeFavorite.FolderTreeId))]
		public virtual List<SecFolderTreeFavorite> CollectionOfSecFolderTreeFavoriteByFolderTree { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
