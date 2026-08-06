# 2. Local Creatio setup on macOS

## Can we run Creatio locally on a Mac?

Yes, for a **.NET 8 / PostgreSQL** Creatio distribution. Clio has two complementary commands for the setup:

1. `deploy-infrastructure` deploys PostgreSQL and Redis into the currently selected Kubernetes cluster.
2. `deploy-creatio` deploys the Creatio application itself as a local dotnet host on macOS.

On macOS, Clio selects its dotnet deployment strategy rather than IIS. The resulting process is:

```text
dotnet Terrasoft.WebHost.dll
```

Clio creates the Kestrel port configuration, starts that host, and configures a `launchd` service when automatic launch is enabled.

## Intended Rancher Desktop workflow

Rancher Desktop must have Kubernetes enabled and `kubectl` must point at its local cluster. Clio uses the active `kubectl` context; it does not start Rancher Desktop or select a context itself.

```bash
# Verify the cluster that will receive the infrastructure.
kubectl config current-context
kubectl get nodes

# Create namespace, storage, Redis, PostgreSQL, and pgAdmin.
clio deploy-infrastructure

# Wait until the infrastructure is ready.
kubectl get pods -n clio-infrastructure

# Deploy a .NET 8 / PostgreSQL Creatio distribution as a local macOS host.
clio deploy-creatio \
  --site-name MacLocal \
  --db pg \
  --deployment dotnet \
  --site-port 5001 \
  --app-path "$HOME/creatio/MacLocal" \
  --zip-file "/absolute/path/to/Creatio-NET8-PostgreSQL.zip" \
  --silent
```

Do not pass `--db-server-name` for this Kubernetes-backed path. Without it, `deploy-creatio` restores the database into the active Kubernetes infrastructure, configures the application database and Redis connection strings from that infrastructure, and then deploys the application. With `--db-server-name`, Clio instead treats PostgreSQL and Redis as host-reachable local services configured in Clio's app settings.

The important connectivity condition is that the local dotnet process must be able to reach the PostgreSQL and Redis service endpoints exposed by the active Rancher Desktop Kubernetes context. Clio derives that host from the Kubernetes configuration and uses the service ports it discovers. Verify this after infrastructure deployment before treating the setup as ready.

## Prerequisites and required artifacts

- .NET SDK that supports the target Creatio distribution. Clio itself documents .NET 8 for macOS/Linux.
- Rancher Desktop with Kubernetes enabled, plus `kubectl` in `PATH` and pointing at Rancher Desktop.
- PostgreSQL client tools on the Mac, including `pg_restore`. Clio invokes `pg_restore` on the machine running Clio when restoring to a host-configured PostgreSQL server.
- A **.NET 8 / PostgreSQL Creatio distribution**. It must contain `Terrasoft.WebHost.dll` and the PostgreSQL backup used during deployment.

A legacy .NET Framework / `Terrasoft.WebApp` distribution is not the native macOS path: it requires the Windows/IIS deployment route. The specific binary filenames mentioned in the question are not identified in the questionnaire, so this answer does not invent a download list; confirm the distribution's target runtime and PostgreSQL package before supplying it.

## Validation status

The Clio source and command documentation confirm this workflow and the macOS host command. The full sequence still needs one clean-machine validation on Rancher Desktop with an approved Creatio distribution before it is marked as a supported local setup.
