#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("TimeZone")]
	public class TimeZone: BaseModel {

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

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Code")]
		public string Code { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Offset")]
		public string Offset { get; set; }

		[SchemaProperty("ProcessListeners")]
		public int ProcessListeners { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("CodeAmerican")]
		public string CodeAmerican { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of Activity by column TimeZoneId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Activity">See more about the Activity model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Activity.TimeZoneId))]
		public virtual List<Activity> CollectionOfActivityByTimeZone { get; set; }

		/// <summary>
		/// Collection of Calendar by column TimeZoneId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Calendar">See more about the Calendar model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Calendar.TimeZoneId))]
		public virtual List<Calendar> CollectionOfCalendarByTimeZone { get; set; }

		/// <summary>
		/// Collection of City by column TimeZoneId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.City">See more about the City model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.City.TimeZoneId))]
		public virtual List<City> CollectionOfCityByTimeZone { get; set; }

		/// <summary>
		/// Collection of Country by column TimeZoneId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Country">See more about the Country model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Country.TimeZoneId))]
		public virtual List<Country> CollectionOfCountryByTimeZone { get; set; }

		/// <summary>
		/// Collection of Region by column TimeZoneId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.Region">See more about the Region model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.Region.TimeZoneId))]
		public virtual List<Region> CollectionOfRegionByTimeZone { get; set; }

		/// <summary>
		/// Collection of SysUserProfile by column TimeZoneId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.SysUserProfile">See more about the SysUserProfile model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.SysUserProfile.TimeZoneId))]
		public virtual List<SysUserProfile> CollectionOfSysUserProfileByTimeZone { get; set; }

		/// <summary>
		/// Collection of VwSysAdminUnit by column TimeZoneId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwSysAdminUnit">See more about the VwSysAdminUnit model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwSysAdminUnit.TimeZoneId))]
		public virtual List<VwSysAdminUnit> CollectionOfVwSysAdminUnitByTimeZone { get; set; }

		/// <summary>
		/// Collection of VwTechnicalUser by column TimeZoneId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.VwTechnicalUser">See more about the VwTechnicalUser model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.VwTechnicalUser.TimeZoneId))]
		public virtual List<VwTechnicalUser> CollectionOfVwTechnicalUserByTimeZone { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
