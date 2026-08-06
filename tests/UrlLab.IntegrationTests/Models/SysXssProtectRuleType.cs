#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysXssProtectRuleType")]
	public class SysXssProtectRuleType: BaseModel {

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

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of SysXssProtectionRule by column RuleTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysXssProtectionRule">See more about the SysXssProtectionRule model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysXssProtectionRule.RuleTypeId))]
		public virtual List<SysXssProtectionRule> CollectionOfSysXssProtectionRuleByRuleType { get; set; }

		/// <summary>
		/// Collection of SysXssProtectRuleViolation by column ViolatedRuleTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysXssProtectRuleViolation">See more about the SysXssProtectRuleViolation model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysXssProtectRuleViolation.ViolatedRuleTypeId))]
		public virtual List<SysXssProtectRuleViolation> CollectionOfSysXssProtectRuleViolationByViolatedRuleType { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
