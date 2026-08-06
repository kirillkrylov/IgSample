#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("EnrchTextEntity")]
	public class EnrchTextEntity: BaseModel {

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

		[SchemaProperty("EnrchEmailData")]
		public Guid EnrchEmailDataId { get; set; }

		[LookupProperty("EnrchEmailData")]
		public virtual EnrchEmailData EnrchEmailData { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Type")]
		public string Type { get; set; }

		[SchemaProperty("JsonData")]
		public string JsonData { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Hash")]
		public string Hash { get; set; }

		[SchemaProperty("Parent")]
		public Guid ParentId { get; set; }

		[LookupProperty("Parent")]
		public virtual EnrchTextEntity Parent { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("DuplicationStatus")]
		public string DuplicationStatus { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Source")]
		public string Source { get; set; }

		[SchemaProperty("HashVersion")]
		public int HashVersion { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of EnrchFoundAccount by column EnrchTextEntityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EnrchFoundAccount">See more about the EnrchFoundAccount model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EnrchFoundAccount.EnrchTextEntityId))]
		public virtual List<EnrchFoundAccount> CollectionOfEnrchFoundAccountByEnrchTextEntity { get; set; }

		/// <summary>
		/// Collection of EnrchFoundContact by column EnrchTextEntityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EnrchFoundContact">See more about the EnrchFoundContact model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EnrchFoundContact.EnrchTextEntityId))]
		public virtual List<EnrchFoundContact> CollectionOfEnrchFoundContactByEnrchTextEntity { get; set; }

		/// <summary>
		/// Collection of EnrchTextEntity by column ParentId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EnrchTextEntity">See more about the EnrchTextEntity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EnrchTextEntity.ParentId))]
		public virtual List<EnrchTextEntity> CollectionOfEnrchTextEntityByParent { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
