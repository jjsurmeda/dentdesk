# DentDesk constitution

Version: 1.0.0. These are non-negotiable project principles; proposed exceptions require explicit product-owner approval and a documented rationale. The [PRD](../../docs/prd/PRD.md), [architecture](../../ARCHITECTURE.md), and [original design](../../docs/agent-design.md) define scope and implementation detail.

## Human decisions

- Agents recommend; an adjuster approves, edits, requests information, or sends a claim to investigation. No automatic denial, payment reduction, or closure without an adjuster approval step.
- Bodily injury is not assessed by the agent. Route injury mentions, including passing mentions, to a human specialist.

## Deterministic and traceable assessment

- Keep exact policy rules, prices and settlement arithmetic in deterministic code. LLMs may explain uncovered wording or findings; they do not own exact amounts.
- Assessors return typed findings with evidence references, confidence between 0 and 1, and open questions. Aggregation consumes typed findings, not raw model responses.
- Every decision-file amount must trace to a tool output and every quoted passage must exist in its source document and page before the corresponding MVP gate is claimed. Planned verification must not be described as implemented when it is absent.

## Data and fraud safeguards

- Use synthetic claims and identifiers; do not commit secrets or real customer data. Public datasets require licence review; real data requires a pilot agreement.
- Keep personal identifiers out of prompts, traces and logs. Planned masking covers NRIC, licence, phone and bank details; do not claim masking is implemented until verified.
- Fraud output is an evidence-backed review signal, never an accusation. Do not expose fraud flags in customer communications. Review proxy features for protected characteristics and monitor flag rates across groups.

## Scope and verification

- The MVP is concurrent assessment, not customer intake or repair tracking. Keep later releases separate unless scope is explicitly changed in the product documentation.
- Record focused tests and evaluation results; do not imply a golden-set or model-quality gate passed based on scaffold tests alone.
- Keep service and application source boundaries independent. Changes to a principle require explicit review and an updated version in this file.
