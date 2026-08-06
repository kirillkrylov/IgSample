#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("BaseProductEntry")]
	public class BaseProductEntry: BaseModel {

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

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Notes")]
		public string Notes { get; set; }

		[SchemaProperty("Product")]
		public Guid ProductId { get; set; }

		[LookupProperty("Product")]
		public virtual Product Product { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("CustomProduct")]
		public string CustomProduct { get; set; }

		[SchemaProperty("DeliveryDate")]
		public DateTime DeliveryDate { get; set; }

		[SchemaProperty("Quantity")]
		public decimal Quantity { get; set; }

		[SchemaProperty("Unit")]
		public Guid UnitId { get; set; }

		[LookupProperty("Unit")]
		public virtual Unit Unit { get; set; }

		[SchemaProperty("PrimaryPrice")]
		public decimal PrimaryPrice { get; set; }

		[SchemaProperty("Price")]
		public decimal Price { get; set; }

		[SchemaProperty("PrimaryAmount")]
		public decimal PrimaryAmount { get; set; }

		[SchemaProperty("Amount")]
		public decimal Amount { get; set; }

		[SchemaProperty("PrimaryDiscountAmount")]
		public decimal PrimaryDiscountAmount { get; set; }

		[SchemaProperty("DiscountAmount")]
		public decimal DiscountAmount { get; set; }

		[SchemaProperty("DiscountPercent")]
		public decimal DiscountPercent { get; set; }

		[SchemaProperty("Tax")]
		public Guid TaxId { get; set; }

		[LookupProperty("Tax")]
		public virtual Tax Tax { get; set; }

		[SchemaProperty("PrimaryTaxAmount")]
		public decimal PrimaryTaxAmount { get; set; }

		[SchemaProperty("TaxAmount")]
		public decimal TaxAmount { get; set; }

		[SchemaProperty("PrimaryTotalAmount")]
		public decimal PrimaryTotalAmount { get; set; }

		[SchemaProperty("TotalAmount")]
		public decimal TotalAmount { get; set; }

		[SchemaProperty("DiscountTax")]
		public decimal DiscountTax { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[SchemaProperty("BaseQuantity")]
		public decimal BaseQuantity { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
