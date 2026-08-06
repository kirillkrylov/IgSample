#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("VwSectionDesignerModuleInfo")]
	public class VwSectionDesignerModuleInfo: BaseModel {

		#region Schema Columns

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Code")]
		public string Code { get; set; }

		[SchemaProperty("WorkspaceId")]
		public Guid WorkspaceId { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("WorkspaceName")]
		public string WorkspaceName { get; set; }

		[SchemaProperty("EntityId")]
		public Guid EntityId { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("EntityName")]
		public string EntityName { get; set; }

		[SchemaProperty("SectionSchemaId")]
		public Guid SectionSchemaId { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("SectionSchemaName")]
		public string SectionSchemaName { get; set; }

		[SchemaProperty("EntityFolderId")]
		public Guid EntityFolderId { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("EntityFolderName")]
		public string EntityFolderName { get; set; }

		[SchemaProperty("EntityInFolderId")]
		public Guid EntityInFolderId { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("EntityInFolderName")]
		public string EntityInFolderName { get; set; }

		[SchemaProperty("TypeColumnId")]
		public Guid TypeColumnId { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Caption")]
		public string Caption { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Header")]
		public string Header { get; set; }

		[SchemaProperty("SysModuleEntityId")]
		public Guid SysModuleEntityId { get; set; }

		[SchemaProperty("SysModuleCaptionLczId")]
		public Guid SysModuleCaptionLczId { get; set; }

		[SchemaProperty("SysModuleHeaderLczId")]
		public Guid SysModuleHeaderLczId { get; set; }

		[SchemaProperty("CultureId")]
		public Guid CultureId { get; set; }

		[SchemaProperty("Image32Id")]
		public Guid Image32Id { get; set; }

		[SchemaProperty("SectionDetailId")]
		public Guid SectionDetailId { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("SectionDetailName")]
		public string SectionDetailName { get; set; }

		[SchemaProperty("LogoId")]
		public Guid LogoId { get; set; }

		[SchemaProperty("EntityTagId")]
		public Guid EntityTagId { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("EntityTagName")]
		public string EntityTagName { get; set; }

		[SchemaProperty("EntityInTagId")]
		public Guid EntityInTagId { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("EntityInTagName")]
		public string EntityInTagName { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("CaptionOld")]
		public string CaptionOld { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("HeaderOld")]
		public string HeaderOld { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("DefaultCaption")]
		public string DefaultCaption { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("DefaultHeader")]
		public string DefaultHeader { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
