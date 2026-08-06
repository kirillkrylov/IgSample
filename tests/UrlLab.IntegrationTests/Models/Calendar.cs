#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("Calendar")]
	public class Calendar: BaseModel {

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

		[SchemaProperty("Parent")]
		public Guid ParentId { get; set; }

		[LookupProperty("Parent")]
		public virtual Calendar Parent { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("TimeZone")]
		public Guid TimeZoneId { get; set; }

		[LookupProperty("TimeZone")]
		public virtual TimeZone TimeZone { get; set; }

		[SchemaProperty("Depth")]
		public int Depth { get; set; }

		[SchemaProperty("AroundClock")]
		public bool AroundClock { get; set; }

		[SchemaProperty("WithoutDayOff")]
		public bool WithoutDayOff { get; set; }

		[SchemaProperty("User")]
		public Guid UserId { get; set; }

		[LookupProperty("User")]
		public virtual SysAdminUnit User { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of Calendar by column ParentId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Calendar">See more about the Calendar model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Calendar.ParentId))]
		public virtual List<Calendar> CollectionOfCalendarByParent { get; set; }

		/// <summary>
		/// Collection of DayInCalendar by column CalendarId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DayInCalendar">See more about the DayInCalendar model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DayInCalendar.CalendarId))]
		public virtual List<DayInCalendar> CollectionOfDayInCalendarByCalendar { get; set; }

		/// <summary>
		/// Collection of DayOff by column CalendarId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.DayOff">See more about the DayOff model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.DayOff.CalendarId))]
		public virtual List<DayOff> CollectionOfDayOffByCalendar { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
