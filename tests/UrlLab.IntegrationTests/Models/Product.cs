#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("Product")]
	public class Product: BaseModel {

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

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Code")]
		public string Code { get; set; }

		[SchemaProperty("Unit")]
		public Guid UnitId { get; set; }

		[LookupProperty("Unit")]
		public virtual Unit Unit { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("Currency")]
		public Guid CurrencyId { get; set; }

		[LookupProperty("Currency")]
		public virtual Currency Currency { get; set; }

		[SchemaProperty("Price")]
		public decimal Price { get; set; }

		[SchemaProperty("Tax")]
		public Guid TaxId { get; set; }

		[LookupProperty("Tax")]
		public virtual Tax Tax { get; set; }

		[SchemaProperty("URL")]
		public string URL { get; set; }

		[SchemaProperty("Type")]
		public Guid TypeId { get; set; }

		[LookupProperty("Type")]
		public virtual ProductType Type { get; set; }

		[SchemaProperty("Active")]
		public bool Active { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("Owner")]
		public Guid OwnerId { get; set; }

		[LookupProperty("Owner")]
		public virtual Contact Owner { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Description")]
		public string Description { get; set; }

		[SchemaProperty("ProductSource")]
		public Guid ProductSourceId { get; set; }

		[LookupProperty("ProductSource")]
		public virtual ProductSource ProductSource { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Notes")]
		public string Notes { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of BaseProductEntry by column ProductId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseProductEntry">See more about the BaseProductEntry model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseProductEntry.ProductId))]
		public virtual List<BaseProductEntry> CollectionOfBaseProductEntryByProduct { get; set; }

		/// <summary>
		/// Collection of BaseProductInterest by column ProductId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseProductInterest">See more about the BaseProductInterest model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseProductInterest.ProductId))]
		public virtual List<BaseProductInterest> CollectionOfBaseProductInterestByProduct { get; set; }

		/// <summary>
		/// Collection of ContactsProductInterest by column ProductId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactsProductInterest">See more about the ContactsProductInterest model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactsProductInterest.ProductId))]
		public virtual List<ContactsProductInterest> CollectionOfContactsProductInterestByProduct { get; set; }

		/// <summary>
		/// Collection of ProductEntry by column CrossSalesOferringId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ProductEntry">See more about the ProductEntry model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ProductEntry.CrossSalesOferringId))]
		public virtual List<ProductEntry> CollectionOfProductEntryByCrossSalesOferring { get; set; }

		/// <summary>
		/// Collection of ProductEntry by column ProductId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ProductEntry">See more about the ProductEntry model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ProductEntry.ProductId))]
		public virtual List<ProductEntry> CollectionOfProductEntryByProduct { get; set; }

		/// <summary>
		/// Collection of ProductFile by column ProductId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ProductFile">See more about the ProductFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ProductFile.ProductId))]
		public virtual List<ProductFile> CollectionOfProductFileByProduct { get; set; }

		/// <summary>
		/// Collection of ProductInFolder by column ProductId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ProductInFolder">See more about the ProductInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ProductInFolder.ProductId))]
		public virtual List<ProductInFolder> CollectionOfProductInFolderByProduct { get; set; }

		/// <summary>
		/// Collection of ProductInTag by column EntityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ProductInTag">See more about the ProductInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ProductInTag.EntityId))]
		public virtual List<ProductInTag> CollectionOfProductInTagByEntity { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
