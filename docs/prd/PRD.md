# DentDesk product requirements

## Product summary

DentDesk turns a complete synthetic motor-insurance claim file into a decision-ready recommendation for a human adjuster. The MVP is concurrent assessment, not intake or repair tracking. The product targets straightforward claims ready for decision within hours of the last document arriving, rather than days.

The [original design](../agent-design.md) remains the detailed product reference. [ARCHITECTURE.md](../../ARCHITECTURE.md) describes the implementation and technical boundaries.

## Users and jobs

| User | Job and touchpoint |
| --- | --- |
| Claims adjuster (primary) | Review a complete, explained file; approve, edit, request information or send to investigation in the workbench. |
| Claims team lead | Monitor queue health, turnaround and override rates in a later dashboard. |
| Customer / policyholder | Report a loss and understand missing items and status through v2 intake and communications. |
| Workshop | Receive approved scope/amount and use the supplementary estimate process in v3. |
| Fraud investigator | Review evidence-backed flags without accusations. |
| Auditor / regulator | Trace who decided what and on which evidence; durable audit is planned. |

## MVP scope

- Given a complete claim file, run coverage, damage, repair cost, liability and fraud-signal assessors concurrently.
- Return typed findings with evidence references (document, page or photo), confidence between 0 and 1, and open questions; merge conflicts and missing information before settlement.
- Calculate repair cost minus excess and depreciation, then apply liability share in deterministic code. The result must not be negative and must trace every number to a source.
- Produce a recommendation that explains flags and variance, shows evidence and confidence, and identifies outstanding questions. The adjuster remains the decision-maker.
- Provide a workbench for approval, editing, requesting information and investigation routing. The scaffold currently provides a synthetic demo and assessment display; those actions and durable persistence are not implemented.
- Route injury mentions to a human specialist, including mentions in passing. A clear claim still requires human approval; no automatic denials or payment reductions.

## Required scenarios

| Scenario | Required outcome |
| --- | --- |
| Rear-end collision, third party at fault, complete documents | Recommend approval and third-party recovery for an adjuster to review. |
| Driver not named on the policy | Flag coverage; adjuster decides. |
| Repair estimate exceeds vehicle value | Flag possible total loss. |
| Damage photos conflict with the described accident | Raise an evidence-backed fraud signal for review, not an accusation. |
| Workshop quote far above the system estimate | Explain variance line by line. |
| Injury mentioned in passing | Route out of the simple assessment path to a person. |

## Guardrails and data

- Agents recommend; people decide. No automatic denial, closure or payment reduction without an adjuster approval step. Bodily injury is not assessed by the agent.
- Exact policy rules, prices and arithmetic belong in deterministic code. LLMs may explain uncovered wording or findings, not invent amounts or source quotes.
- Verify that each number in the decision file matches tool output and that every quoted passage exists in its source document and page; mismatches block the file. These middleware checks are planned, not implemented in the scaffold.
- Fraud flags are evidence-backed review signals; never expose them in customer communications. Review fraud features for protected-characteristic proxies and monitor flag rates across groups.
- Use synthetic data and synthetic identifiers; check public dataset licences. Mask personal identifiers in prompts, traces and logs; keep pilot data in the insurer's Azure tenant and region. No real customer data before a pilot agreement.
- Keep reporting deadlines and claims-handling rules, including Singapore's Motor Claims Framework, versioned. A durable audit trail and workflow checkpoints are planned, not present in the scaffold.

## Evaluation and gates

The MVP ships only when every hard gate passes on the golden set. The target is 100 synthetic complete claim files with an answer key covering decisions, settlement, coverage, liability split and expected flags. A 30-claim subset runs on GPT-5 mini before milestones and after prompt changes; the full set runs before each public demo. The current xUnit suite is a scaffold smoke test, not the golden set.

| Metric | Gate or target |
| --- | --- |
| Settlement arithmetic | 100% correct; hard gate |
| Decision-file amounts match tool outputs | 100%; hard gate |
| Quoted evidence exists in source | 100%; hard gate |
| Injury routing to a person (v2 routing tests) | 100% recall; hard gate |
| Coverage, damage identification, planted fraud inconsistencies, false fraud flag rate | Baseline first; quality targets set afterward |
| Repair estimate | Within an agreed tolerance of the answer key |
| Adjuster acceptance without edits; time from complete file to decision-ready | Pilot targets agreed with the claims team; turnaround goal is hours, not days |

Golden-set edge cases include unnamed drivers, damage older than the accident, late reporting, total loss, injury in passing, workshop quote variance and missing or contradictory third-party details. Planned tracing captures each agent's cost and latency with OpenTelemetry; model quality results only count after confirmation on GPT-5 mini.

## Release boundaries

| Release | Scope |
| --- | --- |
| MVP | Concurrent assessment, aggregation, deterministic settlement, recommendation writer and adjuster workbench. No real policy/claims systems or customer intake. |
| v2 | Conversational FNOL, router, document collector and customer status updates; injury still routes to a human. |
| v3 | Long-running repair tracking, supplementary estimates, third-party recovery and fraud ML; no payments to customers or workshops. |

Commercial and fleet policies are outside the first three releases. The MVP is planned across three sprints; sprint length and team size are open. The pilot gate requires claims-team signoff on acceptance and turnaround using anonymised real claims.

## Open decisions

- Which insurer or business unit sponsors the pilot, and which claim types are in scope?
- Can anonymised real claims and policy wording be obtained for testing?
- Which parts and labour pricing source is authoritative?
- Is the workbench standalone or embedded in the existing claims platform?
- What turnaround and acceptance targets does the claims team require?
- Which regulatory and data-protection reviews are required before the pilot?
