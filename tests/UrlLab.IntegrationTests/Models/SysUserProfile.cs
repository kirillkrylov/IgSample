#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("SysUserProfile")]
	public class SysUserProfile: BaseModel {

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

		[SchemaProperty("DateTimeFormat")]
		public Guid DateTimeFormatId { get; set; }

		[LookupProperty("DateTimeFormat")]
		public virtual SysLanguage DateTimeFormat { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[EmailAddress(ErrorMessage = "The {0} field is not a valid e-mail address.")]
		[SchemaProperty("Email")]
		public string Email { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Username")]
		public string Username { get; set; }

		[SchemaProperty("Photo")]
		public string PhotoId { get; set; }

		[LookupProperty("Photo")]
		public virtual SysImage Photo { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[MinLength(1, ErrorMessage = "The {0} field must be a minimum of {1} character long.")]
		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("FullName")]
		public string FullName { get; set; }

		[SchemaProperty("TimeZone")]
		public Guid TimeZoneId { get; set; }

		[LookupProperty("TimeZone")]
		public virtual TimeZone TimeZone { get; set; }

		[SchemaProperty("EnablePopups")]
		public bool EnablePopups { get; set; }

		[Required(ErrorMessage = "The {0} field is required.")]
		[SchemaProperty("Language")]
		public Guid LanguageId { get; set; }

		[LookupProperty("Language")]
		public virtual SysLanguage Language { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("LastName")]
		public string LastName { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("MiddleName")]
		public string MiddleName { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("FirstName")]
		public string FirstName { get; set; }

		[SchemaProperty("DisableAdvancedVisualEffects")]
		public bool DisableAdvancedVisualEffects { get; set; }

		[SchemaProperty("NumberFormat")]
		public Guid NumberFormatId { get; set; }

		[LookupProperty("NumberFormat")]
		public virtual SysNumberFormat NumberFormat { get; set; }

		[SchemaProperty("WeekFirstDay")]
		public Guid WeekFirstDayId { get; set; }

		[LookupProperty("WeekFirstDay")]
		public virtual WeekFirstDay WeekFirstDay { get; set; }

		[SchemaProperty("UseAccessibleDesktopColor")]
		public bool UseAccessibleDesktopColor { get; set; }

		[SchemaProperty("UseDefaultBrowserScrollbarStyles")]
		public bool UseDefaultBrowserScrollbarStyles { get; set; }

		[SchemaProperty("OptimizeComponentsAccessibilityBehavior")]
		public bool OptimizeComponentsAccessibilityBehavior { get; set; }

		[SchemaProperty("Contact")]
		public Guid ContactId { get; set; }

		[LookupProperty("Contact")]
		public virtual Contact Contact { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Theme")]
		public string Theme { get; set; }

		#endregion

	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
