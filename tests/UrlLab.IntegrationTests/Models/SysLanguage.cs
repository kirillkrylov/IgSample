#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysLanguage")]
	public class SysLanguage: BaseModel {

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

		[SchemaProperty("IsUsed")]
		public bool IsUsed { get; set; }

		[SchemaProperty("SysCultureDefId")]
		public Guid SysCultureDefId { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of Channel by column LanguageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Channel">See more about the Channel model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Channel.LanguageId))]
		public virtual List<Channel> CollectionOfChannelByLanguage { get; set; }

		/// <summary>
		/// Collection of Contact by column LanguageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Contact">See more about the Contact model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Contact.LanguageId))]
		public virtual List<Contact> CollectionOfContactByLanguage { get; set; }

		/// <summary>
		/// Collection of EmailTemplateLang by column LanguageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmailTemplateLang">See more about the EmailTemplateLang model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmailTemplateLang.LanguageId))]
		public virtual List<EmailTemplateLang> CollectionOfEmailTemplateLangByLanguage { get; set; }

		/// <summary>
		/// Collection of OmniChat by column LanguageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmniChat">See more about the OmniChat model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmniChat.LanguageId))]
		public virtual List<OmniChat> CollectionOfOmniChatByLanguage { get; set; }

		/// <summary>
		/// Collection of OmniChat by column TranslatedLangId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OmniChat">See more about the OmniChat model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OmniChat.TranslatedLangId))]
		public virtual List<OmniChat> CollectionOfOmniChatByTranslatedLang { get; set; }

		/// <summary>
		/// Collection of Playbook by column CultureId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Playbook">See more about the Playbook model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Playbook.CultureId))]
		public virtual List<Playbook> CollectionOfPlaybookByCulture { get; set; }

		/// <summary>
		/// Collection of SysAdminUnit by column DateTimeFormatId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysAdminUnit">See more about the SysAdminUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysAdminUnit.DateTimeFormatId))]
		public virtual List<SysAdminUnit> CollectionOfSysAdminUnitByDateTimeFormat { get; set; }

		/// <summary>
		/// Collection of SysCulture by column LanguageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysCulture">See more about the SysCulture model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysCulture.LanguageId))]
		public virtual List<SysCulture> CollectionOfSysCultureByLanguage { get; set; }

		/// <summary>
		/// Collection of SysUserProfile by column DateTimeFormatId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysUserProfile">See more about the SysUserProfile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysUserProfile.DateTimeFormatId))]
		public virtual List<SysUserProfile> CollectionOfSysUserProfileByDateTimeFormat { get; set; }

		/// <summary>
		/// Collection of SysUserProfile by column LanguageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysUserProfile">See more about the SysUserProfile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysUserProfile.LanguageId))]
		public virtual List<SysUserProfile> CollectionOfSysUserProfileByLanguage { get; set; }

		/// <summary>
		/// Collection of VirtualEmailTplContent by column LanguageId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VirtualEmailTplContent">See more about the VirtualEmailTplContent model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VirtualEmailTplContent.LanguageId))]
		public virtual List<VirtualEmailTplContent> CollectionOfVirtualEmailTplContentByLanguage { get; set; }

		/// <summary>
		/// Collection of VwSysAdminUnit by column DateTimeFormatId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysAdminUnit">See more about the VwSysAdminUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysAdminUnit.DateTimeFormatId))]
		public virtual List<VwSysAdminUnit> CollectionOfVwSysAdminUnitByDateTimeFormat { get; set; }

		/// <summary>
		/// Collection of VwTechnicalUser by column SysCultureId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwTechnicalUser">See more about the VwTechnicalUser model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwTechnicalUser.SysCultureId))]
		public virtual List<VwTechnicalUser> CollectionOfVwTechnicalUserBySysCulture { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
