#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("DayInCalendar")]
	public class DayInCalendar: BaseModel {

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

		[SchemaProperty("DayOfWeek")]
		public Guid DayOfWeekId { get; set; }

		[LookupProperty("DayOfWeek")]
		public virtual DayOfWeek DayOfWeek { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("DayType")]
		public Guid DayTypeId { get; set; }

		[LookupProperty("DayType")]
		public virtual DayType DayType { get; set; }

		[SchemaProperty("Date")]
		public DateTime Date { get; set; }

		[SchemaProperty("Calendar")]
		public Guid CalendarId { get; set; }

		[LookupProperty("Calendar")]
		public virtual Calendar Calendar { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of WorkingTimeInterval by column DayInCalendarId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WorkingTimeInterval">See more about the WorkingTimeInterval model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WorkingTimeInterval.DayInCalendarId))]
		public virtual List<WorkingTimeInterval> CollectionOfWorkingTimeIntervalByDayInCalendar { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
