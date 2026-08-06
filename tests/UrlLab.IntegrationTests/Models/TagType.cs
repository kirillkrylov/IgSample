#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("TagType")]
	public class TagType: BaseModel {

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
		/// Collection of AccountTag by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountTag">See more about the AccountTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountTag.TypeId))]
		public virtual List<AccountTag> CollectionOfAccountTagByType { get; set; }

		/// <summary>
		/// Collection of ActivityTag by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ActivityTag">See more about the ActivityTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ActivityTag.TypeId))]
		public virtual List<ActivityTag> CollectionOfActivityTagByType { get; set; }

		/// <summary>
		/// Collection of BaseTag by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseTag">See more about the BaseTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseTag.TypeId))]
		public virtual List<BaseTag> CollectionOfBaseTagByType { get; set; }

		/// <summary>
		/// Collection of CallTag by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CallTag">See more about the CallTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CallTag.TypeId))]
		public virtual List<CallTag> CollectionOfCallTagByType { get; set; }

		/// <summary>
		/// Collection of ContactTag by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactTag">See more about the ContactTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactTag.TypeId))]
		public virtual List<ContactTag> CollectionOfContactTagByType { get; set; }

		/// <summary>
		/// Collection of ContentBlockTag by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContentBlockTag">See more about the ContentBlockTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContentBlockTag.TypeId))]
		public virtual List<ContentBlockTag> CollectionOfContentBlockTagByType { get; set; }

		/// <summary>
		/// Collection of DuplicatesRuleTag by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DuplicatesRuleTag">See more about the DuplicatesRuleTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DuplicatesRuleTag.TypeId))]
		public virtual List<DuplicatesRuleTag> CollectionOfDuplicatesRuleTagByType { get; set; }

		/// <summary>
		/// Collection of EmailTemplateTag by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailTemplateTag">See more about the EmailTemplateTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailTemplateTag.TypeId))]
		public virtual List<EmailTemplateTag> CollectionOfEmailTemplateTagByType { get; set; }

		/// <summary>
		/// Collection of EmployeeTag by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmployeeTag">See more about the EmployeeTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmployeeTag.TypeId))]
		public virtual List<EmployeeTag> CollectionOfEmployeeTagByType { get; set; }

		/// <summary>
		/// Collection of ExternalAccessTag by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ExternalAccessTag">See more about the ExternalAccessTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ExternalAccessTag.TypeId))]
		public virtual List<ExternalAccessTag> CollectionOfExternalAccessTagByType { get; set; }

		/// <summary>
		/// Collection of GeneratedWebFormTag by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.GeneratedWebFormTag">See more about the GeneratedWebFormTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.GeneratedWebFormTag.TypeId))]
		public virtual List<GeneratedWebFormTag> CollectionOfGeneratedWebFormTagByType { get; set; }

		/// <summary>
		/// Collection of KnowledgeBaseTagV2 by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.KnowledgeBaseTagV2">See more about the KnowledgeBaseTagV2 model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.KnowledgeBaseTagV2.TypeId))]
		public virtual List<KnowledgeBaseTagV2> CollectionOfKnowledgeBaseTagV2ByType { get; set; }

		/// <summary>
		/// Collection of LookupTag by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.LookupTag">See more about the LookupTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.LookupTag.TypeId))]
		public virtual List<LookupTag> CollectionOfLookupTagByType { get; set; }

		/// <summary>
		/// Collection of MLModelTag by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.MLModelTag">See more about the MLModelTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.MLModelTag.TypeId))]
		public virtual List<MLModelTag> CollectionOfMLModelTagByType { get; set; }

		/// <summary>
		/// Collection of OAuth20AppTag by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OAuth20AppTag">See more about the OAuth20AppTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OAuth20AppTag.TypeId))]
		public virtual List<OAuth20AppTag> CollectionOfOAuth20AppTagByType { get; set; }

		/// <summary>
		/// Collection of OmniChatTag by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmniChatTag">See more about the OmniChatTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmniChatTag.TypeId))]
		public virtual List<OmniChatTag> CollectionOfOmniChatTagByType { get; set; }

		/// <summary>
		/// Collection of ProductTag by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ProductTag">See more about the ProductTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ProductTag.TypeId))]
		public virtual List<ProductTag> CollectionOfProductTagByType { get; set; }

		/// <summary>
		/// Collection of SocialChannelTag by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialChannelTag">See more about the SocialChannelTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialChannelTag.TypeId))]
		public virtual List<SocialChannelTag> CollectionOfSocialChannelTagByType { get; set; }

		/// <summary>
		/// Collection of SysTranslationTag by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysTranslationTag">See more about the SysTranslationTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysTranslationTag.TypeId))]
		public virtual List<SysTranslationTag> CollectionOfSysTranslationTagByType { get; set; }

		/// <summary>
		/// Collection of WebServiceV2Tag by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebServiceV2Tag">See more about the WebServiceV2Tag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebServiceV2Tag.TypeId))]
		public virtual List<WebServiceV2Tag> CollectionOfWebServiceV2TagByType { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
