# Motor insurance claims agent: design document

Dec 15, 2026 · @Julius Jefferson Surmeda

## Overview

We will build a multi-agent system on Microsoft Agent Framework that turns a motor insurance claim into a decision-ready file for an adjuster, in hours instead of days. Agents collect, check and explain; a person approves every decision that affects the customer's money.

**Problem.** A motor claim today waits on manual steps: collecting documents, reading the policy, estimating repairs, judging liability and checking for fraud. Simple claims take days, and adjusters spend most of their time on routine files instead of complex or suspicious ones.

**What the system does**

1. Takes the first notice of loss (FNOL) through chat, app or email and collects what is missing.
2. Checks coverage, damage, repair cost, liability and fraud signals in parallel.
3. Calculates the settlement in code and writes a recommendation with evidence.
4. Puts the file in front of an adjuster to approve, edit, request information or send to investigation.
5. Tracks the repair until the claim closes, including supplementary damage and third-party recovery.

**Goals**

- Straightforward claims ready for an adjuster's decision within hours of the last document arriving.
- Adjusters accept most recommendations without changes (target set during the pilot).
- Zero automatic denials and a complete audit trail for every claim.
- A working showcase of every Microsoft Agent Framework orchestration pattern in one realistic flow.

## Scope

The MVP is the concurrent assessment phase: given a complete claim file, produce a decision file an adjuster can act on. Intake, repair tracking and the fraud ML model follow in later releases.

| Release | In scope | Out of scope |
| --- | --- | --- |
| MVP | Five parallel assessors (coverage, damage, repair cost, liability, fraud signals), aggregator, settlement calculator, recommendation writer, adjuster workbench | Customer-facing intake, real policy or claims systems |
| v2 | Conversational FNOL intake, router, document collector, customer status updates | Injury claims handling beyond routing to a person |
| v3 | Long-running repair tracking, supplementary estimates, third-party recovery, fraud ML model | Payments to customers or workshops |

**Non-goals**

- Automatic claim denials or payment reductions. A person always decides.
- Bodily injury assessment. Injury claims are routed to a human specialist.
- Replacing the insurer's core policy, claims or payment systems. The system reads from them and writes recommendations.
- Commercial and fleet policies in the first three releases.

## Users and key scenarios

The adjuster is the primary user; customers interact only through intake and status updates from v2.

| User | Needs | Touchpoint |
| --- | --- | --- |
| Claims adjuster | A complete, explained file; fast approval of simple claims; clear flags on risky ones | Adjuster workbench |
| Claims team lead | Queue health, turnaround time, override rates | Dashboard (later) |
| Customer (policyholder) | Easy reporting, knowing what is missing, timely status | Chat, app or email (v2) |
| Workshop | Approved scope and amount, supplementary estimate process | Notifications (v3) |
| Fraud investigator | Flagged claims with evidence, not accusations | Investigation queue |
| Auditor or regulator | Who decided what, on which evidence | Audit log |

**Scenarios the MVP must handle**

1. Rear-end collision, third party at fault, all documents present: recommend approval and third-party recovery.
2. Driver not named on the policy: coverage flagged, adjuster decides.
3. Repair estimate exceeds the vehicle's value: possible total loss flagged.
4. Damage photos inconsistent with the described accident: fraud signal raised for review.
5. Workshop quote far above the system's estimate: variance explained line by line.
6. Injury mentioned in passing in a statement: claim routed out of the simple path.

## Architecture

A claim moves through four phases, each using the Agent Framework pattern that fits it: handoff for intake, concurrent assessment, a sequential settlement path, and an event-driven tracking phase that can stay open for weeks.

*Diagram: Five assessors run in parallel; only an adjuster decides (claim flow · 4 phases, 15 steps)*

The five assessors read the same claim file at the same time and return typed findings; the aggregator merges them before any number is calculated. Every phase saves a checkpoint, so a claim waiting days for a police report or a workshop resumes exactly where it stopped.

## Agents and responsibilities

Twelve components; the settlement calculator is pure code and three agents keep their exact parts in code. Anything that must be exact (policy rules, prices, settlement arithmetic) is never left to an LLM.

| Component | Responsibility | Implementation | Release |
| --- | --- | --- | --- |
| Intake agent | Conversational FNOL: what happened, when, where, who | LLM | v2 |
| Router | Sends injury, third-party and theft claims to the right path | Rules + LLM | v2 |
| Document collector | Tracks missing items, sends reminders, checks photo quality | LLM + vision | v2 |
| Coverage agent | Policy active, named driver, excess, exclusions | Rules in code; LLM for wording not yet encoded | MVP |
| Damage agent | Damaged parts and severity from photos; total-loss signal | Vision model | MVP |
| Repair cost agent | Parts and labour estimate; variance against workshop quotes | Price lookup in code; LLM explains | MVP |
| Liability agent | Fault from statements, police report, dashcam | LLM | MVP |
| Fraud signals agent | Inconsistencies and patterns for human review | Rules in MVP; ML score in v3; LLM explains | MVP |
| Assessment aggregator | Merges findings, conflicts, missing information, confidence | LLM | MVP |
| Settlement calculator | Repair cost minus excess, liability share, depreciation | Code | MVP |
| Recommendation writer | Decision file for the adjuster, every number traced to a source | LLM | MVP |
| Comms agent | Status updates and approved decisions to the customer | LLM | v2 |

**Contracts between agents.** Each assessor returns a typed result: finding, evidence references (document, page, photo), confidence (0 to 1) and open questions. The aggregator consumes only these typed results, which keeps assessors independent and testable one at a time.

## Responsible AI and guardrails

The system recommends; people decide. These rules are enforced in code or middleware, not left to prompts.

| Rule | Enforcement |
| --- | --- |
| No automatic denial or payment reduction | Workflow only reaches "closed" through an adjuster approval step |
| Fraud is a signal, never an accusation | Fraud output limited to flags with evidence; customer communication cannot mention fraud flags |
| Every number traced to a source | Middleware checks each amount in the decision file against tool outputs; mismatches block the file |
| Every quote from a document is real | Code verifies quoted text exists in the source document and page |
| Fairness | Fraud features reviewed for proxies of protected characteristics (for example postcode); flag rates monitored across groups |
| Injury always goes to a person | Router rules plus an LLM check on every statement; tested at 100% recall |
| Audit trail | Middleware logs each agent's inputs, outputs, tool calls and model version per claim |
| Personal data protection | Masking of NRIC, licence, phone and bank details in prompts, traces and logs; data stays in the insurer's Azure tenant and region |
| Local regulation | Reporting deadlines and claims-handling rules (for Singapore, the Motor Claims Framework) kept in a versioned rules file |

## Data and test strategy

Public data covers damage photos and fraud patterns; everything else is synthetic, built with an answer key so every test has an expected outcome. No real customer data is used before a pilot agreement is in place.

| Need | Source | Notes |
| --- | --- | --- |
| Damage photos | CarDD (Car Damage Detection) and Kaggle car damage sets | Labelled dents, scratches, cracks, glass, lamps, tyres; check each licence before use |
| Fraud patterns | Kaggle vehicle insurance claim fraud datasets | Tabular claims with a fraud label; for the v3 ML model |
| Policies | Synthetic | 5 to 10 templates: comprehensive, third party only; varied excess and exclusions |
| Claim files and statements | Synthetic, LLM-generated | Includes planted inconsistencies and missing items |
| Police reports | Synthetic | Some consistent with statements, some not |
| Repair prices | Synthetic parts and labour tables | Replace with real parts and labour data if available |
| FNOL conversations (v2) | Synthetic | Covers routing edge cases |

**Golden set.** 100 complete claim files, each with an expected decision, settlement amount, coverage result, liability split and expected flags. A 30-claim subset runs on GPT-5 mini before milestones and after prompt changes; the full set runs before each public demo.

**Edge cases the golden set must include**

- Driver not named on the policy
- Damage older than the reported accident
- Claim filed after the reporting deadline
- Total loss: repair cost above vehicle value
- Injury mentioned in passing
- Workshop quote far above the estimate
- Third-party details missing or contradictory

## Evaluation and success metrics

The MVP ships when every hard gate passes on the golden set; quality targets are set after the first baseline run.

| Metric | Measured on | Target |
| --- | --- | --- |
| Settlement arithmetic correct | Golden set | 100% (hard gate) |
| Numbers in decision file match tool outputs | Golden set | 100% (hard gate) |
| Quoted evidence exists in source | Golden set | 100% (hard gate) |
| Injury claims routed to a person | Routing tests (v2) | 100% recall (hard gate) |
| Coverage result correct | Planted policy edge cases | Set after baseline |
| Damaged parts identified | CarDD labels | Set after baseline |
| Repair estimate within tolerance | Golden set | Within an agreed percentage of the answer key |
| Planted fraud inconsistencies detected | Golden set | Set after baseline |
| False fraud flag rate | Golden set | Set after baseline; too many flags get ignored |
| Adjuster acceptance without edits | Pilot | Set with the claims team |
| Time from complete file to decision-ready | Pilot | Hours, not days |

Every run is traced in OpenTelemetry with cost and latency per agent, so quality, cost and speed are compared on the same runs.

## Technology stack

The stack stays within .NET, React and Azure, hosted on free tiers for the portfolio build; AKS is the target if the project moves to production.

| Layer | Portfolio choice | Production target |
| --- | --- | --- |
| Agent orchestration | Microsoft Agent Framework (.NET 10): concurrent, sequential and handoff workflows | Same |
| Long-running claims (v3) | Workflow checkpoints stored in Postgres | Agent Framework Durable extension |
| Models | GPT-5 mini for every agent; Ollama locally for prompt iteration | Larger model for damage, liability, aggregation and writing, in the insurer's region |
| Damage vision | GPT-5 mini vision | Trained damage detector |
| Documents | Synthetic text and PDF; Document Intelligence free tier for a few scans | Azure Document Intelligence |
| Fraud score (v3) | LightGBM exported to ONNX, run in the .NET service | Same, served as an API |
| Storage | Neon Postgres, Free plan | Azure Database for PostgreSQL |
| Tools and integrations | MCP servers over mock policy, pricing and claims data | MCP servers over real systems |
| Frontend | React with AG-UI on Azure Static Web Apps, Free plan | Same, inside the claims platform |
| Hosting | Azure Container Apps, consumption plan, scale to zero | Azure Kubernetes Service |
| Observability | OpenTelemetry to Langfuse Cloud, Hobby plan | Self-hosted Langfuse in region, plus Azure Monitor |

## Cost estimates

As a portfolio project this costs about USD 5 to 10 a month while developing, plus about USD 5 once for synthetic data, and about USD 5 a month for a live demo. Everyday smoke tests run on a local model; GPT-5 mini runs only for quality checks, and everything else uses free tiers. Figures are approximate USD list prices as of December 2026.

### Cheapest setup

| Need | Choice | Approx. USD per month |
| --- | --- | --- |
| Models | GPT-5 mini on Azure OpenAI (Global Standard) for every agent | Pay per token, no standing fee |
| Smoke tests and prompt iteration | Local model through Ollama | 0 |
| Documents | Synthetic claim files generated as text and PDF; the vision model reads damage photos; Document Intelligence free tier (500 pages a month) only for a few scanned samples | 0 |
| Backend and agents | Azure Container Apps, consumption plan, scale to zero | 0 within the monthly free grant |
| Frontend | Azure Static Web Apps, Free plan | 0 |
| Database | Neon Postgres, Free plan | 0 |
| Container images | GitHub Container Registry | 0 |
| Photos and documents | Azure Blob Storage | under 1 |
| Secrets | Container Apps secrets instead of Key Vault | 0 |
| LLM tracing and evaluation scores | Langfuse Cloud, Hobby plan | 0 |

The free allowances that make this work: Container Apps gives 180,000 vCPU-seconds, 360,000 GiB-seconds and 2 million requests per subscription each month; Neon Free gives 1 GB of storage and 100 compute-hours per project and scales to zero after 5 minutes idle; Static Web Apps Free includes 100 GB of bandwidth a month; Langfuse Hobby includes 50,000 units, 30 days of data and 2 users. The trade-off is a cold start of a few seconds on the first request after the demo has been idle. AKS stays the production target, not the portfolio host.

### Cost per claim

One claim through the MVP flow costs about USD 0.06 with GPT-5 mini (USD 0.25 input and USD 2.00 output per million tokens), including 30% for retries.

| Step | Input tokens | Output tokens | Approx. USD |
| --- | --- | --- | --- |
| Coverage, repair cost, fraud signals (3 agents) | 45,000 | 4,500 | 0.020 |
| Damage, 6 photos | 12,000 | 1,500 | 0.006 |
| Liability | 15,000 | 1,500 | 0.007 |
| Assessment aggregator | 12,000 | 2,000 | 0.007 |
| Recommendation writer | 10,000 | 2,000 | 0.007 |

### Monthly estimate

| Item | Development | Live demo |
| --- | --- | --- |
| Smoke tests on every change | 0: local model through Ollama | 0 |
| Golden set on GPT-5 mini | about 4: 30 claims, up to 4 runs a month, Batch API at USD 0.03 a claim | 0 |
| Spot checks on GPT-5 mini | about 3: 50 claims at USD 0.06 | 0 |
| Demo claims | 0 | about 3: 50 claims at USD 0.06 |
| Hosting, database, frontend | 0: Docker on a laptop | 0: free tiers |
| Storage and logs | 0 | 1 to 2 |
| Langfuse | 0: about 12,000 units | 0: about 1,250 units |
| Synthetic data generation | about 5, one-off | 0 |
| **Total** | **about 5 to 10 a month, plus 5 once** | **about 5** |

A local model scores differently from GPT-5 mini, so a result only counts once it has been confirmed on GPT-5 mini. The full 100-claim golden set runs once before each public demo, for about USD 3.

### Why Langfuse stays

Langfuse is the one observability tool in the design, on its free Hobby plan. Agent Framework emits OpenTelemetry traces; Langfuse shows each claim as a trace of every agent's prompt, output, tokens and cost, and stores golden-set scores so runs can be compared after each prompt or model change. That also covers what Application Insights would add here, so the project does not use Application Insights. Development and demo together produce about 13,000 units a month, well under the 50,000 limit, and the data is synthetic, so Langfuse Cloud's US, EU and Japan regions are acceptable.

### Keeping it cheap

- Azure budget alert at USD 15 a month on the subscription.
- Smoke tests on a local Ollama model for every change; GPT-5 mini only for quality checks.
- A 30-claim golden set on GPT-5 mini before milestones and after prompt changes, through the Batch API, which is half price.
- Cached responses: reuse an agent's last output when its prompt and input have not changed.
- GitHub Models' free, rate-limited tier for early prototyping, within its current limits.
- Low reasoning effort and a maximum output length on every GPT-5 mini call.
- Rate limit on the public demo, for example 20 claims a day, so visitors cannot run up the bill.

Sources: [Azure OpenAI pricing](https://azure.microsoft.com/pricing/details/azure-openai/), [Container Apps billing](https://learn.microsoft.com/azure/container-apps/billing), [Static Web Apps quotas](https://learn.microsoft.com/azure/static-web-apps/quotas), [Neon Free plan limits](https://neon.com/faqs/free-plan-limits-and-quotas), [Langfuse pricing](https://langfuse.com/pricing).

## Delivery plan

The MVP takes three sprints and is built around the concurrent assessment phase; intake and repair tracking follow once the MVP gate passes. Sprint length and team size are still to be agreed.

*Diagram: MVP in three sprints, then intake and tracking (delivery plan · 4 phases, 2 gates)*

The MVP gate requires every hard gate in the evaluation table to pass on the golden set. The pilot gate requires the claims team to sign off on adjuster acceptance and turnaround targets using anonymised real claims.

## Risks and open questions

The largest risk is synthetic data hiding how messy real claims are; a small sample of anonymised real claims early on reduces it most.

| Risk | Impact | Mitigation |
| --- | --- | --- |
| Synthetic data too clean | High scores that do not hold in a pilot | Add 20 to 50 anonymised real claims before the pilot |
| Vision misreads damage | Wrong repair estimate | Adjuster sees the photos beside each finding; confidence shown |
| Fraud flags biased | Unfair treatment of some customers | Proxy review of features; flag-rate monitoring by group |
| Too many fraud flags | Adjusters ignore them | Track false flag rate; tune thresholds |
| LLM invents a number or quote | Wrong decision file | Hard gates on number tracing and quote verification |
| Policy wording not encoded as rules | Coverage errors | LLM flags uncovered wording for the adjuster; rules file grows over time |
| Model or API cost per claim | Unviable at volume | Smaller models for extraction; cost tracked per agent |

**Open questions**

- [ ] Which insurer or business unit sponsors the pilot, and which claim types are in it?
- [ ] Can we obtain anonymised real claims and policy wordings for testing?
- [ ] Which parts and labour pricing source is authoritative?
- [ ] Where does the adjuster workbench live: standalone, or inside the existing claims system?
- [ ] What turnaround and acceptance targets does the claims team want?
- [ ] Which regulatory and data protection reviews are needed before a pilot?
