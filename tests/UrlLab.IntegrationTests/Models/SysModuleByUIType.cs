#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	/// <summary>
	/// Section by UI type
	/// </summary>
	[ExcludeFromCodeCoverage]
	[Schema("SysModuleByUIType")]
	public class SysModuleByUIType: BaseModel {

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
		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Caption")]
		public string Caption { get; set; }

		[SchemaProperty("SysModuleEntity")]
		public Guid SysModuleEntityId { get; set; }

		[LookupProperty("SysModuleEntity")]
		public virtual SysModuleEntity SysModuleEntity { get; set; }

		[SchemaProperty("Image16")]
		public string Image16 { get; set; }

		[SchemaProperty("Image20")]
		public string Image20 { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("FolderMode")]
		public Guid FolderModeId { get; set; }

		[LookupProperty("FolderMode")]
		public virtual SysModuleFolderMode FolderMode { get; set; }

		[SchemaProperty("GlobalSearchAvailable")]
		public bool GlobalSearchAvailable { get; set; }

		[SchemaProperty("HasAnalytics")]
		public bool HasAnalytics { get; set; }

		[SchemaProperty("HasActions")]
		public bool HasActions { get; set; }

		[SchemaProperty("HasRecent")]
		public bool HasRecent { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Code")]
		public string Code { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("HelpContextId")]
		public string HelpContextId { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ModuleHeader")]
		public string ModuleHeader { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Attribute")]
		public string Attribute { get; set; }

		[SchemaProperty("SysPageSchemaUId")]
		public Guid SysPageSchemaUId { get; set; }

		[SchemaProperty("CardSchemaUId")]
		public Guid CardSchemaUId { get; set; }

		[SchemaProperty("SectionModuleSchemaUId")]
		public Guid SectionModuleSchemaUId { get; set; }

		[SchemaProperty("SectionSchemaUId")]
		public Guid SectionSchemaUId { get; set; }

		[SchemaProperty("CardModuleUId")]
		public Guid CardModuleUId { get; set; }

		[SchemaProperty("TypeColumnValue")]
		public Guid TypeColumnValue { get; set; }

		[SchemaProperty("Image32")]
		public string Image32Id { get; set; }

		[LookupProperty("Image32")]
		public virtual SysImage Image32 { get; set; }

		[SchemaProperty("Logo")]
		public string LogoId { get; set; }

		[LookupProperty("Logo")]
		public virtual SysImage Logo { get; set; }

		[SchemaProperty("SysModuleVisa")]
		public Guid SysModuleVisaId { get; set; }

		[LookupProperty("SysModuleVisa")]
		public virtual SysModuleVisa SysModuleVisa { get; set; }

		[SchemaProperty("IsSystem")]
		public bool IsSystem { get; set; }

		[SchemaProperty("Type")]
		public int Type { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Description")]
		public string Description { get; set; }

		/// <summary>
		/// Icon background
		/// </summary>
		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("IconBackground")]
		public string IconBackground { get; set; }

		/// <summary>
		/// UI type of section
		/// </summary>
		[SchemaProperty("SectionUIType")]
		public Guid SectionUITypeId { get; set; }

		/// <inheritdoc cref="SectionUITypeId"/>
		[LookupProperty("SectionUIType")]
		public virtual SectionUIType SectionUIType { get; set; }

		[SchemaProperty("MobileSectionSchemaUId")]
		public Guid MobileSectionSchemaUId { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
