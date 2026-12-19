# Claims evaluations

This directory is reserved for model and workflow evaluations owned by the claims service. The current scaffold runs deterministic xUnit tests; no model evaluation harness or golden set is implemented here yet.

## Planned layout

```text
evals/
  datasets/       versioned synthetic claim files and expected outcomes
  graders/        deterministic and model-assisted graders
  rubrics/        evaluation criteria and score definitions
  suites/         smoke and full evaluation configurations
```

## Evaluation rules

- Use synthetic claims and identifiers. No real customer data before a pilot agreement; public data requires licence review.
- Use expected outcomes for each fixture. The planned full set is 100 claims; a 30-claim subset runs on GPT-5 mini before milestones and after prompt changes.
- Keep ordinary smoke tests local and inexpensive; paid model runs require explicit approval and must be recorded with model, prompt and dataset versions.
- Keep hard gates separate from quality targets: arithmetic, number tracing and quote verification are 100% gates; injury routing is tested at 100% recall in v2.
- Keep evaluation output separate from production claim data. Do not commit secrets or personal identifiers in traces or reports.

See the [PRD](../../../docs/prd/PRD.md), [architecture](../../../ARCHITECTURE.md), and [feature spec](../../../specs/001-concurrent-assessment/spec.md).
