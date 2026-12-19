# Feature spec: concurrent claim assessment

## Status

In progress. The deterministic scaffold exists; the full MVP is not complete.

## Problem and outcome

- User and job: a claims adjuster needs a decision-ready file from a complete claim.
- Problem: manual assessment delays straightforward claims and hides the evidence behind recommendations.
- Desired outcome: concurrent assessor findings, deterministic settlement, and an explained recommendation for human review.
- Product source: [PRD](../../docs/prd/PRD.md) and [original design](../../docs/agent-design.md).

## Scope

- In scope: coverage, damage, repair cost, liability and fraud signals; typed evidence, confidence and open questions; deterministic settlement and a workbench display.
- Out of scope for this feature: intake, repair tracking, ML fraud scoring, real insurer integrations, and automatic approval or payment.
- Affected modules: `services/claims/` and `apps/workbench/`.

## Acceptance criteria

- [x] Five independent assessors run concurrently and return typed findings; their output order is stable.
- [x] Settlement arithmetic is deterministic, cannot be negative, and preserves provided sources for liability and depreciation.
- [x] Malformed nested claim data is rejected before assessors run; a missing policy or named-driver list returns a client error.
- [x] The workbench displays evidence, confidence and open questions; pending assessments are not presented as certain.
- [x] Injury and flagged claims require human review; a clear claim still requires adjuster approval.
- [ ] Model-backed assessment, aggregation and recommendation writing are implemented and evaluated.
- [ ] Quote verification, number verification and durable audit are implemented and pass the product hard gates.
- [ ] The adjuster can approve, edit, request information or route to investigation; no automatic decision is allowed.

## Verification

- Current: `dotnet test DentDesk.slnx` and `npm --prefix apps/workbench run build`.
- Planned: the 100-claim golden set, prompt/model evaluation and end-to-end workbench tests.
- See [plan.md](plan.md) and [tasks.md](tasks.md) for sequencing and outstanding work.
