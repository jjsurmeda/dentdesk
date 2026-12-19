# DentDesk

DentDesk is a motor-insurance claims assessment prototype. The MVP is a human-in-the-loop decision file for adjusters, not an automated approval or payment system. See the [product requirements](docs/prd/PRD.md), [architecture](ARCHITECTURE.md), and [original design document](docs/agent-design.md) for requirements and future releases.

## Repository layout

```text
apps/
  workbench/          React + TypeScript/Vite frontend
    src/              Frontend entry point and styles
services/
  claims/             .NET 10 ASP.NET Core API module
    src/              API project, entry point and assessment logic
    tests/            xUnit tests for the claims service
infra/                Deployment documentation and future Azure definitions
docs/                 Product and architecture documents
```

The workbench lives under `apps/`, and the claims API lives under `services/`. Each module owns its `src/`: the API keeps its `.csproj`, C# source and configuration there; the web keeps browser code there and its package manifest and Vite config at the module root. The claims service also owns its tests. Infrastructure is at the repository root because it is not application source. The .NET solution includes the API and tests; the frontend has its own npm manifest and lockfile.

## Local development

Requires .NET 10 and Node.js with npm. Run these commands from the repository root:

```sh
dotnet test DentDesk.slnx
dotnet run --project services/claims/src/DentDesk.Api.csproj
npm --prefix apps/workbench ci
npm --prefix apps/workbench run dev
npm --prefix apps/workbench run build
```

The API runs at `http://localhost:5000`; Vite prints the workbench URL (normally `http://localhost:5173`). Vite proxies API requests to the backend. The scaffold currently uses synthetic data and deterministic rule-based assessors; it is not connected to a model, database, or deployed Azure services.

See [CONTRIBUTING.md](CONTRIBUTING.md) for contribution and review guidance, [AGENTS.md](AGENTS.md) for coding-agent guidance, [specs/README.md](specs/README.md) for feature specifications, and [infra/README.md](infra/README.md) for infrastructure plans.

## Secret scanning

Install [pre-commit](https://pre-commit.com/#install), then run `pre-commit install` from the repository root to enable Gitleaks for every commit. Run `pre-commit run --all-files` to scan staged or tracked files, or `gitleaks git --pre-commit --staged --redact` for the index. The GitHub Actions workflow scans pushes and pull requests; organization-owned repositories need a `GITLEAKS_LICENSE` secret, while personal repositories do not.
