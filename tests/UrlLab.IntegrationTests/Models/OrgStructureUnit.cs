#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("OrgStructureUnit")]
	public class OrgStructureUnit: BaseModel {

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
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[SchemaProperty("Head")]
		public Guid HeadId { get; set; }

		[LookupProperty("Head")]
		public virtual Employee Head { get; set; }

		[SchemaProperty("Parent")]
		public Guid ParentId { get; set; }

		[LookupProperty("Parent")]
		public virtual OrgStructureUnit Parent { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("FullName")]
		public string FullName { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of Employee by column OrgStructureUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Employee">See more about the Employee model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Employee.OrgStructureUnitId))]
		public virtual List<Employee> CollectionOfEmployeeByOrgStructureUnit { get; set; }

		/// <summary>
		/// Collection of EmployeeCareer by column OrgStructureUnitId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmployeeCareer">See more about the EmployeeCareer model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmployeeCareer.OrgStructureUnitId))]
		public virtual List<EmployeeCareer> CollectionOfEmployeeCareerByOrgStructureUnit { get; set; }

		/// <summary>
		/// Collection of OrgStructureUnit by column ParentId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OrgStructureUnit">See more about the OrgStructureUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OrgStructureUnit.ParentId))]
		public virtual List<OrgStructureUnit> CollectionOfOrgStructureUnitByParent { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
