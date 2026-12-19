# Test guidance

- Use xUnit for backend tests, with synthetic data and explicit expected outcomes. Keep tests close to the behavior they verify; mirror production names where useful.
- Cover hard gates and their boundaries: settlement arithmetic, source tracing, evidence verification when implemented, and human routing for injury or flagged claims. The full 100-claim golden set described in the design is a future dataset, not a claim about current coverage.
- Prefer deterministic unit tests for rules and orchestration; mock external services and avoid paid model calls in ordinary tests. Keep the golden set separate from smoke tests when it is introduced.
- Run `dotnet test DentDesk.slnx` from the repository root; report failures and any checks that could not run.
