#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysEntitySchemaRecOprRightLvl")]
	public class SysEntitySchemaRecOprRightLvl: BaseModel {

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

		[SchemaProperty("Value")]
		public int Value { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of SysEntitySchemaRecordDefRight by column RightLevelId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntitySchemaRecordDefRight">See more about the SysEntitySchemaRecordDefRight model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntitySchemaRecordDefRight.RightLevelId))]
		public virtual List<SysEntitySchemaRecordDefRight> CollectionOfSysEntitySchemaRecordDefRightByRightLevel { get; set; }

		/// <summary>
		/// Collection of SysEntitySchemaRecordRight by column Column4Id
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysEntitySchemaRecordRight">See more about the SysEntitySchemaRecordRight model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysEntitySchemaRecordRight.Column4Id))]
		public virtual List<SysEntitySchemaRecordRight> CollectionOfSysEntitySchemaRecordRightByColumn4 { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
