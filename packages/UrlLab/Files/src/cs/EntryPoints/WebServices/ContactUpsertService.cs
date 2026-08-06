using System;
using System.Net;
using System.ServiceModel;
using System.ServiceModel.Activation;
using System.ServiceModel.Web;
using System.Web.SessionState;
using ErrorOr;
using Microsoft.Extensions.DependencyInjection;
using Terrasoft.Web.Common;
using UrlLabApp.Application;

namespace UrlLabApp.EntryPoints.WebServices {
	/// <summary>
	/// Provides a focused REST endpoint that creates or updates a Contact identified by email.
	/// </summary>
	[ServiceContract]
	[AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
	public class ContactUpsertService : BaseService, IReadOnlySessionState {
		/// <summary>
		/// Creates a Contact when no Contact has the supplied email, or updates the single matching Contact.
		/// </summary>
		/// <param name="request">The Contact name and email used for the operation.</param>
		/// <returns>A concrete response describing the mutation outcome.</returns>
		[OperationContract]
		[WebInvoke(Method = "POST", RequestFormat = WebMessageFormat.Json,
			ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare)]
		public ContactUpsertResponse Upsert(ContactUpsertRequest request) {
			ContactUpsertRequest model = request ?? new ContactUpsertRequest();
			using (IServiceScope scope = UrlLabApp.Instance.CreateScope()) {
				IContactUpsertHandler handler = scope.ServiceProvider.GetRequiredService<IContactUpsertHandler>();
				ErrorOr<ContactUpsertResult> result = handler.Upsert(model.Name, model.Email);
				if (result.IsError) {
					Error error = result.FirstError;
					SetStatusCode(error.Type == ErrorType.Conflict ? 409 : 400);
					return new ContactUpsertResponse {
						Success = false,
						Message = error.Description
					};
				}
				return new ContactUpsertResponse {
					Success = true,
					ContactId = result.Value.ContactId,
					Created = result.Value.Created,
					Message = result.Value.Created ? "Contact created." : "Contact updated."
				};
			}
		}

		private void SetStatusCode(int statusCode) {
#if NETSTANDARD2_0
			HttpContextAccessor.GetInstance().Response.StatusCode = statusCode;
#else
			WebOperationContext context = WebOperationContext.Current;
			if (context != null) {
				context.OutgoingResponse.StatusCode = (HttpStatusCode)statusCode;
				return;
			}
			var httpContext = HttpContextAccessor?.GetInstance();
			if (httpContext != null) {
				httpContext.Response.StatusCode = statusCode;
			}
#endif
		}
	}
}
