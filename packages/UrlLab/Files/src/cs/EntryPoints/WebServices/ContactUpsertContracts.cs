using System;
using System.Runtime.Serialization;

namespace UrlLabApp.EntryPoints.WebServices {
	[DataContract(Name = "contact-upsert-request")]
	public class ContactUpsertRequest {
		[DataMember(Name = "name")]
		public string Name { get; set; }

		[DataMember(Name = "email")]
		public string Email { get; set; }
	}

	[DataContract(Name = "contact-upsert-response")]
	public class ContactUpsertResponse {
		[DataMember(Name = "success")]
		public bool Success { get; set; }

		[DataMember(Name = "contactId", EmitDefaultValue = false)]
		public Guid? ContactId { get; set; }

		[DataMember(Name = "created")]
		public bool Created { get; set; }

		[DataMember(Name = "message")]
		public string Message { get; set; }
	}
}
