#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("Attribute")]
	public class Attribute: BaseModel {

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
		[SchemaProperty("OwnerSchema")]
		public Guid OwnerSchemaId { get; set; }

		[LookupProperty("OwnerSchema")]
		public virtual SysSchema OwnerSchema { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Caption")]
		public string Caption { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("ValueType")]
		public Guid ValueType { get; set; }

		[SchemaProperty("ReferenceSchema")]
		public Guid ReferenceSchemaId { get; set; }

		[LookupProperty("ReferenceSchema")]
		public virtual SysSchema ReferenceSchema { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of AttributeReferenceSchema by column AttributeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AttributeReferenceSchema">See more about the AttributeReferenceSchema model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AttributeReferenceSchema.AttributeId))]
		public virtual List<AttributeReferenceSchema> CollectionOfAttributeReferenceSchemaByAttribute { get; set; }

		/// <summary>
		/// Collection of AttributeValue by column AttributeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AttributeValue">See more about the AttributeValue model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AttributeValue.AttributeId))]
		public virtual List<AttributeValue> CollectionOfAttributeValueByAttribute { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
