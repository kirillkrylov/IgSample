using System;
using System.Linq;
using ErrorOr;
using Terrasoft.Core;
using Terrasoft.Core.DB;
using Terrasoft.Core.Entities;

namespace UrlLabApp.Application {
	/// <summary>
	/// Performs the Contact email-based UPSERT used by the REST entry point.
	/// </summary>
	internal interface IContactUpsertHandler {
		ErrorOr<ContactUpsertResult> Upsert(string name, string email);
	}

	internal sealed class ContactUpsertHandler : IContactUpsertHandler {
		private readonly Func<UserConnection> _userConnectionAccessor;

		public ContactUpsertHandler(Func<UserConnection> userConnectionAccessor) {
			_userConnectionAccessor = userConnectionAccessor;
		}

		public ErrorOr<ContactUpsertResult> Upsert(string name, string email) {
			string normalizedName = name == null ? string.Empty : name.Trim();
			string normalizedEmail = email == null ? string.Empty : email.Trim();
			if (string.IsNullOrWhiteSpace(normalizedName) || string.IsNullOrWhiteSpace(normalizedEmail)) {
				return Error.Validation("Contact.Upsert.Required", "Name and email are required.");
			}

			UserConnection userConnection = _userConnectionAccessor();
			EntitySchemaQuery query = new EntitySchemaQuery(userConnection.EntitySchemaManager, "Contact");
			query.AddColumn("Id");
			query.AddColumn("Name");
			query.AddColumn("Email");
			query.Filters.Add(query.CreateFilterWithParameters(
				FilterComparisonType.Equal, "Email", normalizedEmail));
			EntityCollection contacts = query.GetEntityCollection(userConnection);
			if (contacts.Count > 1) {
				return Error.Conflict("Contact.Upsert.EmailDuplicate",
					"More than one Contact has this email. Resolve the duplicate records before retrying.");
			}

			bool created = contacts.Count == 0;
			if (!created) {
				Guid contactId = contacts.Single().PrimaryColumnValue;
				new Update(userConnection, "Contact")
					.Set("Name", Column.Parameter(normalizedName))
					.Set("Email", Column.Parameter(normalizedEmail))
					.Where("Id").IsEqual(Column.Parameter(contactId))
					.Execute();
				return new ContactUpsertResult(contactId, false);
			}

			Entity contact = userConnection.EntitySchemaManager.GetInstanceByName("Contact").CreateEntity(userConnection);
			contact.SetDefColumnValues();
			contact.SetColumnValue("Name", normalizedName);
			contact.SetColumnValue("Email", normalizedEmail);
			contact.Save(false);
			return new ContactUpsertResult(contact.PrimaryColumnValue as Guid?, true);
		}
	}

	internal sealed class ContactUpsertResult {
		public ContactUpsertResult(Guid? contactId, bool created) {
			ContactId = contactId;
			Created = created;
		}

		public Guid? ContactId { get; private set; }
		public bool Created { get; private set; }
	}
}
