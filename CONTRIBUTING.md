# Contributing to DentDesk

DentDesk is a human-in-the-loop motor-insurance assessment prototype. Start with the [README](README.md), [architecture](ARCHITECTURE.md), and [product requirements](docs/prd/PRD.md). The [original design](docs/agent-design.md) defines MVP hard gates; [AGENTS.md](AGENTS.md) contains shared coding-agent guidance.

## Branches and pull requests

- Create a focused branch from the current default branch. Use a descriptive name such as `feature/<short-name>` or `fix/<short-name>`.
- Keep each pull request scoped to one change. Link the relevant feature spec or product requirement; for non-feature changes, explain the problem and scope.
- Describe the behavior change, tests run, and any checks not run. Include screenshots for visible workbench changes and call out migrations or configuration changes.
- Request review before merging. The reviewer checks product boundaries, test coverage, and whether planned safeguards are being presented as implemented.
- Do not commit secrets or real claim/customer data. Install Gitleaks with `pre-commit install`; the hook also runs in CI. If a secret is exposed, rotate it and report it through the appropriate private channel rather than posting it in a PR.

## Development checks

Run from the repository root:

```sh
dotnet build DentDesk.slnx
dotnet test DentDesk.slnx
npm --prefix apps/workbench ci
npm --prefix apps/workbench run build
pre-commit run --all-files
```

For API behavior, add or update xUnit tests under `services/claims/tests/`. For UI behavior, validate the workbench build and manually exercise changed interactions. Report unavailable checks; do not imply unrun checks passed.

## Feature specifications

Use [specs/README.md](specs/README.md) for feature folders and templates. Keep product intent and acceptance criteria in the spec, implementation and verification in the plan, and an ordered checklist in tasks. Add optional research, data-model or contract documents only when the feature needs them.

## Product guardrails

- An adjuster approves, edits, requests information or sends a claim to investigation. No automatic denials or payment reductions; injury routes to a person.
- Keep policy rules, prices and settlement arithmetic deterministic; keep assessor contracts typed and evidence-backed.
- Fraud flags are review signals, never accusations, and must not appear in customer communications.
- Use synthetic data and identifiers. Do not claim durable audit, PII masking, quote verification or other planned controls are implemented when they are not.
