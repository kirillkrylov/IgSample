#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("DayType")]
	public class DayType: BaseModel {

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

		[SchemaProperty("Color")]
		public string Color { get; set; }

		[SchemaProperty("IsWeekend")]
		public bool IsWeekend { get; set; }

		[SchemaProperty("NonWorking")]
		public bool NonWorking { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of DayInCalendar by column DayTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DayInCalendar">See more about the DayInCalendar model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DayInCalendar.DayTypeId))]
		public virtual List<DayInCalendar> CollectionOfDayInCalendarByDayType { get; set; }

		/// <summary>
		/// Collection of DayOff by column DayTypeId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DayOff">See more about the DayOff model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DayOff.DayTypeId))]
		public virtual List<DayOff> CollectionOfDayOffByDayType { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
