<!--
  Sync Impact Report

  Version change: (template) → 1.0.0

  Principles:
    - Section "Core Principles":
        • I. Spec-Driven Development (new)
        • II. Clean Architecture & DDD (new)
        • III. CQRS with MediatR (new)
        • IV. Vertical Slices & DTOs (new)
        • V. Event-Driven Reliability (new)
    - Section "AI Integration & Intelligence" (new)
    - Section "Quality Gates" (new)
  Added sections: AI Integration & Intelligence, Quality Gates
  Removed sections: none

  Templates requiring updates:
    ✅ .specify/templates/plan-template.md — Constitution Check section reads dynamically; no change needed
    ✅ .specify/templates/spec-template.md — No constitution-specific references; no change needed
    ✅ .specify/templates/tasks-template.md — No constitution-specific references; no change needed
    ✅ .specify/templates/checklist-template.md — No constitution-specific references; no change needed
    ✅ .opencode/commands/ — All commands load constitution dynamically at runtime; no hardcoded references

  Follow-up TODOs: none
-->

# Rivalscope Constitution

## Core Principles

### I. Spec-Driven Development

The spec is the executable source of truth. No ad-hoc prompting or
implementation before spec, plan, and tasks are approved. Every requirement
has a traceable ID (REQ-MSP08-n). Code and tests derive from the spec, and
every change is validated against it in CI. The spec governs — deviations
must be documented and approved.

### II. Clean Architecture & DDD

Strict dependency rule: Domain ← Application ← Infrastructure ← WebApi.
Inner layers MUST NOT depend on outer layers. Bounded contexts define
service boundaries with ubiquitous language per context. Anti-corruption
layers protect the domain from external models (LLM SDKs, third-party APIs,
scraping libraries). Architecture boundaries are enforced with ArchUnitNET
/ solution layering tests in CI.

### III. CQRS with MediatR

All application requests flow through MediatR pipelines. Commands mutate
state with invariant enforcement; queries read from denormalized,
cache-friendly read models. Every handler returns `Result<T>`. Pipeline
behaviors handle cross-cutting concerns: validation, logging, performance
monitoring, transaction/outbox wrapping, caching, and AI guardrails.
Controllers are thin — logic belongs in handlers.

### IV. Vertical Slices & DTOs

Each feature is self-contained: handler, validator, and endpoint owned by
one feature folder. Features must be independently testable and deployable.
All request and response models are C# records. FluentValidation validates
every request. Endpoints only handle HTTP mapping — no business logic.

### V. Event-Driven Reliability

Integration events drive cross-service communication, published via the
transactional outbox pattern for exactly-once-effect delivery. Domain events
capture state changes within a bounded context. All consumers MUST be
idempotent. Dead-letter queues handle poison messages. Sagas / process
managers coordinate multi-step, cross-service workflows.

## AI Integration & Intelligence

AI amplifies software engineering, it does not replace it. Better context
beats bigger models. All AI outputs MUST be grounded with citations and
pass evaluation thresholds before being surfaced. Guardrails (prompt-injection
defense, PII redaction, output safety checks) wrap every AI call. MCP is
the standard integration layer for exposing and consuming AI agent tools.
RAG is treated as the product — retrieval quality, not model choice, is the
competitive edge. Eval harnesses gate every AI change in CI.

## Quality Gates

- Performance budgets: API reads p95 < 200 ms, writes p95 < 400 ms,
  AI first-token < 1.5 s, grounded answer < 6 s
- All acceptance criteria (Section 4.3 of PRD) pass in CI
- Security scans (SAST, SCA, secret scanning) pass before deploy
- Tenant-isolation tests pass on every PR
- AI evaluation thresholds (relevance, faithfulness, task success) gate
  every AI-related change
- Observability (distributed traces, metrics, structured logs) is required
  for every service
- No secrets in code or images; vault-backed secrets only

## Governance

The constitution supersedes all other development practices. Amendments
require documented rationale, version bump, and migration plan. All PRs
and reviews MUST verify constitution compliance. Complexity that violates
a principle MUST be justified in the plan.md Complexity Tracking section.

- **Versioning**: MAJOR for incompatible principle changes or removals;
  MINOR for new principles or materially expanded guidance; PATCH for
  clarifications, wording, or non-semantic refinements.
- **Review**: Every PR must declare which principles it touches and how
  it satisfies them. Failing gates blocks merge.

**Version**: 1.0.0 | **Ratified**: 2026-06-29 | **Last Amended**: 2026-06-29
