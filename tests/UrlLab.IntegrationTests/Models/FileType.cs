#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("FileType")]
	public class FileType: BaseModel {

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

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of AccountFile by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountFile">See more about the AccountFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountFile.TypeId))]
		public virtual List<AccountFile> CollectionOfAccountFileByType { get; set; }

		/// <summary>
		/// Collection of ActivityFile by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityFile">See more about the ActivityFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityFile.TypeId))]
		public virtual List<ActivityFile> CollectionOfActivityFileByType { get; set; }

		/// <summary>
		/// Collection of CallFile by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CallFile">See more about the CallFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CallFile.TypeId))]
		public virtual List<CallFile> CollectionOfCallFileByType { get; set; }

		/// <summary>
		/// Collection of ContactFile by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactFile">See more about the ContactFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactFile.TypeId))]
		public virtual List<ContactFile> CollectionOfContactFileByType { get; set; }

		/// <summary>
		/// Collection of ContentBlockFile by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContentBlockFile">See more about the ContentBlockFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContentBlockFile.TypeId))]
		public virtual List<ContentBlockFile> CollectionOfContentBlockFileByType { get; set; }

		/// <summary>
		/// Collection of CreatioAIIntentFile by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CreatioAIIntentFile">See more about the CreatioAIIntentFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CreatioAIIntentFile.TypeId))]
		public virtual List<CreatioAIIntentFile> CollectionOfCreatioAIIntentFileByType { get; set; }

		/// <summary>
		/// Collection of CreatioAISessionFile by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CreatioAISessionFile">See more about the CreatioAISessionFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CreatioAISessionFile.TypeId))]
		public virtual List<CreatioAISessionFile> CollectionOfCreatioAISessionFileByType { get; set; }

		/// <summary>
		/// Collection of EmailTemplateFile by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailTemplateFile">See more about the EmailTemplateFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailTemplateFile.TypeId))]
		public virtual List<EmailTemplateFile> CollectionOfEmailTemplateFileByType { get; set; }

		/// <summary>
		/// Collection of EmployeeFile by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmployeeFile">See more about the EmployeeFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmployeeFile.TypeId))]
		public virtual List<EmployeeFile> CollectionOfEmployeeFileByType { get; set; }

		/// <summary>
		/// Collection of ExternalAccessFile by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ExternalAccessFile">See more about the ExternalAccessFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ExternalAccessFile.TypeId))]
		public virtual List<ExternalAccessFile> CollectionOfExternalAccessFileByType { get; set; }

		/// <summary>
		/// Collection of FeedFile by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FeedFile">See more about the FeedFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FeedFile.TypeId))]
		public virtual List<FeedFile> CollectionOfFeedFileByType { get; set; }

		/// <summary>
		/// Collection of File by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.File">See more about the File model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.File.TypeId))]
		public virtual List<File> CollectionOfFileByType { get; set; }

		/// <summary>
		/// Collection of GeneratedWebFormFile by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.GeneratedWebFormFile">See more about the GeneratedWebFormFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.GeneratedWebFormFile.TypeId))]
		public virtual List<GeneratedWebFormFile> CollectionOfGeneratedWebFormFileByType { get; set; }

		/// <summary>
		/// Collection of KnowledgeBaseFile by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnowledgeBaseFile">See more about the KnowledgeBaseFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnowledgeBaseFile.TypeId))]
		public virtual List<KnowledgeBaseFile> CollectionOfKnowledgeBaseFileByType { get; set; }

		/// <summary>
		/// Collection of KnwSourceFile by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnwSourceFile">See more about the KnwSourceFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnwSourceFile.TypeId))]
		public virtual List<KnwSourceFile> CollectionOfKnwSourceFileByType { get; set; }

		/// <summary>
		/// Collection of MailboxSettingsFile by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MailboxSettingsFile">See more about the MailboxSettingsFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MailboxSettingsFile.TypeId))]
		public virtual List<MailboxSettingsFile> CollectionOfMailboxSettingsFileByType { get; set; }

		/// <summary>
		/// Collection of MLModelFile by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLModelFile">See more about the MLModelFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLModelFile.TypeId))]
		public virtual List<MLModelFile> CollectionOfMLModelFileByType { get; set; }

		/// <summary>
		/// Collection of OAuth20AppFile by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuth20AppFile">See more about the OAuth20AppFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuth20AppFile.TypeId))]
		public virtual List<OAuth20AppFile> CollectionOfOAuth20AppFileByType { get; set; }

		/// <summary>
		/// Collection of OmnichannelMessageFile by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmnichannelMessageFile">See more about the OmnichannelMessageFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmnichannelMessageFile.TypeId))]
		public virtual List<OmnichannelMessageFile> CollectionOfOmnichannelMessageFileByType { get; set; }

		/// <summary>
		/// Collection of OmniChatFile by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmniChatFile">See more about the OmniChatFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmniChatFile.TypeId))]
		public virtual List<OmniChatFile> CollectionOfOmniChatFileByType { get; set; }

		/// <summary>
		/// Collection of ProductFile by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ProductFile">See more about the ProductFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ProductFile.TypeId))]
		public virtual List<ProductFile> CollectionOfProductFileByType { get; set; }

		/// <summary>
		/// Collection of SamlIdpCertificate by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SamlIdpCertificate">See more about the SamlIdpCertificate model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SamlIdpCertificate.TypeId))]
		public virtual List<SamlIdpCertificate> CollectionOfSamlIdpCertificateByType { get; set; }

		/// <summary>
		/// Collection of SysFile by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysFile">See more about the SysFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysFile.TypeId))]
		public virtual List<SysFile> CollectionOfSysFileByType { get; set; }

		/// <summary>
		/// Collection of SysProcessFile by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessFile">See more about the SysProcessFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessFile.TypeId))]
		public virtual List<SysProcessFile> CollectionOfSysProcessFileByType { get; set; }

		/// <summary>
		/// Collection of VwProcessLibFile by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwProcessLibFile">See more about the VwProcessLibFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwProcessLibFile.TypeId))]
		public virtual List<VwProcessLibFile> CollectionOfVwProcessLibFileByType { get; set; }

		/// <summary>
		/// Collection of VwSysProcessFile by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysProcessFile">See more about the VwSysProcessFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysProcessFile.TypeId))]
		public virtual List<VwSysProcessFile> CollectionOfVwSysProcessFileByType { get; set; }

		/// <summary>
		/// Collection of WebServiceV2File by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebServiceV2File">See more about the WebServiceV2File model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebServiceV2File.TypeId))]
		public virtual List<WebServiceV2File> CollectionOfWebServiceV2FileByType { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
