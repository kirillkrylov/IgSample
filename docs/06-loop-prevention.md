# 6. Preventing an entity listener from reacting to itself

## The problem in plain language

An entity event listener is a server-side rule that runs when a record changes. This is useful, but it can accidentally call itself again.

In this lab, a `UsrUser` has a stored Product count. When the User name changes, the listener refreshes that count. Saving the refreshed count changes the same User record again, which invokes the listener a second time. If the listener treated every change as meaningful, it would keep performing work in response to its own output.

The solution is a **changed-column guard**. It is sometimes described informally as a circuit breaker, but its precise job is simpler: only react when a chosen business input changed.

## The pattern

The listener asks the entity which column values changed, then returns unless the input it cares about is present:

```csharp
bool nameChanged = user.GetChangedColumnValues()
    .Any(value => value.Name == "UsrName");

if (!nameChanged) {
    return;
}
```

`GetChangedColumnValues()` returns the entity values whose change-tracking flag is set. It can be used in both before and after event hooks. The same User update can also include normal audit values such as `ModifiedOn` and `ModifiedById`; those are not a reason to run business logic.

For an after-event hook, `EntityAfterEventArgs.ModifiedColumnValues` exposes the corresponding changed-value collection directly. The lab uses the entity method so the same check remains valid in either hook.

## What the lab does

`UsrUserEntityEventListener` listens for User updates.

1. A caller changes `UsrName`.
2. The listener sees `UsrName` in the changed values and recalculates `UsrProductCount`.
3. Saving `UsrProductCount` invokes the listener again.
4. This second invocation contains the calculated-field change, not `UsrName`, so the guard returns immediately.

The important design decision is to distinguish:

| Type of column | Example | Listener action |
| --- | --- | --- |
| Business input | `UsrName` | Run the required business work. |
| Listener output | `UsrProductCount` | Return immediately. |
| Audit value | `ModifiedOn`, `ModifiedById` | Return immediately. |

In a real solution, replace `UsrName` with the actual input that should trigger the reaction. Do not simply react to any changed column.

## Integration-test evidence

The integration test creates one User and one linked Product, deliberately resets the stored count to `0`, then updates only the User name. The listener restores the persisted count to `1`. That update itself invokes the listener again, and the changed-column guard prevents another recalculation.

The focused integration test passes:

```powershell
dotnet test tests\UrlLab.IntegrationTests\UrlLab.IntegrationTests.csproj -c dev-nf --no-build --filter "FullyQualifiedName~UsrUserEntityEventListenerIntegrationTests"
```

The executable example is located at:

- `packages/UrlLab/Files/src/cs/EntryPoints/EntityEventListeners/UsrUserEntityEventListener.cs`
- `tests/UrlLab.IntegrationTests/UsrUserEntityEventListenerIntegrationTests.cs`
