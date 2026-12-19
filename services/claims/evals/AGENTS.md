# Claims evaluation guidance

- Use synthetic data and expected outcomes. Keep secrets and personal identifiers out of datasets, prompts, traces and reports.
- Keep ordinary checks local and deterministic; obtain explicit approval before paid model runs. Record the model, prompt and dataset versions when evaluations are added.
- Treat the 100-claim golden set and model harness as planned, not implemented. Do not imply a passing quality gate from a scaffold test.
- See [README.md](README.md) for planned layout and [the PRD](../../../docs/prd/PRD.md) for hard gates and release scope.
