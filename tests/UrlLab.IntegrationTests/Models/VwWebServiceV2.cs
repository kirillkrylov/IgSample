#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("VwWebServiceV2")]
	public class VwWebServiceV2: BaseModel {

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

		[SchemaProperty("UId")]
		public Guid UId { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[SchemaProperty("Caption")]
		public string Caption { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ManagerName")]
		public string ManagerName { get; set; }

		[SchemaProperty("Parent")]
		public Guid ParentId { get; set; }

		[LookupProperty("Parent")]
		public virtual SysSchema Parent { get; set; }

		[SchemaProperty("ExtendParent")]
		public bool ExtendParent { get; set; }

		[SchemaProperty("IsChanged")]
		public bool IsChanged { get; set; }

		[SchemaProperty("IsLocked")]
		public bool IsLocked { get; set; }

		[SchemaProperty("MetaDataModifiedOn")]
		public DateTime MetaDataModifiedOn { get; set; }

		[SchemaProperty("SysPackage")]
		public Guid SysPackageId { get; set; }

		[LookupProperty("SysPackage")]
		public virtual SysPackage SysPackage { get; set; }

		[SchemaProperty("PackageUId")]
		public Guid PackageUId { get; set; }

		[SchemaProperty("SysWorkspace")]
		public Guid SysWorkspaceId { get; set; }

		[LookupProperty("SysWorkspace")]
		public virtual SysWorkspace SysWorkspace { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Description")]
		public string Description { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("NeedUpdateSourceCode")]
		public bool NeedUpdateSourceCode { get; set; }

		[SchemaProperty("NeedUpdateStructure")]
		public bool NeedUpdateStructure { get; set; }

		[SchemaProperty("NeedInstall")]
		public bool NeedInstall { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("TypeName")]
		public string TypeName { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of WebServiceV2File by column WebServiceV2Id
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebServiceV2File">See more about the WebServiceV2File model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebServiceV2File.WebServiceV2Id))]
		public virtual List<WebServiceV2File> CollectionOfWebServiceV2FileByWebServiceV2 { get; set; }

		/// <summary>
		/// Collection of WebServiceV2InFolder by column WebServiceV2Id
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebServiceV2InFolder">See more about the WebServiceV2InFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebServiceV2InFolder.WebServiceV2Id))]
		public virtual List<WebServiceV2InFolder> CollectionOfWebServiceV2InFolderByWebServiceV2 { get; set; }

		/// <summary>
		/// Collection of WebServiceV2InTag by column EntityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebServiceV2InTag">See more about the WebServiceV2InTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebServiceV2InTag.EntityId))]
		public virtual List<WebServiceV2InTag> CollectionOfWebServiceV2InTagByEntity { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
