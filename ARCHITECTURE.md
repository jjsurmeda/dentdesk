# DentDesk architecture

## Purpose and boundaries

DentDesk is a motor-insurance claims assessment prototype. The MVP produces a decision-ready recommendation for an adjuster; it does not approve claims, deny them, reduce payments, or send customer communications. The human-in-the-loop boundary is a code requirement, not a prompt instruction. [Product requirements](docs/prd/PRD.md) and the [original design](docs/agent-design.md) are the source of product intent.

## Repository layout

```text
apps/workbench/                 React + TypeScript/Vite frontend
  src/                          Browser entry point and styles
services/claims/                .NET 10 ASP.NET Core claims service
  src/                          API, typed contracts, assessors, settlement
  tests/                        xUnit tests owned by the claims service
infra/                          Deployment documentation; no resources provisioned
docs/                           Product design and supporting documents
```

The root .NET solution includes the API and its tests; the frontend has its own npm manifest and lockfile. There is no shared top-level `src/`. The service and application own their source folders independently.

## Current implementation

- `GET /health` returns a basic status; `POST /api/assessments` accepts a synthetic claim file and returns a decision file. The workbench uses Vite's development proxy to call the API.
- The service registers five `IAssessor` implementations: coverage, damage, repair cost, liability and fraud signals. The initial assessors are deterministic rules and currently run concurrently via `Task.WhenAll`.
- Each result includes the assessor kind, finding, evidence references, confidence and open questions. The service merges those results, then invokes deterministic settlement arithmetic and builds a recommendation.
- The calculator uses `decimal`, subtracts excess and depreciation, applies liability share, floors the result at zero and rounds to two decimals. It returns sources for the input amounts.
- The workbench can submit a synthetic demo claim and render the result. The service currently keeps no claim state and provides no adjuster approval, edit, investigation or persistence endpoint.
- The `Microsoft.Agents.AI.Workflows` dependency is referenced; the scaffold does not yet execute Agent Framework workflows. There is no model, storage, document OCR, durable audit, checkpoint, quote verification or PII masking implementation.

## Planned MVP flow

1. Accept a complete claim file from synthetic data or a mock integration; injury flags route to a human specialist.
2. Run five independent assessors concurrently: coverage, damage, repair cost, liability and fraud signals.
3. Aggregate typed findings, conflicts, missing evidence and open questions before calculating settlement.
4. Run exact policy, pricing and settlement rules in deterministic code; LLMs explain findings and uncovered wording but do not own arithmetic.
5. Write an evidence-backed recommendation; block mismatched numbers or unverified document quotes before exposing it.
6. Present the decision file to an adjuster, who approves, edits, requests information or sends it to investigation. No automatic closure or payment reduction.

Coverage, repair pricing and fraud rules have deterministic parts. Damage uses vision; liability and recommendation writing are model-backed in the design. The aggregator must consume only typed assessor outputs. The intended Agent Framework patterns are concurrent assessment, followed by sequential settlement and recommendation; intake handoff and long-running tracking are later releases.

## Data and trust boundaries

- Use synthetic policies, claims, statements, police reports and prices; public damage and fraud datasets require licence review. No real customer data before a pilot agreement.
- Keep personal identifiers out of prompts, traces and logs. The planned masking covers NRIC, licence, phone and bank details; it is not implemented in this scaffold.
- Fraud output is an evidence-backed review signal, never an accusation. Do not expose fraud flags in customer communications.
- Planned safeguards include source verification for every quote and amount, durable per-claim audit, checkpoints, fairness monitoring and region-aware data handling. Do not treat the presence of an audit-message field as a durable audit trail.

## Planned platform

| Area | Portfolio choice | Production direction |
| --- | --- | --- |
| API hosting | Azure Container Apps consumption plan | Azure Kubernetes Service |
| Frontend hosting | Azure Static Web Apps Free | Same, inside the claims platform |
| Models | GPT-5 mini; Ollama for local smoke tests | Larger models in the insurer's region as needed |
| Storage | Neon Postgres; PostgreSQL checkpoints planned for v3 | Azure Database for PostgreSQL / Agent Framework Durable extension |
| Integrations | MCP over mock policy, pricing and claims data | MCP over real insurer systems |
| Telemetry | OpenTelemetry to Langfuse Cloud | Regional self-hosted Langfuse plus Azure Monitor |
| Documents | Synthetic text/PDF; limited Document Intelligence scans | Azure Document Intelligence |

## Verification

Run `dotnet test DentDesk.slnx` and `npm --prefix apps/workbench run build` from the repository root. The scaffold's xUnit tests cover deterministic arithmetic and rule behavior; the planned 100-claim golden set and model evaluation gates are not yet implemented. See [PRD.md](docs/prd/PRD.md) for the hard gates and rollout scope.
