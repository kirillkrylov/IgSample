using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using ATF.Repository;
using Allure.NUnit;
using Allure.NUnit.Attributes;
using FluentAssertions;
using NUnit.Framework;
using UrlLab.IntegrationTests.Infrastructure;
using UrlLab.IntegrationTests.Models;
using UrlLabApp.EntryPoints.WebServices;

namespace UrlLab.IntegrationTests;

[TestFixture]
[AllureNUnit]
public class ContactUpsertIntegrationTests : CreatioIntegrationFixture {
	[Test]
	[Description("The Contact UPSERT service creates one persisted Contact for a new email")]
	[AllureName("Contact UPSERT creates a Contact")]
	[AllureDescription("Verifies the endpoint creates exactly one Contact for a previously unused email.")]
	public void Upsert_WhenEmailIsNew_CreatesOnePersistedContact() {
		// Arrange
		ContactUpsertRequest request = NewRequest("Created by integration test");
		IReadOnlyList<Contact> contactsBefore = FindContacts(request.Email);

		// Act
		ContactUpsertResponse response = Post(request);
		IReadOnlyList<Contact> contactsAfter = FindContacts(request.Email);

		// Assert
		AssertNoContactsExist(contactsBefore);
		AssertContactWasCreated(response);
		AssertSingleContact(contactsAfter, request.Name);
	}

	[Test]
	[Description("The Contact UPSERT service updates the persisted Contact for a repeated email")]
	[AllureName("Contact UPSERT updates an existing Contact")]
	[AllureDescription("Creates a disposable Contact, then verifies a second request changes its persisted name.")]
	public void Upsert_WhenEmailAlreadyExists_UpdatesPersistedContact() {
		// Arrange
		ContactUpsertRequest createRequest = NewRequest("Created by integration test");
		Post(createRequest);
		ContactUpsertRequest updateRequest = new ContactUpsertRequest { Name = "Updated by integration test", Email = createRequest.Email };

		// Act
		ContactUpsertResponse response = Post(updateRequest);
		IReadOnlyList<Contact> contactsAfter = FindContacts(updateRequest.Email);

		// Assert
		AssertContactWasUpdated(response);
		AssertSingleContact(contactsAfter, updateRequest.Name);
	}

	[Test]
	[Description("The Contact UPSERT service does not insert a duplicate Contact for a repeated email")]
	[AllureName("Contact UPSERT prevents duplicate Contacts")]
	[AllureDescription("Posts the same email twice and verifies that the persisted Contact count remains one.")]
	public void Upsert_WhenEmailIsRepeated_DoesNotInsertDuplicateContact() {
		// Arrange
		ContactUpsertRequest request = NewRequest("Created by integration test");
		Post(request);

		// Act
		Post(new ContactUpsertRequest { Name = "Updated by integration test", Email = request.Email });
		IReadOnlyList<Contact> contactsAfter = FindContacts(request.Email);

		// Assert
		AssertNoDuplicateWasCreated(contactsAfter);
	}

	[AllureStep("Call the Contact UPSERT endpoint")]
	private ContactUpsertResponse Post(ContactUpsertRequest request) {
		string json = CreatioClient.ExecutePostRequest(
			Settings.EndpointUrl("ContactUpsertService/Upsert"),
			JsonSerializer.Serialize(request, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }));
		if (!json.TrimStart().StartsWith("{")) {
			throw new InvalidOperationException($"Contact UPSERT returned non-JSON: {json}");
		}
		return JsonSerializer.Deserialize<ContactUpsertResponse>(json,
			new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
	}

	[AllureStep("Read persisted Contacts by email")]
	private IReadOnlyList<Contact> FindContacts(string email) => AppDataContextFactory.GetAppDataContext(DataProvider).Models<Contact>()
		.Where(contact => contact.Email == email)
		.ToList();

	private static void AssertNoContactsExist(IReadOnlyList<Contact> contacts) =>
		contacts.Should().BeEmpty(because: "the disposable email must not exist before the scenario starts");

	[AllureStep("Assert Contact was created")]
	private static void AssertContactWasCreated(ContactUpsertResponse response) =>
		response.Created.Should().BeTrue(because: "the disposable email did not exist before the call");

	[AllureStep("Assert Contact was updated")]
	private static void AssertContactWasUpdated(ContactUpsertResponse response) =>
		response.Created.Should().BeFalse(because: "the email already belongs to the Contact created in the arrange step");

	private static void AssertSingleContact(IReadOnlyList<Contact> contacts, string expectedName) {
		contacts.Should().ContainSingle(because: "the endpoint must persist one Contact");
		contacts[0].Name.Should().Be(expectedName, because: "the persisted Contact must contain the expected name");
	}

	private static void AssertNoDuplicateWasCreated(IReadOnlyList<Contact> contacts) =>
		contacts.Should().ContainSingle(because: "repeating an email must update the existing Contact instead of inserting another");

	private static ContactUpsertRequest NewRequest(string name) => new ContactUpsertRequest {
		Name = name,
		Email = $"url-lab-{Guid.NewGuid():N}@example.test"
	};
}
