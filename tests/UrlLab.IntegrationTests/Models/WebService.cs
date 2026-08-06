#pragma warning disable CS8618, // Non-nullable field is uninitialized.

using ATF.Repository;
using ATF.Repository.Attributes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace UrlLab.IntegrationTests.Models {
	[ExcludeFromCodeCoverage]
	[Schema("WebService")]
	public class WebService: BaseModel {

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

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Caption")]
		public string Caption { get; set; }

		[SchemaProperty("WebServiceURL")]
		public Guid WebServiceURLId { get; set; }

		[LookupProperty("WebServiceURL")]
		public virtual WebServiceURL WebServiceURL { get; set; }

		[SchemaProperty("WSDLURL")]
		public string WSDLURL { get; set; }

		[MaxLength(500, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("WSDL")]
		public string WSDL { get; set; }

		[SchemaProperty("Timeout")]
		public int Timeout { get; set; }

		[SchemaProperty("HTTPAuthType")]
		public Guid HTTPAuthTypeId { get; set; }

		[LookupProperty("HTTPAuthType")]
		public virtual HTTPAuthType HTTPAuthType { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Login")]
		public string Login { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Password")]
		public string Password { get; set; }

		[SchemaProperty("GenerateProxy")]
		public bool GenerateProxy { get; set; }

		[MaxLength(250, ErrorMessage = "The {0} field must be a maximum of {1} character long.")]
		[SchemaProperty("Namespace")]
		public string Namespace { get; set; }

		#endregion

		#region Details

		/// <summary>
		/// Collection of WebServiceURL by column WebServiceId
		/// <remarks>
		/// <see cref="global::UrlLab.IntegrationTests.Models.WebServiceURL">See more about the WebServiceURL model</see>
		/// </remarks>
		/// </summary>
		[DetailProperty(nameof(global::UrlLab.IntegrationTests.Models.WebServiceURL.WebServiceId))]
		public virtual List<WebServiceURL> CollectionOfWebServiceURLByWebService { get; set; }

		#endregion
	}
}
#pragma warning restore CS8618 // Non-nullable field is uninitialized.
