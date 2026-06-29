# Implementation Plan: Rivalscope — Competitive Intelligence Platform

**Branch**: (none) | **Date**: 2026-06-29 | **Spec**: `specs/001-rivalscope-foundation/spec.md`

**Input**: Feature specification from `specs/001-rivalscope-foundation/spec.md`

**Note**: This template is filled in by the `/speckit.plan` command. See `.specify/templates/plan-template.md` for the execution workflow.

## Summary

A multi-tenant competitive intelligence platform that monitors competitor
sources (web pages, RSS, social feeds), detects meaningful changes with
significance scoring, generates briefings and battlecards, and delivers
alerts via Slack/email. Built as a distributed .NET 10 system with a Python
AI service.

## Technical Context

**Language/Version**: .NET 10 / C# 13 (core services) + Python 3.12 (AI
inference, RAG, agents)

**Primary Dependencies**:
- ASP.NET Core Minimal APIs, MediatR, FluentValidation
- Entity Framework Core + Npgsql
- MassTransit with Azure Service Bus
- Semantic Kernel (.NET) + LangChain/LlamaIndex (Python)
- Polly (resilience), Serilog (logging), OpenTelemetry (observability)

**Storage**: PostgreSQL (primary operational store), Qdrant (vector
store), Redis (cache)

**Testing**: xUnit + FluentAssertions (.NET), pytest (Python),
ArchUnitNET (architecture tests)

**Target Platform**: Linux containers (Docker), orchestrated on
Kubernetes (AKS)

**Project Type**: Distributed web service / microservices

**Performance Goals**:
- API reads: p95 < 200 ms
- API writes: p95 < 400 ms
- AI first-token: < 1.5 s, grounded answer < 6 s
- Alert delivery: within 5 min of detection

**Front-end**: Blazor (WebAssembly + Server hybrid, PWA-capable)

**Constraints**: Multi-tenant isolation (row-level security + tenant
key), all events via outbox pattern, idempotent consumers, AI guardrails
on every LLM call

**Scale/Scope**: Teams of 2–20 users, 1–15 competitors per team, up to
5 sources per competitor, 12-month change history retention

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

### Pre-Design Evaluation

| Principle | Status | Justification |
|-----------|--------|---------------|
| I. Spec-Driven Development | ✅ PASS | Spec exists, approved, and all requirements are traceable. |
| II. Clean Architecture & DDD | ✅ PASS | Architecture enforces strict dependency rule; bounded contexts defined in spec. |
| III. CQRS with MediatR | ✅ PASS | Commands and queries are separated; MediatR pipelines planned. |
| IV. Vertical Slices & DTOs | ✅ PASS | Feature ownership boundary per vertical slice. |
| V. Event-Driven Reliability | ✅ PASS | Integration events + outbox pattern planned. |
| AI Integration & Intelligence | ✅ PASS | AI guardrails, grounding, eval thresholds planned. |
| Quality Gates | ✅ PASS | Performance budgets and security gates defined in spec. |

No unjustified violations. Gate passes.

## Project Structure

### Documentation (this feature)

```text
specs/001-rivalscope-foundation/
├── plan.md              # This file (/speckit.plan command output)
├── research.md          # Phase 0 output (/speckit.plan command)
├── data-model.md        # Phase 1 output (/speckit.plan command)
├── quickstart.md        # Phase 1 output (/speckit.plan command)
├── contracts/           # Phase 1 output (/speckit.plan command)
└── tasks.md             # Phase 2 output (/speckit.tasks command - NOT created by /speckit.plan)
```

### Source Code (repository root)

```text
src/
├── Rivalscope.Domain/           # Entities, aggregates, value objects, domain events
├── Rivalscope.Application/      # Commands, queries, handlers, DTOs, ports
│   └── Features/
│       ├── SourceRegistry/      # US1 — Register & manage competitor sources
│       ├── ChangeDetection/     # US2 — Detect & score changes
│       ├── Briefings/           # US3 — Briefings & alerts
│       ├── PricingHistory/      # US4 — Pricing & feature diff history
│       └── Battlecards/         # US5 — Auto-update battlecards
├── Rivalscope.Infrastructure/   # EF Core, message bus, caching, AI adapters
├── Rivalscope.WebApi/           # ASP.NET Minimal API endpoints, middleware
├── Rivalscope.BlazorUi/         # Blazor PWA front-end
└── Rivalscope.AiService/        # Python AI inference service (separate container)

tests/
├── Rivalscope.Domain.Tests/
├── Rivalscope.Application.Tests/
├── Rivalscope.Infrastructure.Tests/
├── Rivalscope.WebApi.Tests/
├── Rivalscope.Integration.Tests/
└── Rivalscope.AiService.Tests/  # pytest
```

**Structure Decision**: Multi-project .NET solution following Clean
Architecture (Domain → Application → Infrastructure → WebApi) plus a
separate Python AI service. Each bounded context (Source Registry, Change
Detection, Briefings, Alerting) maps to a subdirectory
under `Application/Features/`. Briefings and alerts are merged into
a single feature folder for MVP (Phase 5); can be split if the
Alerting context grows independently.

## Complexity Tracking

> **Fill ONLY if Constitution Check has violations that must be justified**

No violations. Section left empty.
