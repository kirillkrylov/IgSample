# UrlLab: Creatio custom REST endpoint lab

This workspace is a small, executable Creatio integration lab. The `UrlLab` package exposes a Contact email UPSERT endpoint and demonstrates the separation between a thin HTTP service and its application handler. It also contains User/Product entity-event-listener examples for maintaining a linked-record count and preventing a listener from reacting to its own calculated-field update.

The lab includes unit tests and integration tests against a selected Creatio environment. The integration tests prove persisted Contact UPSERT behavior, linked-record count recalculation after Product changes, and changed-column loop prevention for User updates.

## Evaluation Q&A

Written answers to the evaluation questions are maintained in [docs/README.md](docs/README.md). The first answer covers custom REST endpoint practices, UPSERT behavior, and concurrency; the second documents the proposed Rancher Desktop and dotnet-host workflow for macOS; the fifth explains linked-record updates; and the sixth shows a changed-column guard that prevents an entity listener from reacting to its own calculated-field update.

## UrlLab integration tests

The `UrlLab.IntegrationTests` project verifies the Contact email UPSERT endpoint and the entity-event-listener examples against the Creatio environment selected in `tests/UrlLab.IntegrationTests/appsettings.json`.

## Install Allure Report

Allure is a third-party command-line reporting tool. The test project already produces Allure result files, but it does not install the `allure` command for you.

If you are new to Allure, install [Node.js](https://nodejs.org/) first, then run:

```powershell
npm install -g allure
allure --version
```

The version command confirms that your terminal can find the report generator. If it cannot, reopen the terminal and check that npm's global bin directory is on `PATH`. See the [official Allure Report installation guide](https://allurereport.org/docs/v3/install/) for alternatives and troubleshooting.

You do not need to install a Python package for this .NET/NUnit lab.

## Select the target environment

Set `ClioEnvironment` to the name of a registered local Clio environment.

```json
{
  "ClioEnvironment": "<environment-name>"
}
```

The test reads the environment URL, framework type, and authentication settings from the local Clio configuration. Do not put credentials in this repository.

## Restore local Creatio dependencies

The `.application/` directory is intentionally not committed because it contains local Creatio dependency files. Before building the package or running tests, restore the workspace from a registered Clio environment:

```powershell
clio restorew -e <environment-name>
```

This restores the editable package dependencies and the target-framework inputs required by the workspace. Replace `<environment-name>` with your own locally registered Clio environment.

## Run the integration tests

From the workspace root:

```powershell
Remove-Item -Recurse tests\UrlLab.IntegrationTests\bin\dev-nf\net10.0\allure-results -ErrorAction SilentlyContinue
dotnet test tests\UrlLab.IntegrationTests\UrlLab.IntegrationTests.csproj -c dev-nf
```

## Generate and open the Allure report

Run the tests first, then generate the report from their Allure results:

```powershell
Remove-Item -Recurse -Force allure-report -ErrorAction SilentlyContinue
allure generate tests\UrlLab.IntegrationTests\bin\dev-nf\net10.0\allure-results --output allure-report
allure open allure-report
```

## One command

Run the test suite, generate a fresh report, and open it:

```powershell
Remove-Item -Recurse tests\UrlLab.IntegrationTests\bin\dev-nf\net10.0\allure-results -ErrorAction SilentlyContinue; dotnet test tests\UrlLab.IntegrationTests\UrlLab.IntegrationTests.csproj -c dev-nf; Remove-Item -Recurse allure-report -ErrorAction SilentlyContinue; allure generate tests\UrlLab.IntegrationTests\bin\dev-nf\net10.0\allure-results --output allure-report; allure open allure-report
```

The report contains focused scenarios for Contact creation, Contact update, duplicate prevention, Product-to-User count recalculation, and changed-column loop prevention.
