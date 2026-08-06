#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("ActivitySyncSettings")]
	public class ActivitySyncSettings: BaseModel {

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

		[SchemaProperty("MailboxSyncSettings")]
		public Guid MailboxSyncSettingsId { get; set; }

		[LookupProperty("MailboxSyncSettings")]
		public virtual MailboxSyncSettings MailboxSyncSettings { get; set; }

		[SchemaProperty("AppointmentLastSyncDate")]
		public DateTime AppointmentLastSyncDate { get; set; }

		[SchemaProperty("TaskLastSyncDate")]
		public DateTime TaskLastSyncDate { get; set; }

		[SchemaProperty("ImportTasks")]
		public bool ImportTasks { get; set; }

		[SchemaProperty("ImportTasksAll")]
		public bool ImportTasksAll { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ImportTasksFolders")]
		public string ImportTasksFolders { get; set; }

		[SchemaProperty("ImportTasksFromFolders")]
		public bool ImportTasksFromFolders { get; set; }

		[SchemaProperty("ImportActivitiesFrom")]
		public DateTime ImportActivitiesFrom { get; set; }

		[SchemaProperty("ImportAppointments")]
		public bool ImportAppointments { get; set; }

		[SchemaProperty("ImportAppointmentsAll")]
		public bool ImportAppointmentsAll { get; set; }

		[SchemaProperty("ImpAppointmentsFromCalendars")]
		public bool ImpAppointmentsFromCalendars { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ImportAppointmentsCalendars")]
		public string ImportAppointmentsCalendars { get; set; }

		[SchemaProperty("ExportActivities")]
		public bool ExportActivities { get; set; }

		[SchemaProperty("ExportActivitiesAll")]
		public bool ExportActivitiesAll { get; set; }

		[SchemaProperty("ExportActivitiesSelected")]
		public bool ExportActivitiesSelected { get; set; }

		[SchemaProperty("ExportAppointments")]
		public bool ExportAppointments { get; set; }

		[SchemaProperty("ExportTasks")]
		public bool ExportTasks { get; set; }

		[SchemaProperty("ExportActivitiesFromScheduler")]
		public bool ExportActivitiesFromScheduler { get; set; }

		[SchemaProperty("ExportActivitiesFromGroups")]
		public bool ExportActivitiesFromGroups { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ExportActivitiesGroups")]
		public string ExportActivitiesGroups { get; set; }

		[SchemaProperty("ActivitySyncPeriod")]
		public Guid ActivitySyncPeriodId { get; set; }

		[LookupProperty("ActivitySyncPeriod")]
		public virtual MailSyncPeriod ActivitySyncPeriod { get; set; }

		[SchemaProperty("ImportTranscripts")]
		public bool ImportTranscripts { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
