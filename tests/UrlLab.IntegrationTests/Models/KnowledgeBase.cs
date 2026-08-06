#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("KnowledgeBase")]
	public class KnowledgeBase: BaseModel {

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

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Notes")]
		public string Notes { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Code")]
		public string Code { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Keywords")]
		public string Keywords { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("Type")]
		public Guid TypeId { get; set; }

		[LookupProperty("Type")]
		public virtual KnowledgeBaseType Type { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("ViewsCount")]
		public int ViewsCount { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("NotHtmlNote")]
		public string NotHtmlNote { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of Comment by column KnowledgeBaseId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Comment">See more about the Comment model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Comment.KnowledgeBaseId))]
		public virtual List<Comment> CollectionOfCommentByKnowledgeBase { get; set; }

		/// <summary>
		/// Collection of Favorites by column KnowledgeBaseId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Favorites">See more about the Favorites model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Favorites.KnowledgeBaseId))]
		public virtual List<Favorites> CollectionOfFavoritesByKnowledgeBase { get; set; }

		/// <summary>
		/// Collection of KnowledgeBaseFile by column KnowledgeBaseId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnowledgeBaseFile">See more about the KnowledgeBaseFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnowledgeBaseFile.KnowledgeBaseId))]
		public virtual List<KnowledgeBaseFile> CollectionOfKnowledgeBaseFileByKnowledgeBase { get; set; }

		/// <summary>
		/// Collection of KnowledgeBaseInFolder by column KnowledgeBaseId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnowledgeBaseInFolder">See more about the KnowledgeBaseInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnowledgeBaseInFolder.KnowledgeBaseId))]
		public virtual List<KnowledgeBaseInFolder> CollectionOfKnowledgeBaseInFolderByKnowledgeBase { get; set; }

		/// <summary>
		/// Collection of KnowledgeBaseInTagV2 by column EntityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnowledgeBaseInTagV2">See more about the KnowledgeBaseInTagV2 model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnowledgeBaseInTagV2.EntityId))]
		public virtual List<KnowledgeBaseInTagV2> CollectionOfKnowledgeBaseInTagV2ByEntity { get; set; }

		/// <summary>
		/// Collection of KnowledgeBaseTagDecoupling by column KnowledgeBaseId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnowledgeBaseTagDecoupling">See more about the KnowledgeBaseTagDecoupling model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnowledgeBaseTagDecoupling.KnowledgeBaseId))]
		public virtual List<KnowledgeBaseTagDecoupling> CollectionOfKnowledgeBaseTagDecouplingByKnowledgeBase { get; set; }

		/// <summary>
		/// Collection of Like by column KnowledgeBaseId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Like">See more about the Like model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Like.KnowledgeBaseId))]
		public virtual List<Like> CollectionOfLikeByKnowledgeBase { get; set; }

		/// <summary>
		/// Collection of Playbook by column KnowledgeBaseId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Playbook">See more about the Playbook model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Playbook.KnowledgeBaseId))]
		public virtual List<Playbook> CollectionOfPlaybookByKnowledgeBase { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
