#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("WorkingTimeInterval")]
	public class WorkingTimeInterval: BaseModel {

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

		[SchemaProperty("DayInCalendar")]
		public Guid DayInCalendarId { get; set; }

		[LookupProperty("DayInCalendar")]
		public virtual DayInCalendar DayInCalendar { get; set; }

		[SchemaProperty("From")]
		public DateTime From { get; set; }

		[SchemaProperty("To")]
		public DateTime To { get; set; }

		[SchemaProperty("Index")]
		public int Index { get; set; }

		[SchemaProperty("DayOff")]
		public Guid DayOffId { get; set; }

		[LookupProperty("DayOff")]
		public virtual DayOff DayOff { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
