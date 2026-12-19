# Implementation plan: concurrent claim assessment

## Design and boundaries

- Feature spec: [spec.md](spec.md).
- API and assessors: `services/claims/src/`; service tests: `services/claims/tests/`.
- Workbench: `apps/workbench/src/`; future model evaluation guidance: [claims evals](../../services/claims/evals/README.md).
- Keep exact policy, pricing and settlement rules in code. The aggregator consumes typed assessor findings, not raw model output.

## Guardrail check

Reviewed against the [constitution](../../.specify/memory/constitution.md).

- [x] Human review is required; injury routing is explicit.
- [x] Settlement arithmetic is deterministic and source-bearing.
- [x] The current scaffold uses synthetic data and exposes evidence and open questions.
- [ ] Implement durable audit, quote and amount verification, and PII masking before claiming those controls exist.

## Implementation

1. Keep the deterministic scaffold and focused tests as the baseline.
2. Add model-backed assessors and aggregation behind the typed contracts; keep exact policy and pricing rules in code.
3. Add verification middleware for document quotes and settlement amounts; use explicit source references.
4. Add adjuster actions and durable claim state; preserve human control.
5. Add the synthetic golden set and model evaluation suite before attempting the MVP gate.

## Verification

- Current: `dotnet test DentDesk.slnx` and `npm --prefix apps/workbench run build` from the repository root.
- Future: model evaluation on synthetic data, an end-to-end workbench flow, and hard-gate checks described in the [PRD](../../docs/prd/PRD.md).
