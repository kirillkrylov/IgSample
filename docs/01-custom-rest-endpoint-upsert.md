# 1. Custom REST endpoints and UPSERT

## Is there guidance for custom REST endpoints?

Yes. Clio MCP provides the guidance for creating custom REST endpoints in Creatio. Ask the coding agent for the `configuration-webservice` guidance before implementing or changing an endpoint; it provides the current endpoint shape, DTO, routing, status-code, and dependency-injection rules. When tests are part of the change, also request `configuration-webservice-tests`.

This lab follows that guidance:

- Keep the REST service focused on transport: request/response DTOs, validation, and HTTP status mapping.
- Put business behavior in a separate application handler.
- Return a concrete response DTO. Expected validation and business outcomes are returned as values rather than thrown as unhandled exceptions.
- Use explicit status codes: for example, `400` for invalid input and `409` when the selected identity key is ambiguous.
- Support both Creatio route forms: `/0/rest/...` on .NET Framework and `/rest/...` on modern Creatio runtimes.

The implementation is in `packages/UrlLab/Files/src/cs/EntryPoints/WebServices/ContactUpsertService.cs`; the UPSERT handler is in `packages/UrlLab/Files/src/cs/Application/ContactUpsertHandler.cs`.

## How does UPSERT work in this custom endpoint?

In this lab, **email is the external identity key**. The endpoint accepts a Contact name and email, then searches Contacts by that email:

1. No match: create a Contact.
2. One match: update that Contact.
3. More than one match: return a conflict rather than updating multiple records.

The integration suite verifies the persisted result for each concern: creation, update, and duplicate prevention. See `tests/UrlLab.IntegrationTests/ContactUpsertIntegrationTests.cs`.

For a production integration, use a dedicated immutable identifier supplied by the source system, such as `ExternalCustomerId`. Email is used here only to keep the demonstration easy to read; it can be changed by a user and may already be duplicated, so it is weaker than a source-system identifier.

## Is there a built-in UPSERT operation?

Creatio DataService supports `UpdateQuery` with `IsUpsert: true`. It finds records matching the filter, updates all matches, or inserts a record when there are no matches.

For a custom server-side C# endpoint, use an explicit handler like this lab so the API can define its identity key, validation, duplicate behavior, and response contract. The lab uses a targeted server-side `Update` query for an existing Contact and an entity insert when there is no match.

## How does batch processing work with UPSERT?

DataService `BatchQuery` can send several CRUD operations, including `UpdateQuery` requests with `IsUpsert: true`, in one HTTP request. Send it to:

For the complete platform request contract, see [Creatio Academy: BatchQuery](https://academy.creatio.com/guides/dev/development-on-creatio-platform/8.3/integrations-and-api/data-services/dataservice/references/batchquery).

```http
POST {creatioUrl}/0/DataService/json/SyncReply/BatchQuery
Content-Type: application/json
```

Creatio executes the items **sequentially in the supplied order**, so a later item can read data written by an earlier item. Each item needs a `__type` that identifies its CRUD query type.

The following complete request performs an UPSERT, an insert, and a read. Replace the illustrative `UsrExternalId` only after confirming the actual target schema and column.

```json
{
  "continueIfError": false,
  "items": [
    {
      "__type": "Terrasoft.Nui.ServiceModel.DataContract.UpdateQuery",
      "queryId": "upsert-contact",
      "rootSchemaName": "Contact",
      "filters": {
        "items": {
          "ExternalIdEquals": {
            "filterType": 1,
            "comparisonType": 3,
            "isEnabled": true,
            "leftExpression": { "expressionType": 0, "columnPath": "UsrExternalId" },
            "rightExpression": {
              "expressionType": 2,
              "parameter": { "dataValueType": 1, "value": "CRM-000042" }
            }
          }
        },
        "logicalOperation": 0,
        "isEnabled": true,
        "filterType": 6,
        "rootSchemaName": "Contact"
      },
      "columnValues": {
        "items": {
          "UsrExternalId": {
            "expressionType": 2,
            "parameter": { "dataValueType": 1, "value": "CRM-000042" }
          },
          "Name": {
            "expressionType": 2,
            "parameter": { "dataValueType": 1, "value": "Example Contact" }
          },
          "Email": {
            "expressionType": 2,
            "parameter": { "dataValueType": 1, "value": "contact@example.invalid" }
          }
        }
      },
      "IsUpsert": true
    },
    {
      "__type": "Terrasoft.Nui.ServiceModel.DataContract.InsertQuery",
      "queryId": "insert-contact",
      "rootSchemaName": "Contact",
      "columnValues": {
        "items": {
          "Id": {
            "expressionType": 2,
            "parameter": { "dataValueType": 0, "value": "22222222-3333-4444-5555-666666666666" }
          },
          "Name": {
            "expressionType": 2,
            "parameter": { "dataValueType": 1, "value": "Batch Example Contact" }
          }
        }
      }
    },
    {
      "__type": "Terrasoft.Nui.ServiceModel.DataContract.SelectQuery",
      "queryId": "read-contact",
      "rootSchemaName": "Contact",
      "columns": {
        "items": {
          "Id": { "expression": { "expressionType": 0, "columnPath": "Id" } },
          "Name": { "expression": { "expressionType": 0, "columnPath": "Name" } }
        }
      },
      "filters": {
        "items": {
          "IdEquals": {
            "filterType": 1,
            "comparisonType": 3,
            "isEnabled": true,
            "leftExpression": { "expressionType": 0, "columnPath": "Id" },
            "rightExpression": {
              "expressionType": 2,
              "parameter": { "dataValueType": 0, "value": "22222222-3333-4444-5555-666666666666" }
            }
          }
        },
        "logicalOperation": 0,
        "isEnabled": true,
        "filterType": 6,
        "rootSchemaName": "Contact"
      }
    }
  ]
}
```

The UPSERT key must be in both `filters` and `columnValues`: filters decide what to find, but they are not copied into a new record on the insert branch. A later batch item cannot consume an identifier from an earlier item response, so supply any required identifier in the original request, as the example does.

Choose `continueIfError` deliberately:

- `false`: stop at the first exception. For a mutating batch, all-or-nothing rollback is available only when the Creatio batch-transaction option is enabled.
- `true`: record the failed item and continue with later items. Successful items remain applied, so the client must reconcile mixed success.

Check the HTTP result, top-level `hasErrors`, and every item in `queryResults`; an HTTP success response alone does not prove that every batch item succeeded. Results are returned in item order. With `continueIfError: true`, a failed item has `success: false` and `responseStatus`, while later items continue. With `continueIfError: false`, no later items are attempted after the first exception.

Batching alone is not a transaction. For dependent writes, use `continueIfError: false` and confirm that the `UseDataServiceManyRecordsTransactions` application option is enabled before relying on rollback. With `continueIfError: true`, successful writes remain applied and the client must reconcile mixed success.

Batch ordering does **not** eliminate races between separate HTTP requests. Two independent batches can still both see no match and attempt an insert for the same external key.

## Can batch UPSERT have a race condition?

Yes. `IsUpsert: true` is not an atomic database `MERGE` and does not provide exactly-once processing. Two requests can both observe zero matches and both attempt an insert. The same risk applies to a custom read-then-create handler.

For an idempotent production integration:

1. Store a stable external key on the target entity. In this lab that key is email; in production it should be a dedicated immutable source-system ID.
2. Enforce that key with a database-level unique constraint or unique schema index.
3. On a duplicate-key failure, re-read by the key and either retry as an update or return a clear conflict, according to the API contract.
4. Never use a broad match filter unless updating every match is intentional, reviewed, and load-tested.

The current lab verifies single-request behavior. It does not yet add a unique external-key schema constraint or a concurrent duplicate-key test, so it must not be presented as a production-ready race-condition solution.
