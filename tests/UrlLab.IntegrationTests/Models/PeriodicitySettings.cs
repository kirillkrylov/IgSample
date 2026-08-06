#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("PeriodicitySettings")]
	public class PeriodicitySettings: BaseModel {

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

		[SchemaProperty("IsDaily")]
		public bool IsDaily { get; set; }

		[SchemaProperty("DailyPeriod")]
		public int DailyPeriod { get; set; }

		[SchemaProperty("IsWeekly")]
		public bool IsWeekly { get; set; }

		[SchemaProperty("DayOfWeek")]
		public int DayOfWeek { get; set; }

		[SchemaProperty("IsMonthly")]
		public bool IsMonthly { get; set; }

		[SchemaProperty("IsMonthlyCustom")]
		public bool IsMonthlyCustom { get; set; }

		[SchemaProperty("DayOfMonth")]
		public int DayOfMonth { get; set; }

		[SchemaProperty("IsMonthlyLastDay")]
		public bool IsMonthlyLastDay { get; set; }

		[SchemaProperty("IsOnce")]
		public bool IsOnce { get; set; }

		[SchemaProperty("OnceAt")]
		public DateTime OnceAt { get; set; }

		[SchemaProperty("IsCustom")]
		public bool IsCustom { get; set; }

		[SchemaProperty("CustomPeriod")]
		public int CustomPeriod { get; set; }

		[SchemaProperty("CustomPeriodType")]
		public int CustomPeriodType { get; set; }

		[SchemaProperty("CustomFrom")]
		public DateTime CustomFrom { get; set; }

		[SchemaProperty("CustomTill")]
		public DateTime CustomTill { get; set; }

		[SchemaProperty("SchedulerStart")]
		public DateTime SchedulerStart { get; set; }

		[SchemaProperty("SchedulerFinish")]
		public DateTime SchedulerFinish { get; set; }

		[SchemaProperty("IsSchedulerEndless")]
		public bool IsSchedulerEndless { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
