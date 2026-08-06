# 5. Keeping linked records in sync

## The business problem

Suppose one User can have many Products. A User record displays a stored number called **Product count**. When someone creates, changes, or removes a Product, that number must remain correct.

This lab proves the pattern with two small data objects only:

- `UsrUser` has a name and `UsrProductCount`.
- `UsrProduct` has a name and a required link to one `UsrUser`.

There is no screen, section, or application page involved. The behavior belongs to the data itself, so it runs no matter how the Product is changed.

## How Creatio performs the update

Creatio can run a small server-side rule when a record changes. In Creatio this is called an **entity event listener**. Think of it as an automatic reaction:

> A Product changed. Recount this User's Products and store the answer on the User.

The listener does not try to add or subtract one. It asks the database for the current number of Products linked to the User, then writes that number to `UsrProductCount`. Recounting is safer because it corrects the value even if several changes happened earlier.

The current code follows Clio MCP `configuration-entity-event-listener` guidance: the listener reacts to the record event and delegates the count-and-update work to a small service.

## Two approaches

### Approach A: simple and stateless

The stateless listener is the default lab implementation. It has no memory of earlier values.

After a Product is inserted, updated, or deleted, it:

1. Reads the Product's current linked User.
2. Counts that User's Products.
3. Stores the count on that User.

Use this when a Product always remains attached to the same User, or when moving a Product between Users is not part of the business process.

**Advantages**

- Short, easy-to-read code.
- No temporary state to maintain.
- Easy to test and explain.
- Appropriate for ordinary Product changes, such as changing its name or price.

**Limitation**

If a Product can be moved from User A to User B, this approach updates User B but does not recount User A. User A could retain an outdated count.

### Approach B: reassignment-aware and stateful

The second listener is the advanced example. Before an update or delete, it remembers the previous linked User. After the change, it recounts every affected User:

- after reassignment, both the old User and the new User;
- after deletion, the User that owned the deleted Product.

Use this when the relationship itself can change and both sides must remain accurate immediately.

**Advantages**

- Handles reassignment correctly.
- Keeps the old and new User counts accurate.

**Trade-off**

- More code and more concepts to maintain.
- The previous relationship must be captured before the change, because it is no longer available afterwards.

## Which approach should we choose?

| Situation | Recommended approach |
| --- | --- |
| Products never move between Users | Stateless |
| The demo or business rule needs the smallest clear example | Stateless |
| A Product can be reassigned between Users | Reassignment-aware |
| Deleting or moving a Product must immediately correct every affected User | Reassignment-aware |

The package has one flag in `Constants.cs` so exactly one listener is active at a time:

```csharp
internal static readonly bool UseReassignmentAwareProductCountListener = false;
```

`false` selects the simple stateless listener. Set it to `true` only when the reassignment-aware behavior is required. Both listeners return immediately when they are not selected, so they do not perform duplicate work.

## Evidence from the lab

The active stateless version was deployed to the configured test environment and tested without any UI configuration. The integration suite uses the established ATF.Repository pattern and verifies the actual stored data after each operation:

1. Create a Product: the linked User's count becomes `1`.
2. Update a Product: after deliberately resetting the stored count to `0`, updating the Product recalculates it back to `1`.
3. Delete a Product: the linked User's count returns to `0`.

All three integration scenarios pass. During validation, direct database verification independently confirmed the row contained one Product and `UsrProductCount = 1` after the insert.

The executable examples are located at:

- `packages/UrlLab/Files/src/cs/EntryPoints/EntityEventListeners/UsrProductStatelessEntityEventListener.cs`
- `packages/UrlLab/Files/src/cs/EntryPoints/EntityEventListeners/UsrProductEntityEventListener.cs`
- `packages/UrlLab/Files/src/cs/Application/UsrProductCountService.cs`
- `tests/UrlLab.IntegrationTests/UsrProductEntityEventListenerIntegrationTests.cs`
