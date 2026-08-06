#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("FileGroup")]
	public class FileGroup: BaseModel {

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

		#endregion

		#region Details

		/// <summary>
		/// Collection of AccountFile by column FileGroupId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountFile">See more about the AccountFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountFile.FileGroupId))]
		public virtual List<AccountFile> CollectionOfAccountFileByFileGroup { get; set; }

		/// <summary>
		/// Collection of ActivityFile by column FileGroupId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityFile">See more about the ActivityFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityFile.FileGroupId))]
		public virtual List<ActivityFile> CollectionOfActivityFileByFileGroup { get; set; }

		/// <summary>
		/// Collection of CallFile by column FileGroupId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CallFile">See more about the CallFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CallFile.FileGroupId))]
		public virtual List<CallFile> CollectionOfCallFileByFileGroup { get; set; }

		/// <summary>
		/// Collection of ContactFile by column FileGroupId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactFile">See more about the ContactFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactFile.FileGroupId))]
		public virtual List<ContactFile> CollectionOfContactFileByFileGroup { get; set; }

		/// <summary>
		/// Collection of ContentBlockFile by column FileGroupId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContentBlockFile">See more about the ContentBlockFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContentBlockFile.FileGroupId))]
		public virtual List<ContentBlockFile> CollectionOfContentBlockFileByFileGroup { get; set; }

		/// <summary>
		/// Collection of CreatioAIIntentFile by column FileGroupId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CreatioAIIntentFile">See more about the CreatioAIIntentFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CreatioAIIntentFile.FileGroupId))]
		public virtual List<CreatioAIIntentFile> CollectionOfCreatioAIIntentFileByFileGroup { get; set; }

		/// <summary>
		/// Collection of CreatioAISessionFile by column FileGroupId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CreatioAISessionFile">See more about the CreatioAISessionFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CreatioAISessionFile.FileGroupId))]
		public virtual List<CreatioAISessionFile> CollectionOfCreatioAISessionFileByFileGroup { get; set; }

		/// <summary>
		/// Collection of EmailTemplateFile by column FileGroupId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailTemplateFile">See more about the EmailTemplateFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailTemplateFile.FileGroupId))]
		public virtual List<EmailTemplateFile> CollectionOfEmailTemplateFileByFileGroup { get; set; }

		/// <summary>
		/// Collection of EmployeeFile by column FileGroupId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmployeeFile">See more about the EmployeeFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmployeeFile.FileGroupId))]
		public virtual List<EmployeeFile> CollectionOfEmployeeFileByFileGroup { get; set; }

		/// <summary>
		/// Collection of ExternalAccessFile by column FileGroupId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ExternalAccessFile">See more about the ExternalAccessFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ExternalAccessFile.FileGroupId))]
		public virtual List<ExternalAccessFile> CollectionOfExternalAccessFileByFileGroup { get; set; }

		/// <summary>
		/// Collection of FeedFile by column FileGroupId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.FeedFile">See more about the FeedFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.FeedFile.FileGroupId))]
		public virtual List<FeedFile> CollectionOfFeedFileByFileGroup { get; set; }

		/// <summary>
		/// Collection of File by column FileGroupId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.File">See more about the File model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.File.FileGroupId))]
		public virtual List<File> CollectionOfFileByFileGroup { get; set; }

		/// <summary>
		/// Collection of GeneratedWebFormFile by column FileGroupId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.GeneratedWebFormFile">See more about the GeneratedWebFormFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.GeneratedWebFormFile.FileGroupId))]
		public virtual List<GeneratedWebFormFile> CollectionOfGeneratedWebFormFileByFileGroup { get; set; }

		/// <summary>
		/// Collection of KnowledgeBaseFile by column FileGroupId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnowledgeBaseFile">See more about the KnowledgeBaseFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnowledgeBaseFile.FileGroupId))]
		public virtual List<KnowledgeBaseFile> CollectionOfKnowledgeBaseFileByFileGroup { get; set; }

		/// <summary>
		/// Collection of KnwSourceFile by column FileGroupId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnwSourceFile">See more about the KnwSourceFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnwSourceFile.FileGroupId))]
		public virtual List<KnwSourceFile> CollectionOfKnwSourceFileByFileGroup { get; set; }

		/// <summary>
		/// Collection of MailboxSettingsFile by column FileGroupId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MailboxSettingsFile">See more about the MailboxSettingsFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MailboxSettingsFile.FileGroupId))]
		public virtual List<MailboxSettingsFile> CollectionOfMailboxSettingsFileByFileGroup { get; set; }

		/// <summary>
		/// Collection of MLModelFile by column FileGroupId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLModelFile">See more about the MLModelFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLModelFile.FileGroupId))]
		public virtual List<MLModelFile> CollectionOfMLModelFileByFileGroup { get; set; }

		/// <summary>
		/// Collection of OAuth20AppFile by column FileGroupId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuth20AppFile">See more about the OAuth20AppFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuth20AppFile.FileGroupId))]
		public virtual List<OAuth20AppFile> CollectionOfOAuth20AppFileByFileGroup { get; set; }

		/// <summary>
		/// Collection of OmnichannelMessageFile by column FileGroupId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmnichannelMessageFile">See more about the OmnichannelMessageFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmnichannelMessageFile.FileGroupId))]
		public virtual List<OmnichannelMessageFile> CollectionOfOmnichannelMessageFileByFileGroup { get; set; }

		/// <summary>
		/// Collection of OmniChatFile by column FileGroupId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmniChatFile">See more about the OmniChatFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmniChatFile.FileGroupId))]
		public virtual List<OmniChatFile> CollectionOfOmniChatFileByFileGroup { get; set; }

		/// <summary>
		/// Collection of ProductFile by column FileGroupId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ProductFile">See more about the ProductFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ProductFile.FileGroupId))]
		public virtual List<ProductFile> CollectionOfProductFileByFileGroup { get; set; }

		/// <summary>
		/// Collection of SysFile by column FileGroupId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysFile">See more about the SysFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysFile.FileGroupId))]
		public virtual List<SysFile> CollectionOfSysFileByFileGroup { get; set; }

		/// <summary>
		/// Collection of SysProcessFile by column FileGroupId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysProcessFile">See more about the SysProcessFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysProcessFile.FileGroupId))]
		public virtual List<SysProcessFile> CollectionOfSysProcessFileByFileGroup { get; set; }

		/// <summary>
		/// Collection of VwProcessLibFile by column FileGroupId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwProcessLibFile">See more about the VwProcessLibFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwProcessLibFile.FileGroupId))]
		public virtual List<VwProcessLibFile> CollectionOfVwProcessLibFileByFileGroup { get; set; }

		/// <summary>
		/// Collection of VwSysProcessFile by column FileGroupId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysProcessFile">See more about the VwSysProcessFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysProcessFile.FileGroupId))]
		public virtual List<VwSysProcessFile> CollectionOfVwSysProcessFileByFileGroup { get; set; }

		/// <summary>
		/// Collection of WebServiceV2File by column FileGroupId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebServiceV2File">See more about the WebServiceV2File model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebServiceV2File.FileGroupId))]
		public virtual List<WebServiceV2File> CollectionOfWebServiceV2FileByFileGroup { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
