# DentDesk agent guidance

DentDesk turns synthetic motor-insurance claim files into decision-ready recommendations for human adjusters. The MVP is concurrent assessment, not intake or repair tracking. Read [docs/agent-design.md](docs/agent-design.md) before changing workflow behavior, guardrails, data use, or release scope; it defines the product and the MVP hard gates. See [docs/prd/PRD.md](docs/prd/PRD.md) for product scope, [ARCHITECTURE.md](ARCHITECTURE.md) for implementation boundaries, and the [constitution](.specify/memory/constitution.md) for non-negotiable principles.

## Repository map

- `services/claims/src/`: .NET 10 ASP.NET Core API project, assessment contracts, assessors, and deterministic settlement logic.
- `services/claims/tests/`: xUnit tests owned by the claims service.
- `services/claims/evals/`: planned model evaluation guidance; no harness or golden set is implemented yet.
- `apps/workbench/src/`: React and TypeScript workbench source, built with Vite; it is not part of the .NET solution.
- `specs/`: feature specs, plans and task checklists; see [specs/README.md](specs/README.md) when implementing a feature.
- `infra/`: deployment definitions and environment configuration when added; keep infrastructure separate from application source.
- `docs/`: design and project documentation. Keep product decisions in the design document; keep working instructions here.

## Working rules

- Keep the human-in-the-loop boundary: agents recommend; an adjuster approves, edits, requests information, or sends a claim to investigation. No automatic denials or payment reductions. Injury routes to a person.
- Keep exact policy rules, prices and settlement arithmetic in deterministic code. Assessors return typed findings with evidence references, confidence and open questions; do not bypass their contracts.
- Fraud is an evidence-backed signal for human review, never an accusation. Do not expose fraud flags in customer communications.
- Use synthetic data only; never commit secrets or real customer data. Mask personal identifiers in prompts, traces and logs. Do not imply planned guardrails (for example, durable audit, quote verification or PII masking) are implemented when they are not.
- Keep changes scoped and preserve unrelated work. For behavior changes, add or update the nearest tests and run the focused check. Report anything not run or not verified.

## Commands

Run from the repository root unless noted. The .NET SDK is pinned in `global.json`; NuGet is configured in `NuGet.Config`.

```sh
dotnet build DentDesk.slnx
dotnet test DentDesk.slnx
dotnet run --project services/claims/src/DentDesk.Api.csproj
npm --prefix apps/workbench ci
npm --prefix apps/workbench run build
npm --prefix apps/workbench run dev
```
