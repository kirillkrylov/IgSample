#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("FolderType")]
	public class FolderType: BaseModel {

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

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Code")]
		public string Code { get; set; }

		[SchemaProperty("Order")]
		public int Order { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("Image")]
		public string ImageId { get; set; }

		[LookupProperty("Image")]
		public virtual SysImage Image { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of AccountFolder by column FolderTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountFolder">See more about the AccountFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountFolder.FolderTypeId))]
		public virtual List<AccountFolder> CollectionOfAccountFolderByFolderType { get; set; }

		/// <summary>
		/// Collection of ActivityFolder by column FolderTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityFolder">See more about the ActivityFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityFolder.FolderTypeId))]
		public virtual List<ActivityFolder> CollectionOfActivityFolderByFolderType { get; set; }

		/// <summary>
		/// Collection of BaseFolder by column FolderTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseFolder">See more about the BaseFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseFolder.FolderTypeId))]
		public virtual List<BaseFolder> CollectionOfBaseFolderByFolderType { get; set; }

		/// <summary>
		/// Collection of CallFolder by column FolderTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CallFolder">See more about the CallFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CallFolder.FolderTypeId))]
		public virtual List<CallFolder> CollectionOfCallFolderByFolderType { get; set; }

		/// <summary>
		/// Collection of ContactFolder by column FolderTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactFolder">See more about the ContactFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactFolder.FolderTypeId))]
		public virtual List<ContactFolder> CollectionOfContactFolderByFolderType { get; set; }

		/// <summary>
		/// Collection of DuplicatesRuleFolder by column FolderTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DuplicatesRuleFolder">See more about the DuplicatesRuleFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DuplicatesRuleFolder.FolderTypeId))]
		public virtual List<DuplicatesRuleFolder> CollectionOfDuplicatesRuleFolderByFolderType { get; set; }

		/// <summary>
		/// Collection of EmailTemplateFolder by column FolderTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailTemplateFolder">See more about the EmailTemplateFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailTemplateFolder.FolderTypeId))]
		public virtual List<EmailTemplateFolder> CollectionOfEmailTemplateFolderByFolderType { get; set; }

		/// <summary>
		/// Collection of EmployeeFolder by column FolderTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmployeeFolder">See more about the EmployeeFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmployeeFolder.FolderTypeId))]
		public virtual List<EmployeeFolder> CollectionOfEmployeeFolderByFolderType { get; set; }

		/// <summary>
		/// Collection of ExternalAccessFolder by column FolderTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ExternalAccessFolder">See more about the ExternalAccessFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ExternalAccessFolder.FolderTypeId))]
		public virtual List<ExternalAccessFolder> CollectionOfExternalAccessFolderByFolderType { get; set; }

		/// <summary>
		/// Collection of FileFolder by column FolderTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FileFolder">See more about the FileFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FileFolder.FolderTypeId))]
		public virtual List<FileFolder> CollectionOfFileFolderByFolderType { get; set; }

		/// <summary>
		/// Collection of GeneratedWebFormFolder by column FolderTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.GeneratedWebFormFolder">See more about the GeneratedWebFormFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.GeneratedWebFormFolder.FolderTypeId))]
		public virtual List<GeneratedWebFormFolder> CollectionOfGeneratedWebFormFolderByFolderType { get; set; }

		/// <summary>
		/// Collection of KnowledgeBaseFolder by column FolderTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnowledgeBaseFolder">See more about the KnowledgeBaseFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnowledgeBaseFolder.FolderTypeId))]
		public virtual List<KnowledgeBaseFolder> CollectionOfKnowledgeBaseFolderByFolderType { get; set; }

		/// <summary>
		/// Collection of LookupFolder by column FolderTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LookupFolder">See more about the LookupFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LookupFolder.FolderTypeId))]
		public virtual List<LookupFolder> CollectionOfLookupFolderByFolderType { get; set; }

		/// <summary>
		/// Collection of MLModelFolder by column FolderTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLModelFolder">See more about the MLModelFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLModelFolder.FolderTypeId))]
		public virtual List<MLModelFolder> CollectionOfMLModelFolderByFolderType { get; set; }

		/// <summary>
		/// Collection of OAuth20AppFolder by column FolderTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuth20AppFolder">See more about the OAuth20AppFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuth20AppFolder.FolderTypeId))]
		public virtual List<OAuth20AppFolder> CollectionOfOAuth20AppFolderByFolderType { get; set; }

		/// <summary>
		/// Collection of OmniChatFolder by column FolderTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmniChatFolder">See more about the OmniChatFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmniChatFolder.FolderTypeId))]
		public virtual List<OmniChatFolder> CollectionOfOmniChatFolderByFolderType { get; set; }

		/// <summary>
		/// Collection of ProductFolder by column FolderTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ProductFolder">See more about the ProductFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ProductFolder.FolderTypeId))]
		public virtual List<ProductFolder> CollectionOfProductFolderByFolderType { get; set; }

		/// <summary>
		/// Collection of ReportFolder by column FolderTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ReportFolder">See more about the ReportFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ReportFolder.FolderTypeId))]
		public virtual List<ReportFolder> CollectionOfReportFolderByFolderType { get; set; }

		/// <summary>
		/// Collection of SocialChannelFolder by column FolderTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialChannelFolder">See more about the SocialChannelFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialChannelFolder.FolderTypeId))]
		public virtual List<SocialChannelFolder> CollectionOfSocialChannelFolderByFolderType { get; set; }

		/// <summary>
		/// Collection of SysAdminOperationFolder by column FolderTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminOperationFolder">See more about the SysAdminOperationFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminOperationFolder.FolderTypeId))]
		public virtual List<SysAdminOperationFolder> CollectionOfSysAdminOperationFolderByFolderType { get; set; }

		/// <summary>
		/// Collection of SysAdminUnitFolder by column FolderTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminUnitFolder">See more about the SysAdminUnitFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminUnitFolder.FolderTypeId))]
		public virtual List<SysAdminUnitFolder> CollectionOfSysAdminUnitFolderByFolderType { get; set; }

		/// <summary>
		/// Collection of SysLookupFolder by column FolderTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysLookupFolder">See more about the SysLookupFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysLookupFolder.FolderTypeId))]
		public virtual List<SysLookupFolder> CollectionOfSysLookupFolderByFolderType { get; set; }

		/// <summary>
		/// Collection of SysProcessLogFolder by column FolderTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessLogFolder">See more about the SysProcessLogFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessLogFolder.FolderTypeId))]
		public virtual List<SysProcessLogFolder> CollectionOfSysProcessLogFolderByFolderType { get; set; }

		/// <summary>
		/// Collection of SysProcessUserTaskFolder by column FolderTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessUserTaskFolder">See more about the SysProcessUserTaskFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessUserTaskFolder.FolderTypeId))]
		public virtual List<SysProcessUserTaskFolder> CollectionOfSysProcessUserTaskFolderByFolderType { get; set; }

		/// <summary>
		/// Collection of SysSettingsFolder by column FolderTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysSettingsFolder">See more about the SysSettingsFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysSettingsFolder.FolderTypeId))]
		public virtual List<SysSettingsFolder> CollectionOfSysSettingsFolderByFolderType { get; set; }

		/// <summary>
		/// Collection of SysTranslationFolder by column FolderTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysTranslationFolder">See more about the SysTranslationFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysTranslationFolder.FolderTypeId))]
		public virtual List<SysTranslationFolder> CollectionOfSysTranslationFolderByFolderType { get; set; }

		/// <summary>
		/// Collection of VwProcessLibFolder by column FolderTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwProcessLibFolder">See more about the VwProcessLibFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwProcessLibFolder.FolderTypeId))]
		public virtual List<VwProcessLibFolder> CollectionOfVwProcessLibFolderByFolderType { get; set; }

		/// <summary>
		/// Collection of VwSysDcmLibFolder by column FolderTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysDcmLibFolder">See more about the VwSysDcmLibFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysDcmLibFolder.FolderTypeId))]
		public virtual List<VwSysDcmLibFolder> CollectionOfVwSysDcmLibFolderByFolderType { get; set; }

		/// <summary>
		/// Collection of VwSysProcessFolder by column FolderTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysProcessFolder">See more about the VwSysProcessFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysProcessFolder.FolderTypeId))]
		public virtual List<VwSysProcessFolder> CollectionOfVwSysProcessFolderByFolderType { get; set; }

		/// <summary>
		/// Collection of WebServiceV2Folder by column FolderTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebServiceV2Folder">See more about the WebServiceV2Folder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebServiceV2Folder.FolderTypeId))]
		public virtual List<WebServiceV2Folder> CollectionOfWebServiceV2FolderByFolderType { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
