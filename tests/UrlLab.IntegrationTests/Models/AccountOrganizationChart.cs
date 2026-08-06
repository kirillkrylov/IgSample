#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("AccountOrganizationChart")]
	public class AccountOrganizationChart: BaseModel {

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

		[SchemaProperty("Account")]
		public Guid AccountId { get; set; }

		[LookupProperty("Account")]
		public virtual Account Account { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("CustomDepartmentName")]
		public string CustomDepartmentName { get; set; }

		[SchemaProperty("Department")]
		public Guid DepartmentId { get; set; }

		[LookupProperty("Department")]
		public virtual Department Department { get; set; }

		[SchemaProperty("Manager")]
		public Guid ManagerId { get; set; }

		[LookupProperty("Manager")]
		public virtual Contact Manager { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Description")]
		public string Description { get; set; }

		[SchemaProperty("Parent")]
		public Guid ParentId { get; set; }

		[LookupProperty("Parent")]
		public virtual AccountOrganizationChart Parent { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of AccountOrganizationChart by column ParentId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.AccountOrganizationChart">See more about the AccountOrganizationChart model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.AccountOrganizationChart.ParentId))]
		public virtual List<AccountOrganizationChart> CollectionOfAccountOrganizationChartByParent { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
