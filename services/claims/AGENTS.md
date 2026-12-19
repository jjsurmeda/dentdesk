# API and assessment guidance

- Use nullable reference types and the existing .NET 10/ASP.NET Core minimal API style. The API project and its source live under `src/`; keep shared shapes in `src/Contracts/`, assessor implementations in `src/Assessment/`, and endpoint wiring in `src/Program.cs`.
- Preserve typed evidence and stable assessor order; findings must remain independently testable. The five MVP assessors are coverage, damage, repair cost, liability and fraud signals.
- Keep settlement arithmetic deterministic and use `decimal` for money. Validate inputs at the boundary; return a clear 400 for invalid request data. Keep output evidence traceable to its source.
- The initial scaffold uses rule-based assessors and `Task.WhenAll`; a Microsoft Agent Framework package reference alone does not mean a workflow is integrated. Keep planned LLM, checkpoint and integration work explicit.
- Run `dotnet test DentDesk.slnx` from the repository root after API or assessment changes; include edge cases when changing a rule or calculation.
