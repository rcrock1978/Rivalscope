# Rivalscope — Reviewer Gap Analysis

**Date**: 2026-06-29  
**Reviewer**: OpenCode  
**Scope**: `specs/001-rivalscope-foundation` (spec.md, plan.md, tasks.md, data-model.md, contracts/)  
**Constitution**: `.specify/memory/constitution.md` v1.0.0

---

## Executive Summary

The project has a solid Clean Architecture scaffold and most core handlers/endpoints are now wired, but significant gaps remain in **operational monitoring**, **production hardening**, **test coverage**, **DevOps**, and **data-model completeness**. Several tasks are marked `[x]` complete while the underlying implementation is only a stub.

**Overall completion estimate**: 65–70% of the specified MVP.

---

## 1. Architecture & Clean Architecture

| # | Gap | Severity | Evidence |
|---|-----|----------|----------|
| 1.1 | `ChangeDetectedConsumer` lives in `Rivalscope.Application` but depends on `Rivalscope.Infrastructure.Adapters` | **HIGH** | `src/Rivalscope.Infrastructure/Adapters/ChangeDetectedConsumer.cs` — violates strict dependency rule (Constitution II) |
| 1.2 | Architecture tests are stubs | **MEDIUM** | `tests/Rivalscope.Domain.Tests/ArchitectureTests.cs` uses `Assert.True(true)` — ArchUnitNET not implemented |
| 1.3 | No `Directory.Build.props` / centralized package versioning | **LOW** | Solution lacks shared build config |

---

## 2. Domain / Data Model

| # | Gap | Severity | Evidence |
|---|-----|----------|----------|
| 2.1 | `Briefing` entity missing `SourceIds` array | **LOW** | `specs/.../data-model.md` line 110; `Briefing.cs` has no such field |
| 2.2 | `AlertDelivery` entity missing | **MEDIUM** | `data-model.md` defines it; no code exists |
| 2.3 | `FeedbackEvent` entity missing | **LOW** | `data-model.md` lists it as optional; currently feedback is stored inline on `ChangeEvent` |
| 2.4 | No value objects — primitive obsession on URLs, emails, team slugs | **MEDIUM** | Spec calls for "entities, aggregates, value objects, domain events" |
| 2.5 | No domain events | **MEDIUM** | DDD/CQRS constitution expects domain events for state changes |

---

## 3. Application Layer

| # | Gap | Severity | Evidence |
|---|-----|----------|----------|
| 3.1 | `FeedbackRetrainingService` exists but is not wired into the scoring pipeline | **MEDIUM** | `FeedbackRetrainingService.cs` is never invoked from `ScoreChangeHandler` |
| 3.2 | Missing pipeline behaviors: Performance, Transaction/Outbox | **MEDIUM** | T011 marked complete; only Validation + Logging registered |
| 3.3 | `GenerateBriefingHandler` does not call the AI service for summarization | **MEDIUM** | Uses string interpolation; `AiServiceClient` exists but is unused |
| 3.4 | `GetPricingHistory` / `GetFeatureDiffHistory` do not actually filter by pricing vs feature sources | **MEDIUM** | Returns all ChangeEvents; no source-type/field extraction |
| 3.5 | `AlertConfig.QuietHoursStart/End` exist but are never enforced | **MEDIUM** | Consumer ignores quiet hours |
| 3.6 | `AlertConfig.DigestSchedule` exists but only Realtime is honored | **MEDIUM** | No daily/weekly digest batching |

---

## 4. Infrastructure Layer

| # | Gap | Severity | Evidence |
|---|-----|----------|----------|
| 4.1 | `WorkflowMonitor` is a stub | **HIGH** | Logs "health check completed" but does no actual monitoring (FR-014) |
| 4.2 | OpenTelemetry configured in `appsettings.json` but never wired in code | **MEDIUM** | `Program.cs` has no `AddOpenTelemetry()` |
| 4.3 | Redis is in `docker-compose.yml` but never used | **MEDIUM** | No `IDistributedCache` or `StackExchange.Redis` usage |
| 4.4 | Outbox cleanup job missing | **LOW** | T049 marked complete; only `OutboxDispatcher` exists |
| 4.5 | MassTransit transactional outbox not used — custom polling table instead | **MEDIUM** | Plan specifies transactional outbox; current impl is a separate `OutboxMessage` table polled by background worker |
| 4.6 | `AiServiceClient` is unused | **MEDIUM** | `GenerateSummaryAsync` exists but never called |
| 4.7 | `EmailAlertAdapter` uses legacy `System.Net.Mail.SmtpClient` (obsolete) | **LOW** | Should use MailKit or a modern SMTP client |
| 4.8 | `SlackAlertAdapter` has no base-address config / typed HttpClient | **LOW** | Injected raw `HttpClient` is fragile |
| 4.9 | `AuditLog` is append-only in intent but mutable via EF Core | **MEDIUM** | No DB-level guard against updates |
| 4.10 | `MultiTenantFilter` name is misleading now — it only configures indexes; actual filtering is in `TenantQueryInterceptor` | **LOW** | Naming/organization could be clearer |

---

## 5. WebApi / Endpoints

| # | Gap | Severity | Evidence |
|---|-----|----------|----------|
| 5.1 | `PUT /api/v1/competitors/{id}/activate` referenced in quickstart does not exist | **MEDIUM** | Quickstart Scenario 2 mentions activate; only generic PUT exists |
| 5.2 | `Idempotency-Key` header support missing | **MEDIUM** | `contracts/api-endpoints.md` specifies it for POST/PUT/DELETE |
| 5.3 | Role checks are not applied consistently to all mutation endpoints | **MEDIUM** | Some endpoints check `CanMutate`, but no `CanManageTeam` check for team-level ops |
| 5.4 | Health check only probes PostgreSQL | **LOW** | T052 requires DB, message bus, and AI service probes |
| 5.5 | Security headers middleware added but CORS allows `AllowAnyOrigin()` | **MEDIUM** | Security/privacy concern for production |
| 5.6 | Rate limiting fixed-window only; no per-user/per-tenant limits | **LOW** | Basic implementation |

---

## 6. Blazor UI

| # | Gap | Severity | Evidence |
|---|-----|----------|----------|
| 6.1 | No register/edit competitor form page | **HIGH** | `Competitors.razor` links to `/competitors/new` but the page does not exist (US1 checkpoint blocked) |
| 6.2 | No alert configuration page | **MEDIUM** | T036 marked complete; no Blazor alert config page |
| 6.3 | No PWA service worker / manifest files | **MEDIUM** | `.csproj` references `service-worker-assets.js` but `wwwroot/manifest.json` and `service-worker.js` are missing |
| 6.4 | No typed HttpClient or auth delegation | **MEDIUM** | `Program.cs` registers bare `HttpClient` |
| 6.5 | No login/logout or `AuthorizeView` usage | **MEDIUM** | `_Imports.razor` imports `Authorization` but no auth UI |
| 6.6 | No "last checked" timestamp shown for quiet periods | **LOW** | Spec edge case |

---

## 7. AI Service (Python)

| # | Gap | Severity | Evidence |
|---|-----|----------|----------|
| 7.1 | No `__main__.py` | **LOW** | Cannot run `python -m app` |
| 7.2 | LangChain/LlamaIndex not actually used | **MEDIUM** | Imports `langchain` but code calls OpenAI directly |
| 7.3 | Qdrant client instantiated but never queried for RAG | **MEDIUM** | `qdrant-client` in requirements, no retrieval logic |
| 7.4 | BeautifulSoup imported but unused | **LOW** | `beautifulsoup4` in requirements, no scraping logic |
| 7.5 | No pytest tests / `tests/Rivalscope.AiService.Tests/` project | **MEDIUM** | Plan specifies pytest project |
| 7.6 | No RAG grounding or citations | **MEDIUM** | Constitution AI Integration requires grounded outputs |

---

## 8. Testing

| # | Gap | Severity | Evidence |
|---|-----|----------|----------|
| 8.1 | `tests/Rivalscope.Infrastructure.Tests/` directory is empty | **HIGH** | No infrastructure unit tests |
| 8.2 | `tests/Rivalscope.AiService.Tests/` project missing | **HIGH** | No Python tests |
| 8.3 | Architecture tests stubbed | **MEDIUM** | `ArchitectureTests.cs` |
| 8.4 | Tenant isolation tests stubbed | **MEDIUM** | `TenantIsolationTests.cs` |
| 8.5 | Load/resilience tests stubbed | **MEDIUM** | `LoadResilienceTests.cs` |
| 8.6 | No tests for AlertConfig, OutboxDispatcher, MonitoringWorker, EmailAlertAdapter, WorkflowMonitor, AiGuardrailMiddleware | **MEDIUM** | Coverage gaps |
| 8.7 | Solution file does not include test projects | **LOW** | `Rivalscope.sln` only has src projects |

---

## 9. DevOps / Deployment

| # | Gap | Severity | Evidence |
|---|-----|----------|----------|
| 9.1 | No Kubernetes manifests | **MEDIUM** | Plan targets AKS; no `k8s/` directory |
| 9.2 | No Terraform/Bicep/Pulumi infrastructure-as-code | **LOW** | Cloud resources not codified |
| 9.3 | CI workflow builds Docker images but no CD/deploy step | **MEDIUM** | No deploy to AKS or staging |
| 9.4 | `Rivalscope.BlazorUi/Dockerfile` copies `web.config` to nginx.conf but Blazor WASM publish does not produce `web.config` | **MEDIUM** | Dockerfile may fail at runtime |
| 9.5 | No secret management strategy | **MEDIUM** | Constitution: "No secrets in code or images; vault-backed secrets only" |

---

## 10. Security & Compliance

| # | Gap | Severity | Evidence |
|---|-----|----------|----------|
| 10.1 | `AiGuardrailMiddleware` lacks output safety content checks | **MEDIUM** | T064 marked complete; only prompt-injection + PII redaction exist |
| 10.2 | JWT `RequireHttpsMetadata = false` in production config path | **MEDIUM** | `Program.cs` line 30 |
| 10.3 | No request validation middleware beyond FluentValidation | **MEDIUM** | T053 specifies request validation middleware |
| 10.4 | CORS `AllowAnyOrigin()` in production | **MEDIUM** | Security risk |
| 10.5 | Audit trail mutable | **MEDIUM** | FR-013 append-only not enforced at DB level |

---

## 11. Performance / Observability

| # | Gap | Severity | Evidence |
|---|-----|----------|----------|
| 11.1 | OpenTelemetry not registered | **MEDIUM** | T051 |
| 11.2 | Redis cache unused | **MEDIUM** | Plan specifies caching |
| 11.3 | No metrics for alert delivery SLA (SC-004) | **MEDIUM** | Cannot verify 5-min alert SLA |
| 11.4 | No metrics for change-detection latency (SC-002) | **MEDIUM** | Cannot verify 15-min detection |
| 11.5 | Source content stored as full text in `Source.LastContentText` | **MEDIUM** | Potential storage/performance issue for large pages |

---

## Top 10 Priority Actions

1. **Implement real `WorkflowMonitor`** — currently a no-op; blocks FR-014.
2. **Create register/edit competitor Blazor page** — US1 checkpoint cannot pass without it.
3. **Wire OpenTelemetry** — T051 is incomplete.
4. **Implement Redis caching** — plan requires it.
5. **Create `AlertDelivery` entity and log deliveries** — data-model requirement.
6. **Fill `tests/Rivalscope.Infrastructure.Tests/` and `Rivalscope.AiService.Tests/`** — empty/missing test projects.
7. **Implement real ArchUnitNET, tenant-isolation, and load tests** — stub tests provide false confidence.
8. **Move `ChangeDetectedConsumer` to Infrastructure** — Clean Architecture violation.
9. **Add K8s manifests** — plan targets AKS.
10. **Call AI service from `GenerateBriefingHandler`** — currently uses string interpolation, not real summarization.

---

## Conclusion

Core CRUD, change detection, multi-tenant isolation, and alerting pipelines are functional, but **operational reliability, frontend completeness, testing, and deployment automation** remain substantial gaps. Several constitution-level concerns (Clean Architecture boundary, AI grounding, security headers/secrets) should be addressed before production deployment.
