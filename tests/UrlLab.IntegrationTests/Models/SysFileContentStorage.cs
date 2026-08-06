#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysFileContentStorage")]
	public class SysFileContentStorage: BaseModel {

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

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("TypeName")]
		public string TypeName { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Code")]
		public string Code { get; set; }

		[SchemaProperty("ConnectionString")]
		public String ConnectionString { get; set; }

		[SchemaProperty("RecordInactive")]
		public bool RecordInactive { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of AccountFile by column SysFileStorageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountFile">See more about the AccountFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountFile.SysFileStorageId))]
		public virtual List<AccountFile> CollectionOfAccountFileBySysFileStorage { get; set; }

		/// <summary>
		/// Collection of ActivityFile by column SysFileStorageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityFile">See more about the ActivityFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityFile.SysFileStorageId))]
		public virtual List<ActivityFile> CollectionOfActivityFileBySysFileStorage { get; set; }

		/// <summary>
		/// Collection of CallFile by column SysFileStorageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CallFile">See more about the CallFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CallFile.SysFileStorageId))]
		public virtual List<CallFile> CollectionOfCallFileBySysFileStorage { get; set; }

		/// <summary>
		/// Collection of ContactFile by column SysFileStorageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactFile">See more about the ContactFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactFile.SysFileStorageId))]
		public virtual List<ContactFile> CollectionOfContactFileBySysFileStorage { get; set; }

		/// <summary>
		/// Collection of ContentBlockFile by column SysFileStorageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContentBlockFile">See more about the ContentBlockFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContentBlockFile.SysFileStorageId))]
		public virtual List<ContentBlockFile> CollectionOfContentBlockFileBySysFileStorage { get; set; }

		/// <summary>
		/// Collection of CreatioAIIntentFile by column SysFileStorageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CreatioAIIntentFile">See more about the CreatioAIIntentFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CreatioAIIntentFile.SysFileStorageId))]
		public virtual List<CreatioAIIntentFile> CollectionOfCreatioAIIntentFileBySysFileStorage { get; set; }

		/// <summary>
		/// Collection of CreatioAISessionFile by column SysFileStorageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CreatioAISessionFile">See more about the CreatioAISessionFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CreatioAISessionFile.SysFileStorageId))]
		public virtual List<CreatioAISessionFile> CollectionOfCreatioAISessionFileBySysFileStorage { get; set; }

		/// <summary>
		/// Collection of EmailTemplateFile by column SysFileStorageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailTemplateFile">See more about the EmailTemplateFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailTemplateFile.SysFileStorageId))]
		public virtual List<EmailTemplateFile> CollectionOfEmailTemplateFileBySysFileStorage { get; set; }

		/// <summary>
		/// Collection of EmployeeFile by column SysFileStorageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmployeeFile">See more about the EmployeeFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmployeeFile.SysFileStorageId))]
		public virtual List<EmployeeFile> CollectionOfEmployeeFileBySysFileStorage { get; set; }

		/// <summary>
		/// Collection of ExternalAccessFile by column SysFileStorageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ExternalAccessFile">See more about the ExternalAccessFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ExternalAccessFile.SysFileStorageId))]
		public virtual List<ExternalAccessFile> CollectionOfExternalAccessFileBySysFileStorage { get; set; }

		/// <summary>
		/// Collection of FeedFile by column SysFileStorageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FeedFile">See more about the FeedFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FeedFile.SysFileStorageId))]
		public virtual List<FeedFile> CollectionOfFeedFileBySysFileStorage { get; set; }

		/// <summary>
		/// Collection of File by column SysFileStorageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.File">See more about the File model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.File.SysFileStorageId))]
		public virtual List<File> CollectionOfFileBySysFileStorage { get; set; }

		/// <summary>
		/// Collection of GeneratedWebFormFile by column SysFileStorageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.GeneratedWebFormFile">See more about the GeneratedWebFormFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.GeneratedWebFormFile.SysFileStorageId))]
		public virtual List<GeneratedWebFormFile> CollectionOfGeneratedWebFormFileBySysFileStorage { get; set; }

		/// <summary>
		/// Collection of KnowledgeBaseFile by column SysFileStorageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnowledgeBaseFile">See more about the KnowledgeBaseFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnowledgeBaseFile.SysFileStorageId))]
		public virtual List<KnowledgeBaseFile> CollectionOfKnowledgeBaseFileBySysFileStorage { get; set; }

		/// <summary>
		/// Collection of KnwSourceFile by column SysFileStorageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnwSourceFile">See more about the KnwSourceFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnwSourceFile.SysFileStorageId))]
		public virtual List<KnwSourceFile> CollectionOfKnwSourceFileBySysFileStorage { get; set; }

		/// <summary>
		/// Collection of MailboxSettingsFile by column SysFileStorageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MailboxSettingsFile">See more about the MailboxSettingsFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MailboxSettingsFile.SysFileStorageId))]
		public virtual List<MailboxSettingsFile> CollectionOfMailboxSettingsFileBySysFileStorage { get; set; }

		/// <summary>
		/// Collection of MLModelFile by column SysFileStorageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLModelFile">See more about the MLModelFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLModelFile.SysFileStorageId))]
		public virtual List<MLModelFile> CollectionOfMLModelFileBySysFileStorage { get; set; }

		/// <summary>
		/// Collection of OAuth20AppFile by column SysFileStorageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuth20AppFile">See more about the OAuth20AppFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuth20AppFile.SysFileStorageId))]
		public virtual List<OAuth20AppFile> CollectionOfOAuth20AppFileBySysFileStorage { get; set; }

		/// <summary>
		/// Collection of OmnichannelMessageFile by column SysFileStorageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmnichannelMessageFile">See more about the OmnichannelMessageFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmnichannelMessageFile.SysFileStorageId))]
		public virtual List<OmnichannelMessageFile> CollectionOfOmnichannelMessageFileBySysFileStorage { get; set; }

		/// <summary>
		/// Collection of OmniChatFile by column SysFileStorageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmniChatFile">See more about the OmniChatFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmniChatFile.SysFileStorageId))]
		public virtual List<OmniChatFile> CollectionOfOmniChatFileBySysFileStorage { get; set; }

		/// <summary>
		/// Collection of ProductFile by column SysFileStorageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ProductFile">See more about the ProductFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ProductFile.SysFileStorageId))]
		public virtual List<ProductFile> CollectionOfProductFileBySysFileStorage { get; set; }

		/// <summary>
		/// Collection of SysFile by column SysFileStorageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysFile">See more about the SysFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysFile.SysFileStorageId))]
		public virtual List<SysFile> CollectionOfSysFileBySysFileStorage { get; set; }

		/// <summary>
		/// Collection of SysProcessFile by column SysFileStorageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessFile">See more about the SysProcessFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessFile.SysFileStorageId))]
		public virtual List<SysProcessFile> CollectionOfSysProcessFileBySysFileStorage { get; set; }

		/// <summary>
		/// Collection of VwProcessLibFile by column SysFileStorageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwProcessLibFile">See more about the VwProcessLibFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwProcessLibFile.SysFileStorageId))]
		public virtual List<VwProcessLibFile> CollectionOfVwProcessLibFileBySysFileStorage { get; set; }

		/// <summary>
		/// Collection of VwSysProcessFile by column SysFileStorageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysProcessFile">See more about the VwSysProcessFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysProcessFile.SysFileStorageId))]
		public virtual List<VwSysProcessFile> CollectionOfVwSysProcessFileBySysFileStorage { get; set; }

		/// <summary>
		/// Collection of WebServiceV2File by column SysFileStorageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebServiceV2File">See more about the WebServiceV2File model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebServiceV2File.SysFileStorageId))]
		public virtual List<WebServiceV2File> CollectionOfWebServiceV2FileBySysFileStorage { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
