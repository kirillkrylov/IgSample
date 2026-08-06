#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("CommunicationType")]
	public class CommunicationType: BaseModel {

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

		[SchemaProperty("Image")]
		public string Image { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("HyperlinkTemplate")]
		public string HyperlinkTemplate { get; set; }

		[SchemaProperty("UseforAccounts")]
		public bool UseforAccounts { get; set; }

		[SchemaProperty("UseforContacts")]
		public bool UseforContacts { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		/// <summary>
		/// Only .svg images allowed
		/// </summary>
		[SchemaProperty("ImageLink")]
		public string ImageLinkId { get; set; }

		/// <inheritdoc cref="ImageLinkId"/>
		[LookupProperty("ImageLink")]
		public virtual SysImage ImageLink { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("DisplayFormat")]
		public string DisplayFormat { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of AccountCommunication by column CommunicationTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountCommunication">See more about the AccountCommunication model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountCommunication.CommunicationTypeId))]
		public virtual List<AccountCommunication> CollectionOfAccountCommunicationByCommunicationType { get; set; }

		/// <summary>
		/// Collection of BaseCommunication by column CommunicationTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseCommunication">See more about the BaseCommunication model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseCommunication.CommunicationTypeId))]
		public virtual List<BaseCommunication> CollectionOfBaseCommunicationByCommunicationType { get; set; }

		/// <summary>
		/// Collection of ComTypebyCommunication by column CommunicationTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ComTypebyCommunication">See more about the ComTypebyCommunication model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ComTypebyCommunication.CommunicationTypeId))]
		public virtual List<ComTypebyCommunication> CollectionOfComTypebyCommunicationByCommunicationType { get; set; }

		/// <summary>
		/// Collection of ContactCommunication by column CommunicationTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactCommunication">See more about the ContactCommunication model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactCommunication.CommunicationTypeId))]
		public virtual List<ContactCommunication> CollectionOfContactCommunicationByCommunicationType { get; set; }

		/// <summary>
		/// Collection of ContactCorrespondence by column SourceId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactCorrespondence">See more about the ContactCorrespondence model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactCorrespondence.SourceId))]
		public virtual List<ContactCorrespondence> CollectionOfContactCorrespondenceBySource { get; set; }

		/// <summary>
		/// Collection of CTISearchResult by column CommunicationTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.CTISearchResult">See more about the CTISearchResult model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.CTISearchResult.CommunicationTypeId))]
		public virtual List<CTISearchResult> CollectionOfCTISearchResultByCommunicationType { get; set; }

		/// <summary>
		/// Collection of EmailTemplateMacros by column AccountCommunicationTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailTemplateMacros">See more about the EmailTemplateMacros model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailTemplateMacros.AccountCommunicationTypeId))]
		public virtual List<EmailTemplateMacros> CollectionOfEmailTemplateMacrosByAccountCommunicationType { get; set; }

		/// <summary>
		/// Collection of EnrchTypeMapping by column CommunicationTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EnrchTypeMapping">See more about the EnrchTypeMapping model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EnrchTypeMapping.CommunicationTypeId))]
		public virtual List<EnrchTypeMapping> CollectionOfEnrchTypeMappingByCommunicationType { get; set; }

		/// <summary>
		/// Collection of SocialAccount by column TypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SocialAccount">See more about the SocialAccount model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SocialAccount.TypeId))]
		public virtual List<SocialAccount> CollectionOfSocialAccountByType { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
