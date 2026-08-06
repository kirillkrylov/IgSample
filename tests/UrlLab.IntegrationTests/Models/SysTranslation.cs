#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysTranslation")]
	public class SysTranslation: BaseModel {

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
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Key")]
		public string Key { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language0")]
		public string Language0 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language1")]
		public string Language1 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language2")]
		public string Language2 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language3")]
		public string Language3 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language4")]
		public string Language4 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language5")]
		public string Language5 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language6")]
		public string Language6 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language7")]
		public string Language7 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language8")]
		public string Language8 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language9")]
		public string Language9 { get; set; }

		[SchemaProperty("IsVerified0")]
		public bool IsVerified0 { get; set; }

		[SchemaProperty("IsVerified1")]
		public bool IsVerified1 { get; set; }

		[SchemaProperty("IsVerified2")]
		public bool IsVerified2 { get; set; }

		[SchemaProperty("IsVerified3")]
		public bool IsVerified3 { get; set; }

		[SchemaProperty("IsVerified4")]
		public bool IsVerified4 { get; set; }

		[SchemaProperty("IsVerified5")]
		public bool IsVerified5 { get; set; }

		[SchemaProperty("IsVerified6")]
		public bool IsVerified6 { get; set; }

		[SchemaProperty("IsVerified7")]
		public bool IsVerified7 { get; set; }

		[SchemaProperty("IsVerified8")]
		public bool IsVerified8 { get; set; }

		[SchemaProperty("IsVerified9")]
		public bool IsVerified9 { get; set; }

		[SchemaProperty("IsChanged0")]
		public bool IsChanged0 { get; set; }

		[SchemaProperty("IsChanged1")]
		public bool IsChanged1 { get; set; }

		[SchemaProperty("IsChanged2")]
		public bool IsChanged2 { get; set; }

		[SchemaProperty("IsChanged3")]
		public bool IsChanged3 { get; set; }

		[SchemaProperty("IsChanged4")]
		public bool IsChanged4 { get; set; }

		[SchemaProperty("IsChanged5")]
		public bool IsChanged5 { get; set; }

		[SchemaProperty("IsChanged6")]
		public bool IsChanged6 { get; set; }

		[SchemaProperty("IsChanged7")]
		public bool IsChanged7 { get; set; }

		[SchemaProperty("IsChanged8")]
		public bool IsChanged8 { get; set; }

		[SchemaProperty("IsChanged9")]
		public bool IsChanged9 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language10")]
		public string Language10 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language11")]
		public string Language11 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language12")]
		public string Language12 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language13")]
		public string Language13 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language14")]
		public string Language14 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language15")]
		public string Language15 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language16")]
		public string Language16 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language17")]
		public string Language17 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language18")]
		public string Language18 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language19")]
		public string Language19 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language20")]
		public string Language20 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language21")]
		public string Language21 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language22")]
		public string Language22 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language23")]
		public string Language23 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language24")]
		public string Language24 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language25")]
		public string Language25 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language26")]
		public string Language26 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language27")]
		public string Language27 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language28")]
		public string Language28 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language29")]
		public string Language29 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language30")]
		public string Language30 { get; set; }

		[SchemaProperty("IsVerified10")]
		public bool IsVerified10 { get; set; }

		[SchemaProperty("IsVerified11")]
		public bool IsVerified11 { get; set; }

		[SchemaProperty("IsVerified12")]
		public bool IsVerified12 { get; set; }

		[SchemaProperty("IsVerified13")]
		public bool IsVerified13 { get; set; }

		[SchemaProperty("IsVerified14")]
		public bool IsVerified14 { get; set; }

		[SchemaProperty("IsVerified15")]
		public bool IsVerified15 { get; set; }

		[SchemaProperty("IsVerified16")]
		public bool IsVerified16 { get; set; }

		[SchemaProperty("IsVerified17")]
		public bool IsVerified17 { get; set; }

		[SchemaProperty("IsVerified18")]
		public bool IsVerified18 { get; set; }

		[SchemaProperty("IsVerified19")]
		public bool IsVerified19 { get; set; }

		[SchemaProperty("IsVerified20")]
		public bool IsVerified20 { get; set; }

		[SchemaProperty("IsVerified21")]
		public bool IsVerified21 { get; set; }

		[SchemaProperty("IsVerified22")]
		public bool IsVerified22 { get; set; }

		[SchemaProperty("IsVerified23")]
		public bool IsVerified23 { get; set; }

		[SchemaProperty("IsVerified24")]
		public bool IsVerified24 { get; set; }

		[SchemaProperty("IsVerified25")]
		public bool IsVerified25 { get; set; }

		[SchemaProperty("IsVerified26")]
		public bool IsVerified26 { get; set; }

		[SchemaProperty("IsVerified27")]
		public bool IsVerified27 { get; set; }

		[SchemaProperty("IsVerified28")]
		public bool IsVerified28 { get; set; }

		[SchemaProperty("IsVerified29")]
		public bool IsVerified29 { get; set; }

		[SchemaProperty("IsVerified30")]
		public bool IsVerified30 { get; set; }

		[SchemaProperty("IsChanged10")]
		public bool IsChanged10 { get; set; }

		[SchemaProperty("IsChanged11")]
		public bool IsChanged11 { get; set; }

		[SchemaProperty("IsChanged12")]
		public bool IsChanged12 { get; set; }

		[SchemaProperty("IsChanged13")]
		public bool IsChanged13 { get; set; }

		[SchemaProperty("IsChanged14")]
		public bool IsChanged14 { get; set; }

		[SchemaProperty("IsChanged15")]
		public bool IsChanged15 { get; set; }

		[SchemaProperty("IsChanged16")]
		public bool IsChanged16 { get; set; }

		[SchemaProperty("IsChanged17")]
		public bool IsChanged17 { get; set; }

		[SchemaProperty("IsChanged18")]
		public bool IsChanged18 { get; set; }

		[SchemaProperty("IsChanged19")]
		public bool IsChanged19 { get; set; }

		[SchemaProperty("IsChanged20")]
		public bool IsChanged20 { get; set; }

		[SchemaProperty("IsChanged21")]
		public bool IsChanged21 { get; set; }

		[SchemaProperty("IsChanged22")]
		public bool IsChanged22 { get; set; }

		[SchemaProperty("IsChanged23")]
		public bool IsChanged23 { get; set; }

		[SchemaProperty("IsChanged24")]
		public bool IsChanged24 { get; set; }

		[SchemaProperty("IsChanged25")]
		public bool IsChanged25 { get; set; }

		[SchemaProperty("IsChanged26")]
		public bool IsChanged26 { get; set; }

		[SchemaProperty("IsChanged27")]
		public bool IsChanged27 { get; set; }

		[SchemaProperty("IsChanged28")]
		public bool IsChanged28 { get; set; }

		[SchemaProperty("IsChanged29")]
		public bool IsChanged29 { get; set; }

		[SchemaProperty("IsChanged30")]
		public bool IsChanged30 { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language0Short")]
		public string Language0Short { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language1Short")]
		public string Language1Short { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language2Short")]
		public string Language2Short { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language3Short")]
		public string Language3Short { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language4Short")]
		public string Language4Short { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language5Short")]
		public string Language5Short { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language6Short")]
		public string Language6Short { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language7Short")]
		public string Language7Short { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language8Short")]
		public string Language8Short { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language9Short")]
		public string Language9Short { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language10Short")]
		public string Language10Short { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language11Short")]
		public string Language11Short { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language12Short")]
		public string Language12Short { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language13Short")]
		public string Language13Short { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language14Short")]
		public string Language14Short { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language15Short")]
		public string Language15Short { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language16Short")]
		public string Language16Short { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language17Short")]
		public string Language17Short { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language18Short")]
		public string Language18Short { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language19Short")]
		public string Language19Short { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language20Short")]
		public string Language20Short { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language21Short")]
		public string Language21Short { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language22Short")]
		public string Language22Short { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language23Short")]
		public string Language23Short { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language24Short")]
		public string Language24Short { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language25Short")]
		public string Language25Short { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language26Short")]
		public string Language26Short { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language27Short")]
		public string Language27Short { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language28Short")]
		public string Language28Short { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language29Short")]
		public string Language29Short { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language30Short")]
		public string Language30Short { get; set; }

		[SchemaProperty("ErrorMessage")]
		public string ErrorMessage { get; set; }

		[SchemaProperty("IsVerified35")]
		public bool IsVerified35 { get; set; }

		[SchemaProperty("IsVerified34")]
		public bool IsVerified34 { get; set; }

		[SchemaProperty("IsVerified33")]
		public bool IsVerified33 { get; set; }

		[SchemaProperty("IsVerified32")]
		public bool IsVerified32 { get; set; }

		[SchemaProperty("IsVerified31")]
		public bool IsVerified31 { get; set; }

		[SchemaProperty("IsChanged35")]
		public bool IsChanged35 { get; set; }

		[SchemaProperty("IsChanged34")]
		public bool IsChanged34 { get; set; }

		[SchemaProperty("IsChanged33")]
		public bool IsChanged33 { get; set; }

		[SchemaProperty("IsChanged32")]
		public bool IsChanged32 { get; set; }

		[SchemaProperty("IsChanged31")]
		public bool IsChanged31 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language35")]
		public string Language35 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language34")]
		public string Language34 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language33")]
		public string Language33 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language32")]
		public string Language32 { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language31")]
		public string Language31 { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language35Short")]
		public string Language35Short { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language34Short")]
		public string Language34Short { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language33Short")]
		public string Language33Short { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language32Short")]
		public string Language32Short { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Language31Short")]
		public string Language31Short { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of SysTranslationInFolder by column SysTranslationId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysTranslationInFolder">See more about the SysTranslationInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysTranslationInFolder.SysTranslationId))]
		public virtual List<SysTranslationInFolder> CollectionOfSysTranslationInFolderBySysTranslation { get; set; }

		/// <summary>
		/// Collection of SysTranslationInTag by column EntityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysTranslationInTag">See more about the SysTranslationInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysTranslationInTag.EntityId))]
		public virtual List<SysTranslationInTag> CollectionOfSysTranslationInTagByEntity { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
