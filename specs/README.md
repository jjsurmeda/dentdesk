# Feature specifications

Feature folders live under `specs/`. Use a stable numeric prefix and short slug, for example [001-concurrent-assessment/](001-concurrent-assessment/spec.md). Keep the product-wide scope in the [PRD](../docs/prd/PRD.md) and implementation boundaries in [ARCHITECTURE.md](../ARCHITECTURE.md); feature specs describe one change and its verification.

## Start a feature

1. Copy the [spec template](_templates/spec-template.md), [plan template](_templates/plan-template.md), and [tasks template](_templates/tasks-template.md) into a new feature folder as `spec.md`, `plan.md`, and `tasks.md`.
2. Link the feature to its product requirement and identify affected modules.
3. Write acceptance criteria before implementation. Record decisions and scope exclusions; add `research.md`, `data-model.md`, `contracts/`, or `quickstart.md` only when useful.
4. Keep the checklist current and record actual verification commands and outcomes.

Feature specs are not release gates by themselves. The [original design](../docs/agent-design.md) remains authoritative for MVP hard gates and release scope.
