#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("AddressType")]
	public class AddressType: BaseModel {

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

		[SchemaProperty("ForContact")]
		public bool ForContact { get; set; }

		[SchemaProperty("ForAccount")]
		public bool ForAccount { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of AccountAddress by column AddressTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountAddress">See more about the AccountAddress model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountAddress.AddressTypeId))]
		public virtual List<AccountAddress> CollectionOfAccountAddressByAddressType { get; set; }

		/// <summary>
		/// Collection of Account by column AddressTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Account">See more about the Account model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Account.AddressTypeId))]
		public virtual List<Account> CollectionOfAccountByAddressType { get; set; }

		/// <summary>
		/// Collection of BaseAddress by column AddressTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.BaseAddress">See more about the BaseAddress model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.BaseAddress.AddressTypeId))]
		public virtual List<BaseAddress> CollectionOfBaseAddressByAddressType { get; set; }

		/// <summary>
		/// Collection of ContactAddress by column AddressTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ContactAddress">See more about the ContactAddress model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ContactAddress.AddressTypeId))]
		public virtual List<ContactAddress> CollectionOfContactAddressByAddressType { get; set; }

		/// <summary>
		/// Collection of Contact by column AddressTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Contact">See more about the Contact model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Contact.AddressTypeId))]
		public virtual List<Contact> CollectionOfContactByAddressType { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
