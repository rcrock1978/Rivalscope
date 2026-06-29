# Tasks: Rivalscope — Competitive Intelligence Platform

**Input**: Design documents from `specs/001-rivalscope-foundation/`

**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to (US1–US5)
- Include exact file paths in descriptions

## Path Conventions

```
src/
├── Rivalscope.Domain/
├── Rivalscope.Application/Features/{Feature}/
├── Rivalscope.Infrastructure/
├── Rivalscope.WebApi/
├── Rivalscope.BlazorUi/
└── Rivalscope.AiService/     (Python)

tests/
├── Rivalscope.Domain.Tests/
├── Rivalscope.Application.Tests/
├── Rivalscope.Infrastructure.Tests/
├── Rivalscope.WebApi.Tests/
├── Rivalscope.Integration.Tests/
└── Rivalscope.AiService.Tests/
```

---

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Project initialization, tooling, and solution structure

- [x] T001 Create .NET 10 solution with Clean Architecture project structure in src/
- [x] T002 [P] Create Blazor PWA front-end project in src/Rivalscope.BlazorUi/
- [x] T003 [P] Create Python AI service project structure in src/Rivalscope.AiService/
- [x] T004 [P] Configure docker-compose.yml with PostgreSQL, Redis, and Azurite (for local ASB emulation)
- [x] T005 [P] Add NuGet packages: MediatR, FluentValidation, EF Core + Npgsql, MassTransit.ASB, Polly, Serilog, OpenTelemetry
- [x] T006 [P] Add Python dependencies: fastapi, uvicorn, httpx, beautifulsoup4, langchain, openai, qdrant-client

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Core infrastructure that MUST be complete before ANY user story can be implemented

- [x] T007 Create Team and User entities in src/Rivalscope.Domain/Entities/
- [x] T008 Implement AuditableEntity base class with CreatedOn/UpdatedOn and AuditInterceptor in src/Rivalscope.Infrastructure/
- [x] T009 Configure EF Core DbContext with Npgsql, apply migrations, seed tenant and user schema in src/Rivalscope.Infrastructure/
- [x] T010 [P] Implement multi-tenant row-level security filter in EF Core (TeamId on every entity)
- [x] T011 [P] Configure MediatR with pipeline behaviors (Validation, Logging, Performance, Transaction/Outbox) in src/Rivalscope.Application/
- [x] T012 [P] Implement Result<T> return type pattern in src/Rivalscope.Domain/
- [x] T013 [P] Set up Serilog structured logging with OpenTelemetry tracing in src/Rivalscope.WebApi/
- [x] T014 [P] Configure MassTransit with Azure Service Bus and transactional outbox in src/Rivalscope.Infrastructure/
- [x] T055 [P] Implement role/permission management service (Admin, Editor, Viewer) in src/Rivalscope.Application/
- [x] T056 [P] Implement AI guardrail middleware (prompt-injection detection, PII redaction, output safety checks) in src/Rivalscope.Infrastructure/

---

## Phase 3: User Story 1 — Register & Manage Competitor Sources (Priority: P1) 🎯 MVP

**Goal**: Users with Admin/Editor role can register competitors with sources, manage source lifecycle, and the system persists them with tenant isolation.

**Independent Test**: Register a competitor with 3 sources, update one source URL, pause and resume a source, remove a source — all operations return correct responses and persist across restarts.

### Implementation for User Story 1

- [x] T015 [P] [US1] Create Competitor aggregate root in src/Rivalscope.Domain/Entities/Competitor.cs
- [x] T016 [P] [US1] Create Source entity in src/Rivalscope.Domain/Entities/Source.cs
- [x] T017 [P] [US1] Create RegisterCompetitor command, handler, validator in src/Rivalscope.Application/Features/SourceRegistry/
- [x] T018 [P] [US1] Create UpdateSource, PauseSource, ResumeSource, RemoveSource handlers in src/Rivalscope.Application/Features/SourceRegistry/
- [x] T019 [P] [US1] Create ListCompetitors and GetCompetitor queries in src/Rivalscope.Application/Features/SourceRegistry/
- [x] T020 [US1] Implement Minimal API endpoints for competitor and source CRUD in src/Rivalscope.WebApi/Endpoints/
- [x] T021 [P] [US1] Create Blazor competitor management page (list, register, edit) in src/Rivalscope.BlazorUi/Pages/
- [x] T022 [US1] Add role-based authorization (Admin/Editor gate) on mutation endpoints in src/Rivalscope.WebApi/

**Checkpoint**: A user can register, view, update, pause, and remove competitor sources via API and web UI.

---

## Phase 4: User Story 2 — Detect & Score Changes (Priority: P1)

**Goal**: The system automatically monitors active sources, detects content changes, assigns significance scores, and incorporates user feedback.

**Independent Test**: Activate a source, wait for a monitoring cycle to detect a change, verify a ChangeEvent is created with score. Provide feedback and confirm it is recorded.

### Implementation for User Story 2

- [x] T023 [P] [US2] Create ChangeEvent aggregate root in src/Rivalscope.Domain/Entities/ChangeEvent.cs
- [x] T024 [P] [US2] Create SourceMonitorService for content fetching and diffing in src/Rivalscope.Application/Features/ChangeDetection/
- [x] T025 [P] [US2] Create ScoreChange command and significance scoring handler in src/Rivalscope.Application/Features/ChangeDetection/
- [x] T026 [P] [US2] Create ChangeDetectedIntegrationEvent and publish via MassTransit in src/Rivalscope.Application/Features/ChangeDetection/
- [x] T027 [US2] Create background worker for periodic source monitoring in src/Rivalscope.Infrastructure/BackgroundJobs/
- [x] T028 [P] [US2] Create GetRecentChanges query endpoint in src/Rivalscope.WebApi/Endpoints/
- [x] T029 [P] [US2] Create SubmitChangeFeedback command and handler in src/Rivalscope.Application/Features/ChangeDetection/
- [x] T057 [US2] Create feedback-to-scoring retraining pipeline (incorporates user feedback into model improvement) in src/Rivalscope.Application/Features/ChangeDetection/
- [x] T030 [US2] Create Blazor changes view (list, filter by score, feedback buttons) in src/Rivalscope.BlazorUi/Pages/

**Checkpoint**: Changes are detected, scored, and visible in the UI. Users can provide feedback.

---

## Phase 5: User Story 3 — Briefings & Alerts (Priority: P2)

**Goal**: Users can request briefings and configure Slack/email alerts for meaningful changes. Alerts are delivered within 5 minutes.

**Independent Test**: Request a briefing for a competitor with known changes — verify the summary is generated. Configure a Slack alert, trigger a change, and confirm delivery.

### Implementation for User Story 3

- [x] T031 [P] [US3] Create Briefing aggregate root in src/Rivalscope.Domain/Entities/Briefing.cs
- [x] T032 [P] [US3] Create GenerateBriefing command, handler (calls AI summarization), and validator in src/Rivalscope.Application/Features/Briefings/
- [x] T033 [P] [US3] Create AlertConfig entity and SetAlertConfig/ListAlertConfigs handlers in src/Rivalscope.Application/Features/Briefings/
- [x] T034 [US3] Implement Slack and email alert delivery adapters in src/Rivalscope.Infrastructure/Adapters/
- [x] T035 [P] [US3] Create GET /api/v1/competitors/{id}/briefings and POST /api/v1/briefings/{id} endpoints in src/Rivalscope.WebApi/
- [x] T036 [US3] Create Blazor briefing view and alert configuration page in src/Rivalscope.BlazorUi/Pages/
- [x] T037 [US3] Wire up BriefingGeneratedIntegrationEvent to trigger alert delivery in src/Rivalscope.Application/Features/Briefings/
- [x] T058 [US3] Add feedback analytics and relevance metrics endpoint (measures SC-003: alert relevance rate) in src/Rivalscope.WebApi/

**Checkpoint**: Users can generate briefings and receive alerts on configured channels.

---

## Phase 6: User Story 4 — Pricing & Feature Diff History (Priority: P2)

**Goal**: Users can view a chronological timeline of pricing and feature changes per competitor.

**Independent Test**: After changes exist for a competitor's pricing page, view the pricing history timeline with before/after values and dates.

### Implementation for User Story 4

- [x] T038 [P] [US4] Create GetPricingHistory query handler (filters ChangeEvents by source type and field) in src/Rivalscope.Application/Features/PricingHistory/
- [x] T039 [P] [US4] Create GetFeatureDiffHistory query handler in src/Rivalscope.Application/Features/PricingHistory/
- [x] T040 [P] [US4] Create pricing history API endpoints in src/Rivalscope.WebApi/Endpoints/
- [x] T041 [US4] Create Blazor pricing and feature diff timeline view in src/Rivalscope.BlazorUi/Pages/

**Checkpoint**: Users can view a chronological diff history for pricing and features.

---

## Phase 7: User Story 5 — Auto-Update Battlecards (Priority: P3)

**Goal**: Battlecards auto-update from the latest intelligence. Users can review changes and revert sections.

**Independent Test**: After changes and briefings exist, view the battlecard with latest data. Trigger a new meaningful change and verify the battlecard updates. Revert to a previous version.

### Implementation for User Story 5

- [x] T042 [P] [US5] Create Battlecard aggregate root with versioned sections in src/Rivalscope.Domain/Entities/Battlecard.cs
- [x] T043 [US5] Create UpdateBattlecard command and auto-update handler (triggered by BriefingGenerated event) in src/Rivalscope.Application/Features/Battlecards/
- [x] T044 [P] [US5] Create GetBattlecard query and RevertBattlecard command with version history in src/Rivalscope.Application/Features/Battlecards/
- [x] T045 [P] [US5] Create battlecard API endpoints in src/Rivalscope.WebApi/Endpoints/
- [x] T046 [US5] Create Blazor battlecard view with version history and revert in src/Rivalscope.BlazorUi/Pages/

**Checkpoint**: Battlecards auto-update, display latest intelligence, and support rollback.

---

## Phase 8: Polish & Cross-Cutting Concerns

**Purpose**: Production hardening and cross-cutting quality

- [x] T047 [P] Add ArchUnitNET architecture tests enforcing Clean Architecture dependency rules in tests/Rivalscope.Domain.Tests/
- [x] T048 [P] Add tenant-isolation integration tests in tests/Rivalscope.Integration.Tests/
- [x] T049 [P] Implement OutboxMessage table, dispatcher background service, and cleanup job in src/Rivalscope.Infrastructure/
- [x] T050 [P] Add AuditLog append-only event sourcing for all state-changing operations in src/Rivalscope.Infrastructure/
- [x] T051 [P] Configure OpenTelemetry metrics and distributed tracing for all services in src/Rivalscope.WebApi/
- [x] T052 [P] Add health check endpoint with DB, message bus, and AI service probes in src/Rivalscope.WebApi/
- [x] T053 [P] Add rate limiting, request validation, and security headers middleware in src/Rivalscope.WebApi/
- [x] T054 Validate all API endpoints against contract/quickstart scenarios in tests/Rivalscope.Integration.Tests/
- [x] T059 [P] Add load and resilience testing (validates SC-007: 99.9% uptime) in tests/Rivalscope.Integration.Tests/
- [x] T060 [P] Add autonomous workflow failure monitoring and alerting (monitors FR-014: autonomous operation) in src/Rivalscope.Infrastructure/

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies — start immediately
- **Foundational (Phase 2)**: Depends on Phase 1 — BLOCKS all user stories
- **US1 (Phase 3)**: Depends on Phase 2 — no story dependencies
- **US2 (Phase 4)**: Depends on Phase 2 + US1 (needs active sources to monitor)
- **US3–US5 (Phases 5–7)**: Depend on Phase 2 + US2 (need change events)
- **Polish (Phase 8)**: Depends on all prior phases

### Within Each User Story

- Models before services
- Services before endpoints
- Core implementation before UI
- [P] tasks within a story can run in parallel

### Parallel Opportunities

- All [P] tasks in Setup can run in parallel
- All [P] tasks in Foundational can run in parallel
- Models within a story ([P]) can run in parallel
- US3, US4, and US5 have no dependency on each other and can run in parallel once Phase 2 + US2 complete

---

## Implementation Strategy

### MVP (Phase 1 + 2 + 3 — User Story 1 Only)

1. Complete Phase 1: Setup
2. Complete Phase 2: Foundational
3. Complete Phase 3: US1 — Source Registry (MVPs register and manage competitors)
4. **STOP and VALIDATE**: Test US1 independently

### Incremental Delivery

1. Phase 1 + 2 → Foundation ready
2. + Phase 3 (US1) → MVP: User can manage sources
3. + Phase 4 (US2) → Changes detected and scored automatically
4. + Phase 5 (US3) → Briefings and alerts working
5. + Phase 6 (US4) → History timeline available
6. + Phase 7 (US5) → Battlecards auto-updating
7. + Phase 8 → Production-ready

---

## Phase 9: Convergence

**Purpose**: Close gaps identified after initial implementation — incomplete features, missing consumers, and partial implementations.

**HIGH priority first:**

- [x] T061 Implement feedback-to-scoring retraining pipeline (processes user feedback to adjust scoring model weights) per FR-005 in src/Rivalscope.Application/Features/ChangeDetection/ (missing)
- [x] T062 Add MassTransit consumer for ChangeDetectedIntegrationEvent that triggers Slack/Email alert delivery via SlackAlertAdapter and EmailAlertAdapter per FR-008 in src/Rivalscope.Application/Features/ChangeDetection/ (partial)
- [x] T063 [P] Resolve user role from JWT claims (sub, role claims) instead of hardcoded Editor in CompetitorEndpoints.cs per FR-ROLE-002 in src/Rivalscope.WebApi/ (partial)
- [x] T064 [P] Implement PII redaction and output safety content checks in AiGuardrailMiddleware per Constitution AI Integration section in src/Rivalscope.Infrastructure/Middleware/ (partial)
- [x] T065 [P] Wire up IPublishEndpoint in OutboxDispatcher to actually publish deserialized messages via MassTransit per plan: outbox in src/Rivalscope.Infrastructure/Messaging/ (partial)
- [x] T066 [P] Add BattlecardVersion table and save snapshot on each Update; fix RevertBattlecardHandler to load existing entity and restore prior sections per FR-011 in src/Rivalscope.Domain/Entities/ (partial)
- [x] T067 [P] Replace static "Content changed" string with real text diff algorithm (e.g., difflib-style Myers diff) in SourceMonitorService.ComputeDiff per FR-003 in src/Rivalscope.Application/Features/ChangeDetection/ (partial)

---

## Phase 10: Convergence

**Purpose**: Close remaining gaps — operational monitoring, production hardening, and missing entities.

**HIGH priority first:**

- [ ] T068 Implement autonomous workflow failure monitoring in WorkflowMonitor per FR-014 in src/Rivalscope.Infrastructure/BackgroundJobs/WorkflowMonitor.cs (partial)
- [ ] T069 [P] Implement real ArchUnitNET architecture tests enforcing Clean Architecture dependency rules per T047 in tests/Rivalscope.Domain.Tests/ArchitectureTests.cs (partial)
- [ ] T070 [P] Implement real tenant-isolation integration tests per T048 in tests/Rivalscope.Integration.Tests/TenantIsolationTests.cs (partial)
- [ ] T071 [P] Implement real load and resilience testing validating SC-007 per T059 in tests/Rivalscope.Integration.Tests/LoadResilienceTests.cs (partial)
- [ ] T072 [P] Wire up OpenTelemetry metrics and distributed tracing in Program.cs per T051 and plan: observability in src/Rivalscope.WebApi/ (partial)
- [ ] T073 [P] Implement Redis caching layer using IDistributedCache per plan: storage decision in src/Rivalscope.Infrastructure/ (partial)
- [ ] T074 [P] Create Kubernetes deployment manifests (deployments, services, ingress) per plan: target platform in k8s/ (missing)
- [ ] T075 [P] Create AlertDelivery entity to log sent alerts per data-model.md in src/Rivalscope.Domain/Entities/ (missing)
- [ ] T076 [P] Add SourceIds field to Briefing entity per data-model.md in src/Rivalscope.Domain/Entities/Briefing.cs (partial)
- [ ] T077 [P] Add outbox cleanup background service for processed messages per T049 in src/Rivalscope.Infrastructure/Messaging/ (partial)
- [ ] T078 [P] Add __main__.py entry point for python -m app execution per plan: project structure in src/Rivalscope.AiService/app/ (missing)
