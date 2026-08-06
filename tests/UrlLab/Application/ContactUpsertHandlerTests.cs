using System;
using System.Collections.Generic;
using FluentAssertions;
using NUnit.Framework;
using Terrasoft.Configuration.Tests;
using UrlLabApp.Application;

namespace UrlLab.Tests.Application {
	[TestFixture(Category = "UnitTests")]
	[MockSettings(RequireMock.All)]
	public class ContactUpsertHandlerTests : BaseComposableAppTestFixture {
		protected override void SetUp() {
			base.SetUp();
			MockEntitySchemaWithColumns("Contact", new Dictionary<string, string> {
				{ "Id", DataValueType.Guid.ToString() },
				{ "Name", DataValueType.Text.ToString() },
				{ "Email", DataValueType.EmailText.ToString() }
			});
		}
		[Test]
		[Description("Contact UPSERT rejects a request without a name before accessing Creatio data")]
		public void Upsert_WhenNameIsMissing_ReturnsValidationError() {
			// Arrange
			var sut = new ContactUpsertHandler(() => UserConnection);

			// Act
			var result = sut.Upsert(" ", "contact@example.test");

			// Assert
			result.IsError.Should().BeTrue(because: "a Contact name is required by the endpoint contract");
			result.FirstError.Code.Should().Be("Contact.Upsert.Required",
				because: "clients need a stable validation error code");
		}

		[Test]
		[Description("Contact UPSERT rejects a request without an email before accessing Creatio data")]
		public void Upsert_WhenEmailIsMissing_ReturnsValidationError() {
			// Arrange
			var sut = new ContactUpsertHandler(() => UserConnection);

			// Act
			var result = sut.Upsert("URL Lab", " ");

			// Assert
			result.IsError.Should().BeTrue(because: "email is the configured match key");
			result.FirstError.Code.Should().Be("Contact.Upsert.Required",
				because: "missing input is reported consistently");
		}

		[Test]
		[Description("Contact UPSERT rejects duplicate Contact matches for the email")]
		public void Upsert_WhenEmailMatchesMultipleContacts_ReturnsConflict() {
			// Arrange
			const string email = "duplicate@example.test";
			SetUpTestData("Contact",
				new Dictionary<string, object> { { "Id", Guid.NewGuid() }, { "Name", "One" }, { "Email", email } },
				new Dictionary<string, object> { { "Id", Guid.NewGuid() }, { "Name", "Two" }, { "Email", email } });
			var sut = new ContactUpsertHandler(() => UserConnection);

			// Act
			var result = sut.Upsert("URL Lab", email);

			// Assert
			result.IsError.Should().BeTrue(because: "multiple matches are unsafe to update");
			result.FirstError.Code.Should().Be("Contact.Upsert.EmailDuplicate",
				because: "the caller must resolve duplicate Contacts first");
		}

		[Test]
		[Description("Contact UPSERT updates the single Contact that has the requested email")]
		public void Upsert_WhenEmailHasOneMatch_UpdatesContact() {
			// Arrange
			Guid contactId = Guid.NewGuid();
			SetUpTestData("Contact",
				new Dictionary<string, object> {
					{ "Id", contactId }, { "Name", "Before" }, { "Email", "update@example.test" }
				});
			var sut = new ContactUpsertHandler(() => UserConnection);

			// Act
			var result = sut.Upsert("After", "update@example.test");

			// Assert
			result.IsError.Should().BeFalse(because: "one matching Contact is safe to update");
			result.Value.Created.Should().BeFalse(because: "the handler reused the matching Contact");
			result.Value.ContactId.Should().Be(contactId, because: "the original Contact is updated");
		}

}
}
