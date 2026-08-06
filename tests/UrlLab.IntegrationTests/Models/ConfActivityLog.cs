#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("ConfActivityLog")]
	public class ConfActivityLog: BaseModel {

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

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Name")]
		public string Name { get; set; }

		[SchemaProperty("Parent")]
		public Guid ParentId { get; set; }

		[LookupProperty("Parent")]
		public virtual ConfActivityLog Parent { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Element")]
		public string Element { get; set; }

		[SchemaProperty("Status")]
		public Guid StatusId { get; set; }

		[LookupProperty("Status")]
		public virtual ConfActivityStatus Status { get; set; }

		[SchemaProperty("Type")]
		public Guid TypeId { get; set; }

		[LookupProperty("Type")]
		public virtual ConfElementType Type { get; set; }

		[MaxLength(50, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Number")]
		public string Number { get; set; }

		[SchemaProperty("Operation")]
		public Guid OperationId { get; set; }

		[LookupProperty("Operation")]
		public virtual ConfOperation Operation { get; set; }

		[SchemaProperty("Description")]
		public string Description { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("ApplicationCode")]
		public string ApplicationCode { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("PackageName")]
		public string PackageName { get; set; }

		[SchemaProperty("DurationInSeconds")]
		public decimal DurationInSeconds { get; set; }

		[SchemaProperty("ElementUId")]
		public Guid ElementUId { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of ConfActivityLog by column ParentId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.ConfActivityLog">See more about the ConfActivityLog model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.ConfActivityLog.ParentId))]
		public virtual List<ConfActivityLog> CollectionOfConfActivityLogByParent { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
