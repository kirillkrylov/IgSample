#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("Lookup")]
	public class Lookup: BaseModel {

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

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Description")]
		public string Description { get; set; }

		[SchemaProperty("SysEntitySchemaUId")]
		public Guid SysEntitySchemaUId { get; set; }

		[SchemaProperty("SysPageSchemaUId")]
		public Guid SysPageSchemaUId { get; set; }

		[SchemaProperty("SysLookup")]
		public Guid SysLookupId { get; set; }

		[LookupProperty("SysLookup")]
		public virtual SysLookup SysLookup { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of BaseEntityInTag by column EntityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseEntityInTag">See more about the BaseEntityInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseEntityInTag.EntityId))]
		public virtual List<BaseEntityInTag> CollectionOfBaseEntityInTagByEntity { get; set; }

		/// <summary>
		/// Collection of BaseEntityInTag by column TagId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseEntityInTag">See more about the BaseEntityInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseEntityInTag.TagId))]
		public virtual List<BaseEntityInTag> CollectionOfBaseEntityInTagByTag { get; set; }

		/// <summary>
		/// Collection of LookupInFolder by column LookupId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LookupInFolder">See more about the LookupInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LookupInFolder.LookupId))]
		public virtual List<LookupInFolder> CollectionOfLookupInFolderByLookup { get; set; }

		/// <summary>
		/// Collection of LookupInTag by column EntityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LookupInTag">See more about the LookupInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LookupInTag.EntityId))]
		public virtual List<LookupInTag> CollectionOfLookupInTagByEntity { get; set; }

		/// <summary>
		/// Collection of StageLogBase by column RootEntityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.StageLogBase">See more about the StageLogBase model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.StageLogBase.RootEntityId))]
		public virtual List<StageLogBase> CollectionOfStageLogBaseByRootEntity { get; set; }

		/// <summary>
		/// Collection of StageLogBase by column StageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.StageLogBase">See more about the StageLogBase model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.StageLogBase.StageId))]
		public virtual List<StageLogBase> CollectionOfStageLogBaseByStage { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
