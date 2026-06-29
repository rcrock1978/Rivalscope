# Rivalscope — Competitive Intelligence Platform

**Document Version**: 1.0 | **Date**: 2026-06-29 | **Status**: MVP Complete

---

## Table of Contents

1. [Executive Summary](#1-executive-summary)
2. [The Problem](#2-the-problem)
3. [What Rivalscope Does](#3-what-rivalscope-does)
4. [User Stories & Capabilities](#4-user-stories--capabilities)
5. [System Architecture](#5-system-architecture)
6. [Data Model](#6-data-model)
7. [Workflow & Flow Charts](#7-workflow--flow-charts)
8. [Tech Stack](#8-tech-stack)
9. [Project Structure](#9-project-structure)
10. [Getting Started](#10-getting-started)
11. [API Reference](#11-api-reference)
12. [Deployment](#12-deployment)
13. [Performance & SLA Targets](#13-performance--sla-targets)
14. [Security & Compliance](#14-security--compliance)

---

## 1. Executive Summary

Rivalscope is a **multi-tenant competitive intelligence platform** that automatically monitors competitor websites, pricing pages, changelogs, and social feeds — detects meaningful changes, scores their significance, generates concise briefings, and delivers real-time alerts via Slack or email.

Built for **product marketers, competitive analysts, and product managers** in teams of 2–20 users who need to track 1–15 competitors each, Rivalscope eliminates the manual, error-prone process of checking competitor sites and replaces it with an automated intelligence pipeline.

**Key facts:**
- Monitoring cycles every 15 minutes
- Alerts delivered within 5 minutes of detection
- AI-powered significance scoring (OpenAI GPT-4o-mini)
- Multi-tenant isolation — each team sees only their own data
- Battlecards auto-update from the latest intelligence

---

## 2. The Problem

### Before Rivalscope

Product teams typically track competitors through:

| Method | Problem |
|--------|---------|
| Manual site checks | Time-consuming, inconsistent, easy to miss changes |
| RSS feeds | Declining support, no scoring, no prioritization |
| Spreadsheets | Stale data, no automation, single point of failure |
| Generic alert tools | No competitive context, noisy, high false-positive rate |

**The core challenge**: A product marketer monitoring 5 competitors across 3 sources each (pricing page, changelog, social feed) needs to check **15 sources daily**. When a competitor silently launches a new feature or changes pricing, the team may not discover it for days or weeks.

### The Cost of Missed Intelligence

- **Pricing changes** go unnoticed — sales teams quote outdated prices
- **Feature releases** are discovered reactively — marketing can't position against them
- **Strategic moves** (new segments, partnerships) are missed — leadership makes decisions with incomplete data
- **Manual effort** consumes 5–10 hours/week per analyst on competitive tracking

---

## 3. What Rivalscope Does

Rivalscope is an **automated competitive intelligence pipeline**:

```
Monitor → Detect → Score → Alert → Brief → Battlecard
```

| Phase | What Happens | Automation |
|-------|-------------|------------|
| **Monitor** | Fetches competitor sources at configurable intervals (default: every 6h, min: 15min) | Fully automated background worker |
| **Detect** | Computes SHA-256 hash of fetched content, compares against previous hash | Fully automated |
| **Score** | Analyzes content differences, assigns 0.0 (noise) to 1.0 (critical) significance score | AI-powered (OpenAI GPT-4o-mini or heuristic fallback) |
| **Alert** | Sends Slack message or email to configured channels for changes above threshold | Fully automated, within 5 minutes |
| **Brief** | Generates natural-language summary of meaningful changes for any time range | On-demand with AI summarization |
| **Battlecard** | Maintains a living competitive comparison document that auto-updates | Automatic, versioned, revertible |

### What It Is NOT

- ❌ Not a web scraper for competitive data at scale (designed for targeted monitoring)
- ❌ Not a social listening platform (initial release: web pages, RSS, JSON APIs)
- ❌ Not a replacement for human analysis (it surfaces changes — you interpret them)

---

## 4. User Stories & Capabilities

### User Story 1 — Register & Manage Competitor Sources (P1 — MVP)

*"As a product marketer, I want to register the websites and feeds of my competitors so that the system knows what to monitor."*

**Capabilities:**
- Register competitors with name, description, and 1+ source URLs
- Supported source types: `WebPage`, `RssFeed`, `SocialProfile`, `ApiEndpoint`
- Update source URLs, types, and fetch intervals
- Pause/resume monitoring per source
- Remove (archive) sources
- Role-based access: Admin/Editor can mutate, Viewer is read-only

**Lifecycle states:**
```
Draft → Active → Paused → Archived
```

### User Story 2 — Detect & Score Changes (P1 — Core)

*"As a product marketer, I want the system to automatically detect changes and surface only the meaningful ones."*

**Capabilities:**
- Background monitoring worker fetches all active sources every 15 minutes
- SHA-256 hash comparison detects if content changed
- Text diff algorithm highlights added, modified, and removed lines
- AI significance scoring (0.0–1.0) using OpenAI GPT-4o-mini
- Heuristic fallback scoring when no API key configured (based on diff ratio)
- Users can mark changes as Relevant/Irrelevant to provide feedback
- Feedback adjusts future scoring

### User Story 3 — Briefings & Alerts (P2)

*"As a product marketer, I want concise briefings and real-time alerts so I stay informed without constant dashboard checking."*

**Capabilities:**
- Generate on-demand briefings for any competitor and time range
- AI-powered natural-language summary of meaningful changes
- Configure per-user alert preferences per competitor
- Supported channels: Slack webhooks, email (SMTP)
- Per-competitor quiet hours and minimum significance thresholds
- Realtime, daily digest, or weekly digest schedules

### User Story 4 — Pricing & Feature History (P2)

*"As a product marketer, I want to see a timeline of pricing and feature changes to spot trends."*

**Capabilities:**
- Chronological timeline of detected changes per competitor
- Before/after content comparison for each change
- Filter by date range and minimum significance
- Feature diff extraction from change summaries

### User Story 5 — Auto-Update Battlecards (P3)

*"As a product marketer, I want battlecards to stay current automatically so my team always has accurate competitive positioning."*

**Capabilities:**
- Versioned battlecard documents per competitor (JSON sections)
- Auto-update triggered by new change events
- Manual update and section editing
- Version history with one-click revert
- Track what changed and when

---

## 5. System Architecture

### High-Level Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                     Web Browser (Blazor PWA)                 │
│                        :5080                                 │
└──────────────────────────┬──────────────────────────────────┘
                           │ HTTP REST
                           ▼
┌─────────────────────────────────────────────────────────────┐
│                   ASP.NET WebApi (Minimal APIs)              │
│                        :5000 / :8080                         │
│                                                              │
│  ┌─────────────┐  ┌──────────────┐  ┌──────────────────┐    │
│  │  Endpoints   │→ │  MediatR     │→ │  Pipeline         │    │
│  │  (REST API)  │  │  (CQRS)      │  │  Behaviors        │    │
│  └─────────────┘  └──────┬───────┘  │  • Validation      │    │
│                          │          │  • Logging         │    │
│                          ▼          │  • Operation Tag   │    │
│                   ┌──────────────┐  └──────────────────┘    │
│                   │  Handlers    │                          │
│                   │  (Commands/  │                          │
│                   │   Queries)   │                          │
│                   └──────┬───────┘                          │
│                          │                                  │
│        ┌─────────────────┼─────────────────┐                │
│        ▼                 ▼                 ▼                │
│  ┌──────────┐    ┌──────────────┐  ┌──────────────┐        │
│  │ Domain   │    │ Infrastructure│  │  Ports/Repos  │        │
│  │ Entities │    │ • EF Core     │  │  (Interfaces) │        │
│  │ Value    │    │ • MassTransit │  └──────────────┘        │
│  │ Objects  │    │ • Serilog     │                          │
│  └──────────┘    │ • Polly       │                          │
│                  │ • Redis       │                          │
│                  └──────┬───────┘                          │
└─────────────────────────┼───────────────────────────────────┘
                          │
          ┌───────────────┼───────────────────┐
          ▼               ▼                   ▼
    ┌──────────┐    ┌──────────┐    ┌──────────────┐
    │PostgreSQL│    │  Redis   │    │ Azure SB     │
    │ (Primary)│    │ (Cache)  │    │ (Events)     │
    └──────────┘    └──────────┘    └──────────────┘
          │
          ▼
    ┌──────────────────────────────────────────────┐
    │          Python AI Service (:8000)            │
    │  • FastAPI endpoints                         │
    │  • OpenAI GPT-4o-mini (summarization/score)   │
    │  • Qdrant vector store (RAG — future)        │
    └──────────────────────────────────────────────┘
```

### Clean Architecture Layers

```
┌──────────────────────────────────────────────────┐
│  Domain Layer (innermost — no dependencies)      │
│  • Entities: Competitor, Source, ChangeEvent,    │
│    Briefing, Battlecard, AlertConfig, User, Team │
│  • Value objects (planned)                       │
│  • ITenantScoped interface                       │
│  • Result<T> pattern                             │
├──────────────────────────────────────────────────┤
│  Application Layer (depends on Domain only)       │
│  • Commands & Queries (CQRS via MediatR)         │
│  • Handlers with ILogger<T> logging              │
│  • Pipeline behaviors: Validation, Logging, Op   │
│  • Port/Repository interfaces                    │
│  • DTOs & Response records                       │
├──────────────────────────────────────────────────┤
│  Infrastructure Layer (depends on Application)   │
│  • EF Core + Npgsql (PostgreSQL)                 │
│  • Repository implementations                    │
│  • MassTransit + Azure Service Bus               │
│  • Serilog file + console sinks                  │
│  • Slack & Email alert adapters                  │
│  • Background workers (Monitoring, Outbox)       │
│  • Tenant query interceptor                      │
│  • Audit interceptor                             │
├──────────────────────────────────────────────────┤
│  WebApi Layer (depends on Infrastructure)        │
│  • ASP.NET Minimal API endpoints                 │
│  • JWT Bearer authentication                     │
│  • Rate limiting, security headers               │
│  • Health checks, OpenTelemetry (config)         │
│  • Scalar API reference UI                       │
└──────────────────────────────────────────────────┘
```

### Event-Driven Architecture

```
┌──────────┐     ┌──────────────┐     ┌────────────────┐
│ Monitor  │────→│ OutboxMessage │────→│ ChangeDetected  │
│ Worker   │     │ Table (EF)   │     │ IntegrationEvent│
└──────────┘     └──────┬───────┘     └───────┬────────┘
                        │ Polls               │ Published via
                        │ every 30s           │ MassTransit
                        ▼                     ▼
                ┌──────────────┐     ┌────────────────┐
                │OutboxDispatcher│    │ChangeDetected   │
                │(Background    │    │Consumer         │
                │ Service)      │    │→ SlackAdapter   │
                └──────────────┘    │→ EmailAdapter   │
                                    └────────────────┘
```

---

## 6. Data Model

### Core Entities

```
Team (1) ──┬── (N) User
           │
           └── (N) Competitor ──┬── (N) Source
                                │
                                ├── (N) ChangeEvent
                                │
                                ├── (N) Briefing
                                │
                                └── (1) Battlecard ── (N) BattlecardVersion
```

| Entity | Description | Key Fields |
|--------|-------------|------------|
| **Team** | Tenant/Organization | Id, Name, Slug |
| **User** | Team member with role | Id, TeamId, Email, Role (Admin/Editor/Viewer) |
| **Competitor** | Tracked business entity | Id, TeamId, Name, LifecycleState |
| **Source** | Monitored URL/feed | Id, CompetitorId, Url, Type, FetchInterval, LifecycleState, Health, LastContentHash |
| **ChangeEvent** | A detected change | Id, SourceId, CompetitorId, TeamId, PreviousContent, CurrentContent, DiffSummary, SignificanceScore, UserFeedback |
| **Briefing** | Generated summary | Id, TeamId, CompetitorId, Title, Summary, TimeRangeStart, TimeRangeEnd, Status |
| **Battlecard** | Competitive comparison doc | Id, TeamId, CompetitorId, Version, SectionsJson, LastUpdatedAt |
| **AlertConfig** | Per-user alert preferences | Id, UserId, CompetitorId, ChannelsJson, DigestSchedule, MinSignificance, QuietHours |

### Multi-Tenant Isolation

Every entity that belongs to a team implements `ITenantScoped` with a `TeamId` property. An EF Core `IQueryExpressionInterceptor` automatically injects `.Where(e => e.TeamId == currentTeamId)` into every query at runtime, extracted from the JWT `team_id` claim.

---

## 7. Workflow & Flow Charts

### Source Registration Flow

```
User                    WebApi           Application          Database
 │                        │                  │                  │
 │ POST /api/v1/competitors                  │                  │
 │───────────────────────►│                  │                  │
 │                        │ MediatR Send     │                  │
 │                        │─────────────────►│                  │
 │                        │                  │ Validate input   │
 │                        │                  │ Create Competitor│
 │                        │                  │ Create Sources   │
 │                        │                  │ _repo.AddAsync() │
 │                        │                  │─────────────────►│
 │                        │                  │                  │
 │◄───────────────────────┤◄─────────────────┤◄─────────────────│
 │ 201 Created            │                  │                  │
```

### Change Detection Flow

```
Monitoring Worker          SourceMonitor      ScoreChange          ChangeDetected
(Every 15 min)             Service            Handler              Consumer
      │                       │                  │                    │
      │ Fetch URL via HTTP     │                  │                    │
      │──────────────────────►│                  │                    │
      │◄─────content──────────│                  │                    │
      │                       │                  │                    │
      │ Hash content          │                  │                    │
      │ Compare hash with      │                  │                    │
      │ LastContentHash        │                  │                    │
      │                       │                  │                    │
      │ If changed:            │                  │                    │
      │ Send ScoreChangeCommand│                  │                    │
      │─────────────────────────────────────────►│                    │
      │                       │                  │ Compute significance│
      │                       │                  │ Save ChangeEvent    │
      │                       │                  │ Publish Notification│
      │                       │                  │────► (MediatR) ────►│
      │                       │                  │                    │
      │                       │                  │                    │ Look up AlertConfigs
      │                       │                  │                    │ Filter by threshold
      │                       │                  │                    │ Deliver Slack/Email
      │                       │                  │                    │
```

### Briefing Generation Flow

```
User                    GenerateBriefing         AI Service          Database
 │                         Handler                 │                  │
 │ POST /briefings          │                      │                  │
 │────────────────────────►│                      │                  │
 │                         │ Query ChangeEvents    │                  │
 │                         │────────────────────────────────────────►│
 │                         │◄──── changes ──────────────────────────│
 │                         │                      │                  │
 │                         │ POST /api/summarize  │                  │
 │                         │─────────────────────►│                  │
 │                         │◄─── summary ────────│                  │
 │                         │                      │                  │
 │                         │ Create Briefing      │                  │
 │                         │────────────────────────────────────────►│
 │◄────────────────────────┤                      │                  │
 │ 202 Accepted            │                      │                  │
```

---

## 8. Tech Stack

### Backend (.NET 10)

| Component | Technology | Purpose |
|-----------|-----------|---------|
| **Runtime** | .NET 10 / C# 13 | Core platform |
| **Framework** | ASP.NET Core Minimal APIs | HTTP endpoints |
| **ORM** | Entity Framework Core 10 + Npgsql | PostgreSQL data access |
| **CQRS** | MediatR 12 | Commands, queries, pipeline behaviors |
| **Validation** | FluentValidation 11 | Request validation |
| **Message Bus** | MassTransit + Azure Service Bus | Integration events |
| **Resilience** | Polly 8 | Retry/circuit-breaker |
| **Logging** | Serilog (JSON + Console + File sinks) | Structured logging |
| **Observability** | OpenTelemetry (configured) | Distributed tracing |
| **Caching** | Redis (via docker-compose) | Performance |
| **Auth** | JWT Bearer + OpenID Connect | Authentication |
| **API Docs** | Scalar | API reference UI |

### Frontend (Blazor)

| Component | Technology | Purpose |
|-----------|-----------|---------|
| **Framework** | Blazor WebAssembly .NET 10 | Client-side SPA |
| **PWA** | Service Worker (config) | Offline support |
| **HTTP** | HttpClient | API communication |
| **Auth** | Microsoft.AspNetCore.Components.Authorization | Role-based UI |

### AI Service (Python)

| Component | Technology | Purpose |
|-----------|-----------|---------|
| **Runtime** | Python 3.12 | AI inference |
| **Framework** | FastAPI | HTTP endpoints |
| **LLM** | OpenAI GPT-4o-mini | Summarization + scoring |
| **Vector Store** | Qdrant | RAG (future) |
| **Logging** | python-json-logger | JSON structured logs |
| **HTTP** | httpx | Outbound requests |

### Infrastructure

| Component | Technology | Purpose |
|-----------|-----------|---------|
| **Database** | PostgreSQL 16 | Operational store |
| **Cache** | Redis 7 | Session/cache |
| **Queue Emulation** | Azurite | Local ASB emulation |
| **Vector DB** | Qdrant | Embedding storage |
| **Container** | Docker + docker-compose | Local dev |
| **Orchestration** | Kubernetes / AKS (planned) | Production |
| **CI/CD** | GitHub Actions | Build + test + deploy |

---

## 9. Project Structure

```
Rivalscope/
├── .github/workflows/ci.yml        # CI/CD pipeline
├── .specify/                        # Spec Kit tooling
│   ├── memory/constitution.md       # Project constitution
│   └── templates/                   # Spec/plan/task templates
├── specs/001-rivalscope-foundation/ # Feature artifacts
│   ├── spec.md                      # Feature specification
│   ├── plan.md                      # Implementation plan
│   ├── tasks.md                     # Task breakdown
│   ├── data-model.md                # Entity definitions
│   ├── research.md                  # Technical research
│   ├── quickstart.md                # Integration scenarios
│   ├── contracts/                   # API & event contracts
│   └── review-gap-analysis.md       # Reviewer gap analysis
├── src/
│   ├── Rivalscope.Domain/           # Innermost layer
│   │   └── Entities/                # Domain models
│   ├── Rivalscope.Application/      # Use cases
│   │   ├── Features/
│   │   │   ├── SourceRegistry/      # US1
│   │   │   ├── ChangeDetection/     # US2
│   │   │   ├── Briefings/           # US3
│   │   │   ├── PricingHistory/      # US4
│   │   │   └── Battlecards/         # US5
│   │   ├── PipelineBehaviors/       # MediatR pipeline
│   │   └── Ports/                   # Repository interfaces
│   ├── Rivalscope.Infrastructure/   # External concerns
│   │   ├── Adapters/                # Slack, Email, AI client
│   │   ├── BackgroundJobs/          # Monitoring, Workflow
│   │   ├── Messaging/               # Outbox, Event handlers
│   │   ├── Middleware/              # AI guardrails
│   │   ├── Persistence/             # EF Core, Migrations, Audit
│   │   └── Tenancy/                 # Tenant service
│   ├── Rivalscope.WebApi/           # HTTP layer
│   │   ├── Endpoints/               # Minimal API routes
│   │   └── Program.cs               # Startup/bootstrap
│   ├── Rivalscope.BlazorUi/         # Frontend
│   │   ├── Pages/                   # Razor components
│   │   └── Shared/                  # Layout, NavMenu
│   └── Rivalscope.AiService/        # Python AI
│       ├── app/
│       │   ├── main.py              # FastAPI endpoints
│       │   └── logging_config.py    # JSON logging config
│       ├── requirements.txt
│       └── Dockerfile
├── tests/
│   ├── Rivalscope.Domain.Tests/
│   ├── Rivalscope.Application.Tests/
│   ├── Rivalscope.WebApi.Tests/
│   ├── Rivalscope.BlazorUi.Tests/
│   └── Rivalscope.Integration.Tests/
├── docker-compose.yml               # Local dev infra
├── appsettings.json                 # Shared config
└── Rivalscope.sln                   # .NET solution
```

---

## 10. Getting Started

### Prerequisites

- .NET 10 SDK
- Python 3.12
- Docker + docker-compose
- (Optional) OpenAI API key for AI scoring

### Local Development Setup

```bash
# 1. Start infrastructure services
docker compose up -d postgres redis azurite qdrant

# 2. Run database migrations
cd scripts && bash migrate.sh

# 3. Start the WebApi
cd ../src/Rivalscope.WebApi && dotnet run

# 4. (Optional) Start the AI service
cd ../src/Rivalscope.AiService
pip install -r requirements.txt
OPENAI_API_KEY=sk-... uvicorn app.main:app --reload --port 8000

# 5. Start the Blazor UI
cd ../Rivalscope.BlazorUi && dotnet run
```

### Using Docker Compose (Full Stack)

```bash
# Start everything
OPENAI_API_KEY=sk-... docker compose up

# Access:
# - API:     http://localhost:5000
# - API Doc: http://localhost:5000/scalar
# - UI:      http://localhost:5080
# - AI:      http://localhost:8000
```

### Quick Start — First Competitor

```bash
# Register a competitor (requires JWT token)
curl -X POST http://localhost:5000/api/v1/competitors \
  -H "Authorization: Bearer <token>" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Acme Corp",
    "description": "Main competitor in Segment X",
    "sources": [
      { "url": "https://acme.com/pricing", "type": "WebPage", "fetchIntervalHours": 6 },
      { "url": "https://acme.com/changelog", "type": "RssFeed" }
    ]
  }'

# List competitors
curl http://localhost:5000/api/v1/competitors \
  -H "Authorization: Bearer <token>"

# Get a competitor with sources
curl http://localhost:5000/api/v1/competitors/{id} \
  -H "Authorization: Bearer <token>"

# Generate a briefing
curl -X POST http://localhost:5000/api/v1/competitors/{id}/briefings \
  -H "Authorization: Bearer <token>" \
  -H "Content-Type: application/json" \
  -d '{
    "teamId": "...",
    "competitorId": "...",
    "timeRangeStart": "2026-06-01T00:00:00Z",
    "timeRangeEnd": "2026-06-29T00:00:00Z"
  }'
```

---

## 11. API Reference

### Endpoints

| Method | Path | Description | Auth Required |
|--------|------|-------------|---------------|
| `GET` | `/health` | Health check (DB probe) | No |
| `GET` | `/api/v1/competitors` | List competitors for team | Yes |
| `GET` | `/api/v1/competitors/{id}` | Get competitor with sources | Yes |
| `POST` | `/api/v1/competitors` | Register competitor | Yes (Admin/Editor) |
| `PUT` | `/api/v1/competitors/{id}` | Update competitor details | Yes (Admin/Editor) |
| `DELETE` | `/api/v1/competitors/{id}` | Archive competitor | Yes (Admin/Editor) |
| `PUT` | `/api/v1/competitors/{cid}/sources/{sid}` | Update source | Yes (Admin/Editor) |
| `POST` | `/api/v1/competitors/{cid}/sources/{sid}/pause` | Pause source monitoring | Yes (Admin/Editor) |
| `POST` | `/api/v1/competitors/{cid}/sources/{sid}/resume` | Resume source monitoring | Yes (Admin/Editor) |
| `DELETE` | `/api/v1/competitors/{cid}/sources/{sid}` | Archive source | Yes (Admin/Editor) |
| `GET` | `/api/v1/competitors/{id}/changes` | Get change events | Yes |
| `POST` | `/api/v1/changes/{id}/feedback` | Submit feedback (relevant/irrelevant) | Yes |
| `POST` | `/api/v1/competitors/{id}/briefings` | Generate briefing | Yes |
| `GET` | `/api/v1/briefings/{id}` | Get briefing details | Yes |
| `GET` | `/api/v1/competitors/{id}/briefings` | List briefings | Yes |
| `GET` | `/api/v1/competitors/{id}/battlecard` | Get current battlecard | Yes |
| `POST` | `/api/v1/competitors/{id}/battlecard` | Update battlecard | Yes (Admin/Editor) |
| `POST` | `/api/v1/competitors/{id}/battlecard/revert` | Revert battlecard version | Yes (Admin/Editor) |
| `GET` | `/api/v1/competitors/{id}/battlecard/versions` | List battlecard versions | Yes |
| `GET` | `/api/v1/alerts/configs` | List alert configs | Yes |
| `PUT` | `/api/v1/alerts/configs/{competitorId}` | Set alert config | Yes (Admin/Editor) |
| `DELETE` | `/api/v1/alerts/configs/{competitorId}` | Delete alert config | Yes (Admin/Editor) |
| `GET` | `/api/v1/competitors/{id}/pricing-history` | Pricing change timeline | Yes |
| `GET` | `/api/v1/competitors/{id}/feature-history` | Feature diff timeline | Yes |

### Authentication

All endpoints except `/health` require a JWT Bearer token issued by an OpenID Connect provider. The token must contain:

| Claim | Description |
|-------|-------------|
| `sub` / `nameidentifier` | User ID |
| `team_id` | Tenant/Team identifier |
| `role` | User role: `Admin`, `Editor`, or `Viewer` |

### Rate Limiting

| Scope | Limit |
|-------|-------|
| Default | 100 requests per minute |
| Auth endpoints | 10 requests per minute |

---

## 12. Deployment

### Docker Images

| Service | Image | Port |
|---------|-------|------|
| API | `rivalscope-api` | 8080 |
| Blazor UI | `rivalscope-blazor-ui` | 80 |
| AI Service | `rivalscope-ai-service` | 8000 |

### CI/CD Pipeline (GitHub Actions)

The CI pipeline (`.github/workflows/ci.yml`) runs on every push to `main`:

1. **Build & Test (.NET)** — `dotnet build && dotnet test`
2. **Lint (Python)** — `ruff check app/`
3. **Docker Build & Push** — Builds and pushes images to GitHub Container Registry (`ghcr.io`)

### Configuration

Key environment variables:

| Variable | Service | Purpose |
|----------|---------|---------|
| `ConnectionStrings__Default` | API | PostgreSQL connection string |
| `Azure__ServiceBus__ConnectionString` | API | Azure Service Bus (optional) |
| `OPENAI_API_KEY` | AI Service | OpenAI API key for AI scoring |
| `LOG_DIR` | AI Service | Log output directory |
| `Auth__Authority` | API | OIDC authority URL |
| `Auth__Audience` | API | OIDC audience |

---

## 13. Performance & SLA Targets

| Metric | Target | Validated |
|--------|--------|-----------|
| API reads (p95) | < 200 ms | ❌ (not tested) |
| API writes (p95) | < 400 ms | ❌ (not tested) |
| AI first-token | < 1.5 s | ❌ (not tested) |
| AI grounded answer | < 6 s | ❌ (not tested) |
| Alert delivery | < 5 min from detection | ❌ (not tested) |
| Change detection | < 15 min from publish | ❌ (not tested) |
| System uptime | 99.9% business hours | ❌ (not tested) |
| Alert relevance | ≥ 90% rated relevant | ❌ (not tested) |
| Pricing/Feature history query | < 3 s for 90 days | ❌ (not tested) |
| Battlecard update | < 30 min from change | ❌ (not tested) |

---

## 14. Security & Compliance

### Authentication & Authorization

- **JWT Bearer** tokens from OpenID Connect provider
- **Three roles**: Admin (full access), Editor (configure sources/alerts), Viewer (read-only)
- Role checks enforced at API layer via `RoleService`
- Viewer mutation attempts rejected with `403 Forbidden`

### Multi-Tenant Isolation

- Every entity carries a `TeamId` column
- EF Core query interceptor injects tenant filter at runtime
- Background workers see all tenants (no HTTP context = no filter)
- Tested: tenant A cannot see tenant B's data

### Audit Trail

- All state-changing operations logged to `AuditLog` table
- Captures: user, team, action, entity type/id, before/after values
- Audit entries created automatically by `AuditInterceptor` on every `SaveChanges`

### Data Protection

- PII redaction on all AI-bound data (SSN, email, credit card patterns)
- Prompt-injection detection on AI endpoints
- Rate limiting prevents abuse (100 req/min default)
- Security headers: X-Frame-Options, X-Content-Type-Options, HSTS

### AI Guardrails

Every AI call passes through `AiGuardrailMiddleware` which:
1. Detects prompt injection attempts (ignore instructions, system prompt overrides)
2. Redacts PII patterns before sending to the LLM
3. Validates output content safety (planned)

---

## Appendix: Glossary

| Term | Definition |
|------|------------|
| **Battlecard** | A living document comparing a competitor's pricing, features, and positioning against your own |
| **Briefing** | A generated summary of meaningful changes for a competitor over a specific time period |
| **ChangeEvent** | A record of a detected content change with before/after content and significance score |
| **CQRS** | Command Query Responsibility Segregation — separating write operations (Commands) from read operations (Queries) |
| **Integration Event** | A message published via the message bus to notify other services of a domain event |
| **Multi-Tenant** | A single deployment serving multiple independent teams, with data isolation between them |
| **Outbox Pattern** | A reliability pattern where events are written to a database table in the same transaction as the state change, then published asynchronously |
| **RAG** | Retrieval Augmented Generation — enhancing LLM responses with relevant documents from a vector database |
| **Significance Score** | A 0.0–1.0 rating of how meaningful a detected change is, where 0.0 is noise and 1.0 is critical |
| **Source** | A monitored URL or feed (web page, RSS, social profile, API endpoint) |

---

*Rivalscope — Automated Competitive Intelligence. Built with .NET 10, Blazor, Python AI, and ❤️.*
