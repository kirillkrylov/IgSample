#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("Employee")]
	public class Employee: BaseModel {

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
		[SchemaProperty("Contact")]
		public Guid ContactId { get; set; }

		[LookupProperty("Contact")]
		public virtual Contact Contact { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[SchemaProperty("OrgStructureUnit")]
		public Guid OrgStructureUnitId { get; set; }

		[LookupProperty("OrgStructureUnit")]
		public virtual OrgStructureUnit OrgStructureUnit { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Notes")]
		public string Notes { get; set; }

		[SchemaProperty("Job")]
		public Guid JobId { get; set; }

		[LookupProperty("Job")]
		public virtual EmployeeJob Job { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("FullJobTitle")]
		public string FullJobTitle { get; set; }

		[SchemaProperty("Owner")]
		public Guid OwnerId { get; set; }

		[LookupProperty("Owner")]
		public virtual Contact Owner { get; set; }

		[SchemaProperty("CareerStartDate")]
		public DateTime CareerStartDate { get; set; }

		[SchemaProperty("CareerDueDate")]
		public DateTime CareerDueDate { get; set; }

		[SchemaProperty("ProbationDueDate")]
		public DateTime ProbationDueDate { get; set; }

		[SchemaProperty("ReasonForDismissal")]
		public Guid ReasonForDismissalId { get; set; }

		[LookupProperty("ReasonForDismissal")]
		public virtual ReasonForLeaving ReasonForDismissal { get; set; }

		[SchemaProperty("Account")]
		public Guid AccountId { get; set; }

		[LookupProperty("Account")]
		public virtual Account Account { get; set; }

		[SchemaProperty("Manager")]
		public Guid ManagerId { get; set; }

		[LookupProperty("Manager")]
		public virtual Employee Manager { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of Employee by column ManagerId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Employee">See more about the Employee model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Employee.ManagerId))]
		public virtual List<Employee> CollectionOfEmployeeByManager { get; set; }

		/// <summary>
		/// Collection of EmployeeCareer by column EmployeeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmployeeCareer">See more about the EmployeeCareer model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmployeeCareer.EmployeeId))]
		public virtual List<EmployeeCareer> CollectionOfEmployeeCareerByEmployee { get; set; }

		/// <summary>
		/// Collection of EmployeeFile by column EmployeeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmployeeFile">See more about the EmployeeFile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmployeeFile.EmployeeId))]
		public virtual List<EmployeeFile> CollectionOfEmployeeFileByEmployee { get; set; }

		/// <summary>
		/// Collection of EmployeeInFolder by column EmployeeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmployeeInFolder">See more about the EmployeeInFolder model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmployeeInFolder.EmployeeId))]
		public virtual List<EmployeeInFolder> CollectionOfEmployeeInFolderByEmployee { get; set; }

		/// <summary>
		/// Collection of EmployeeInTag by column EntityId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.EmployeeInTag">See more about the EmployeeInTag model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.EmployeeInTag.EntityId))]
		public virtual List<EmployeeInTag> CollectionOfEmployeeInTagByEntity { get; set; }

		/// <summary>
		/// Collection of OrgStructureUnit by column HeadId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.OrgStructureUnit">See more about the OrgStructureUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.OrgStructureUnit.HeadId))]
		public virtual List<OrgStructureUnit> CollectionOfOrgStructureUnitByHead { get; set; }

		/// <summary>
		/// Collection of Salary by column EmployeeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Salary">See more about the Salary model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Salary.EmployeeId))]
		public virtual List<Salary> CollectionOfSalaryByEmployee { get; set; }

		/// <summary>
		/// Collection of VwEmployeesHierarchy by column EmployeeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwEmployeesHierarchy">See more about the VwEmployeesHierarchy model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwEmployeesHierarchy.EmployeeId))]
		public virtual List<VwEmployeesHierarchy> CollectionOfVwEmployeesHierarchyByEmployee { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
