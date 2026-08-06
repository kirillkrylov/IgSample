using System;
using System.Collections.Generic;
using ErrorOr;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using NUnit.Framework;
using Terrasoft.Core.ServiceModelContract;
using Terrasoft.Web.Http.Abstractions;
using UrlLabApp.Application;
using UrlLabApp.EntryPoints.WebServices;
using App = UrlLabApp.UrlLabApp;

namespace UrlLab.Tests.EntryPoints.WebServices {
	[TestFixture(Category = "UnitTests")]
	public class ContactUpsertServiceTests : BaseComposableAppTestFixture {
		private IContactUpsertHandler _handler;
		private HttpResponse _response;
		private ContactUpsertService _sut;

		protected override void SetUp() {
			base.SetUp();
			_handler = Substitute.For<IContactUpsertHandler>();
			App.InjectedServices = new List<Func<IServiceCollection, IServiceCollection>> {
				services => services.AddSingleton(_handler)
			};
			App.Instance.Reset();
			HttpContext context = Substitute.For<HttpContext>();
			_response = Substitute.For<HttpResponse>();
			context.Response.Returns(_response);
			_sut = new ContactUpsertService {
				HttpContextAccessor = CustomSetupHttpContextAccessor(context, UserConnection)
			};
		}

		protected override void TearDown() {
			App.InjectedServices = null;
			App.Instance.Reset();
			base.TearDown();
		}

		[Test]
		[Description("Contact UPSERT maps a successful handler result to a created response")]
		public void Upsert_WhenHandlerCreatesContact_ReturnsCreatedResponse() {
			// Arrange
			Guid contactId = Guid.NewGuid();
			_handler.Upsert("URL Lab", "contact@example.test")
				.Returns(new ContactUpsertResult(contactId, true));

			// Act
			ContactUpsertResponse result = _sut.Upsert(new ContactUpsertRequest {
				Name = "URL Lab",
				Email = "contact@example.test"
			});

			// Assert
			result.Success.Should().BeTrue(because: "the handler completed without an error");
			result.ContactId.Should().Be(contactId, because: "the client needs the affected Contact identifier");
			result.Created.Should().BeTrue(because: "the handler reported an insert");
			result.Message.Should().Be("Contact created.", because: "the response distinguishes insert from update");
		}

		[Test]
		[Description("Contact UPSERT maps handler validation errors to an HTTP bad request response")]
		public void Upsert_WhenHandlerReturnsValidationError_ReturnsBadRequest() {
			// Arrange
			_handler.Upsert(Arg.Any<string>(), Arg.Any<string>())
				.Returns(Error.Validation("Contact.Upsert.Required", "Name and email are required."));

			// Act
			ContactUpsertResponse result = _sut.Upsert(new ContactUpsertRequest());

			// Assert
			result.Success.Should().BeFalse(because: "validation failures do not mutate Contacts");
			result.Message.Should().Be("Name and email are required.", because: "the safe handler message is returned");
			_response.StatusCode.Should().Be(400, because: "missing request data is a client error");
		}

		[Test]
		[Description("Contact UPSERT maps duplicate-match errors to an HTTP conflict response")]
		public void Upsert_WhenHandlerReturnsConflict_ReturnsConflict() {
			// Arrange
			_handler.Upsert(Arg.Any<string>(), Arg.Any<string>())
				.Returns(Error.Conflict("Contact.Upsert.EmailDuplicate", "Duplicate email."));

			// Act
			ContactUpsertResponse result = _sut.Upsert(new ContactUpsertRequest {
				Name = "URL Lab",
				Email = "duplicate@example.test"
			});

			// Assert
			result.Success.Should().BeFalse(because: "ambiguous email matches must not be mutated");
			result.Message.Should().Be("Duplicate email.", because: "the handler explains the conflict");
			_response.StatusCode.Should().Be(409, because: "duplicate match selection is a conflict");
		}
	}
}
