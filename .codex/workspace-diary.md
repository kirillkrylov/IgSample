# Workspace diary

## 2026-08-06 - Contact UPSERT REST lab
Context: UrlLab demonstrates a thin Creatio REST service with Contact email-based UPSERT behavior.
Decision: Keep HTTP transport in `ContactUpsertService`; put decision logic in the ErrorOr-returning application handler. Duplicate email matches return a conflict.
Discovery: The target uses file-system mode. Build `MainSolution.slnx -c dev-nf` and restart after C# changes. Integration assertions require a fresh ATF.Repository context because tracked models can be stale after server-side writes.
Files: packages/UrlLab/Files/src/cs/Application/ContactUpsertHandler.cs, packages/UrlLab/Files/src/cs/EntryPoints/WebServices/ContactUpsertService.cs, tests/UrlLab.IntegrationTests/ContactUpsertIntegrationTests.cs
Impact: Unit and integration tests prove Contact creation, update, and duplicate prevention.

## 2026-08-06 - Allure reporting
Context: The lab includes client-visible proof of the integration suite.
Decision: Keep the generated `allure-report/` in the shared repository. Clear generated `allure-results/` and the previous report before generating a new report.
Discovery: Allure 3 is installed through npm (`npm install -g allure`); stale results can make a report show historical failures.
Files: README.md, tests/UrlLab.IntegrationTests
Impact: A clean report is generated from the current seven-test suite and can be served locally with `dotnet serve --directory allure-report`.

## 2026-08-06 - Evaluation Q&A
Context: The `docs/` folder records concise answers backed by the executable lab.
Decision: Question 1 covers REST UPSERT, race conditions, and BatchQuery; Question 2 is a proposed macOS setup; Question 3 routes to Clio MCP UPSERT guidance; Question 4 is `Ask CSM`.
Discovery: DataService `IsUpsert` is not an atomic database merge. Batch operations are ordered within one request but do not prevent races across requests.
Files: docs/README.md, docs/01-custom-rest-endpoint-upsert.md, docs/02-local-setup-mac.md
Impact: The lab has a clear index for the evaluation responses without duplicating canonical Clio guidance.

## 2026-08-06 - Linked-record and loop-prevention listeners
Context: Questions 5 and 6 demonstrate listener-based updates without a Creatio section or UI.
Decision: The Product listener maintains `UsrUser.UsrProductCount`; a package flag selects stateless or reassignment-aware behavior. The User listener uses `entity.GetChangedColumnValues()` and reacts only to `UsrName`.
Discovery: In before and after hooks, `GetChangedColumnValues()` yields values marked `IsChanged`. Do not use listener output or audit fields such as `ModifiedOn` and `ModifiedById` as business triggers.
Files: packages/UrlLab/Files/src/cs/EntryPoints/EntityEventListeners, tests/UrlLab.IntegrationTests/UsrProductEntityEventListenerIntegrationTests.cs, tests/UrlLab.IntegrationTests/UsrUserEntityEventListenerIntegrationTests.cs, docs/05-linked-object-updates.md, docs/06-loop-prevention.md
Impact: Four focused listener scenarios plus the REST scenarios pass against the configured test environment; the verified changed-column pattern was promoted to Clio knowledge PR #42.

## 2026-08-06 - Client-sharing boundary
Context: Prepared UrlLab for client sharing.
Decision: Keep `allure-report/` as visual proof; exclude `.application/` as local dependency input; use `<environment-name>` in README and integration-test configuration.
Files: README.md, tests/UrlLab.IntegrationTests/appsettings.json, .gitignore
Impact: The workspace is shareable without exposing the author's local environment name while retaining an immediately viewable report.
