#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysLookup")]
	public class SysLookup: BaseModel {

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

		[SchemaProperty("SysFolder")]
		public Guid SysFolderId { get; set; }

		[LookupProperty("SysFolder")]
		public virtual SysLookupFolder SysFolder { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		/// <summary>
		/// Important system lookup used in business processes. Changes are prohibited.
		/// </summary>
		[SchemaProperty("IsSystem")]
		public bool IsSystem { get; set; }

		/// <summary>
		/// Simple lookup with small number of records. Cached.
		/// </summary>
		[SchemaProperty("IsSimple")]
		public bool IsSimple { get; set; }

		[SchemaProperty("SysEditPageSchemaUId")]
		public Guid SysEditPageSchemaUId { get; set; }

		[SchemaProperty("SysGridPageSchemaUId")]
		public Guid SysGridPageSchemaUId { get; set; }

		[SchemaProperty("SysEntitySchemaUId")]
		public Guid SysEntitySchemaUId { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of ContentBuilderCustomerFont by column SysLookupId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContentBuilderCustomerFont">See more about the ContentBuilderCustomerFont model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContentBuilderCustomerFont.SysLookupId))]
		public virtual List<ContentBuilderCustomerFont> CollectionOfContentBuilderCustomerFontBySysLookup { get; set; }

		/// <summary>
		/// Collection of ContentBuilderFontSet by column SysLookupId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContentBuilderFontSet">See more about the ContentBuilderFontSet model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContentBuilderFontSet.SysLookupId))]
		public virtual List<ContentBuilderFontSet> CollectionOfContentBuilderFontSetBySysLookup { get; set; }

		/// <summary>
		/// Collection of DeduplicateOperation by column SysLookupId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DeduplicateOperation">See more about the DeduplicateOperation model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DeduplicateOperation.SysLookupId))]
		public virtual List<DeduplicateOperation> CollectionOfDeduplicateOperationBySysLookup { get; set; }

		/// <summary>
		/// Collection of FileSecurityExcludedUri by column SysLookupId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FileSecurityExcludedUri">See more about the FileSecurityExcludedUri model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FileSecurityExcludedUri.SysLookupId))]
		public virtual List<FileSecurityExcludedUri> CollectionOfFileSecurityExcludedUriBySysLookup { get; set; }

		/// <summary>
		/// Collection of FileSecurityMode by column SysLookupId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FileSecurityMode">See more about the FileSecurityMode model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FileSecurityMode.SysLookupId))]
		public virtual List<FileSecurityMode> CollectionOfFileSecurityModeBySysLookup { get; set; }

		/// <summary>
		/// Collection of Lookup by column SysLookupId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Lookup">See more about the Lookup model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Lookup.SysLookupId))]
		public virtual List<Lookup> CollectionOfLookupBySysLookup { get; set; }

		/// <summary>
		/// Collection of RuleRelationSections by column SysLookupId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.RuleRelationSections">See more about the RuleRelationSections model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.RuleRelationSections.SysLookupId))]
		public virtual List<RuleRelationSections> CollectionOfRuleRelationSectionsBySysLookup { get; set; }

		/// <summary>
		/// Collection of SysLookupColumn by column SysLookupId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysLookupColumn">See more about the SysLookupColumn model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysLookupColumn.SysLookupId))]
		public virtual List<SysLookupColumn> CollectionOfSysLookupColumnBySysLookup { get; set; }

		/// <summary>
		/// Collection of SysLookupSearchColumn by column SysLookupId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysLookupSearchColumn">See more about the SysLookupSearchColumn model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysLookupSearchColumn.SysLookupId))]
		public virtual List<SysLookupSearchColumn> CollectionOfSysLookupSearchColumnBySysLookup { get; set; }

		/// <summary>
		/// Collection of VwSysLookupInFolder by column VwSysLookupId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysLookupInFolder">See more about the VwSysLookupInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysLookupInFolder.VwSysLookupId))]
		public virtual List<VwSysLookupInFolder> CollectionOfVwSysLookupInFolderByVwSysLookup { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
