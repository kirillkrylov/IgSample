#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("Period")]
	public class Period: BaseModel {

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

		[SchemaProperty("StartDate")]
		public DateTime StartDate { get; set; }

		[SchemaProperty("DueDate")]
		public DateTime DueDate { get; set; }

		[SchemaProperty("PeriodType")]
		public Guid PeriodTypeId { get; set; }

		[LookupProperty("PeriodType")]
		public virtual PeriodType PeriodType { get; set; }

		[SchemaProperty("Year")]
		public Guid YearId { get; set; }

		[LookupProperty("Year")]
		public virtual Period Year { get; set; }

		[SchemaProperty("Quarter")]
		public Guid QuarterId { get; set; }

		[LookupProperty("Quarter")]
		public virtual Period Quarter { get; set; }

		[SchemaProperty("Parent")]
		public Guid ParentId { get; set; }

		[LookupProperty("Parent")]
		public virtual Period Parent { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of Period by column ParentId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Period">See more about the Period model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Period.ParentId))]
		public virtual List<Period> CollectionOfPeriodByParent { get; set; }

		/// <summary>
		/// Collection of Period by column QuarterId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Period">See more about the Period model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Period.QuarterId))]
		public virtual List<Period> CollectionOfPeriodByQuarter { get; set; }

		/// <summary>
		/// Collection of Period by column YearId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Period">See more about the Period model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Period.YearId))]
		public virtual List<Period> CollectionOfPeriodByYear { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
