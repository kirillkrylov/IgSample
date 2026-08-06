#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("EmailTemplate")]
	public class EmailTemplate: BaseModel {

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
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[SchemaProperty("Object")]
		public Guid ObjectId { get; set; }

		[LookupProperty("Object")]
		public virtual VwSysSchemaInfo Object { get; set; }

		[SchemaProperty("Subject")]
		public string Subject { get; set; }

		[SchemaProperty("Priority")]
		public Guid PriorityId { get; set; }

		[LookupProperty("Priority")]
		public virtual ActivityPriority Priority { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Body")]
		public string Body { get; set; }

		[SchemaProperty("IsHtmlBody")]
		public bool IsHtmlBody { get; set; }

		[SchemaProperty("SendIndividualEmail")]
		public Guid SendIndividualEmailId { get; set; }

		[LookupProperty("SendIndividualEmail")]
		public virtual EmailTemplateSendFlag SendIndividualEmail { get; set; }

		[SchemaProperty("SaveAsActivity")]
		public bool SaveAsActivity { get; set; }

		[SchemaProperty("ObjectFieldInActivity")]
		public Guid ObjectFieldInActivity { get; set; }

		[SchemaProperty("ShowBeforeSending")]
		public bool ShowBeforeSending { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("TemplateConfig")]
		public string TemplateConfig { get; set; }

		[SchemaProperty("ConfigType")]
		public int ConfigType { get; set; }

		[SchemaProperty("PreviewImage")]
		public Guid PreviewImageId { get; set; }

		[LookupProperty("PreviewImage")]
		public virtual SysImage PreviewImage { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Notes")]
		public string Notes { get; set; }

		[SchemaProperty("TemplateType")]
		public Guid TemplateTypeId { get; set; }

		[LookupProperty("TemplateType")]
		public virtual MessageTemplateType TemplateType { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of EmailTemplateActivity by column EmailTemplateId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailTemplateActivity">See more about the EmailTemplateActivity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailTemplateActivity.EmailTemplateId))]
		public virtual List<EmailTemplateActivity> CollectionOfEmailTemplateActivityByEmailTemplate { get; set; }

		/// <summary>
		/// Collection of EmailTemplateFile by column EmailTemplateId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailTemplateFile">See more about the EmailTemplateFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailTemplateFile.EmailTemplateId))]
		public virtual List<EmailTemplateFile> CollectionOfEmailTemplateFileByEmailTemplate { get; set; }

		/// <summary>
		/// Collection of EmailTemplateInFolder by column EmailTemplateId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailTemplateInFolder">See more about the EmailTemplateInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailTemplateInFolder.EmailTemplateId))]
		public virtual List<EmailTemplateInFolder> CollectionOfEmailTemplateInFolderByEmailTemplate { get; set; }

		/// <summary>
		/// Collection of EmailTemplateInTag by column EntityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailTemplateInTag">See more about the EmailTemplateInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailTemplateInTag.EntityId))]
		public virtual List<EmailTemplateInTag> CollectionOfEmailTemplateInTagByEntity { get; set; }

		/// <summary>
		/// Collection of EmailTemplateLang by column EmailTemplateId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailTemplateLang">See more about the EmailTemplateLang model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailTemplateLang.EmailTemplateId))]
		public virtual List<EmailTemplateLang> CollectionOfEmailTemplateLangByEmailTemplate { get; set; }

		/// <summary>
		/// Collection of OperatorTemplateUsage by column TemplateId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OperatorTemplateUsage">See more about the OperatorTemplateUsage model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OperatorTemplateUsage.TemplateId))]
		public virtual List<OperatorTemplateUsage> CollectionOfOperatorTemplateUsageByTemplate { get; set; }

		/// <summary>
		/// Collection of SocialFeedFavoriteTpl by column EmailTemplateId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialFeedFavoriteTpl">See more about the SocialFeedFavoriteTpl model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialFeedFavoriteTpl.EmailTemplateId))]
		public virtual List<SocialFeedFavoriteTpl> CollectionOfSocialFeedFavoriteTplByEmailTemplate { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
