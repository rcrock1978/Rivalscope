# Data Model: Rivalscope

## Tenants & Access

### Team (Aggregate Root)
| Field | Type | Notes |
|-------|------|-------|
| Id | Guid | Primary key |
| Name | string | |
| Slug | string | Unique, URL-friendly identifier |
| CreatedOn | DateTime | Auto-set via AuditInterceptor |
| UpdatedOn | DateTime | Auto-set via AuditInterceptor |

Tenant key is embedded in every row for row-level security isolation.

### User
| Field | Type | Notes |
|-------|------|-------|
| Id | Guid | Primary key |
| TeamId | Guid | FK → Team; drives tenant isolation |
| ExternalId | string | Identity provider subject ID (OIDC sub claim) |
| Email | string | |
| Role | enum | Admin, Editor, Viewer |
| CreatedOn | DateTime | |
| UpdatedOn | DateTime | |

## Bounded Context: Source Registry

### Competitor (Aggregate Root)
| Field | Type | Notes |
|-------|------|-------|
| Id | Guid | Primary key |
| TeamId | Guid | Tenant isolation key |
| Name | string | Must be unique within a team |
| Description | string | Optional |
| LifecycleState | enum | Draft, Active, Paused, Archived |
| CreatedOn | DateTime | |
| UpdatedOn | DateTime | |

**State transitions**: Draft → Active → Paused → Archived (one-way;
archived is terminal).

**Validation**: Name required, max 200 chars. At least one active source
required before transitioning to Active.

### Source (Entity, belongs to Competitor)
| Field | Type | Notes |
|-------|------|-------|
| Id | Guid | Primary key |
| CompetitorId | Guid | FK → Competitor |
| TeamId | Guid | Tenant isolation key (denormalized) |
| Url | string | Monitored URL or RSS feed |
| Type | enum | WebPage, RssFeed, SocialProfile, ApiEndpoint |
| FetchInterval | TimeSpan | How often to check (default: 6 hours) |
| LifecycleState | enum | Draft, Active, Paused, Archived |
| HealthStatus | enum | Unknown, Healthy, Degraded, Failed |
| LastCheckedAt | DateTime? | Null before first check |
| LastContentHash | string | SHA-256 of last fetched content for diff |
| Metadata | jsonb | Headers, selectors, auth config |
| CreatedOn | DateTime | |
| UpdatedOn | DateTime | |

**State transitions**: Draft → Active → Paused → Archived. HealthStatus
independent of lifecycle (e.g., Active + Degraded).

**Validation**: URL must be valid and reachable during registration.
FetchInterval min 15 min, max 7 days.

## Bounded Context: Change Detection

### ChangeEvent (Aggregate Root)
| Field | Type | Notes |
|-------|------|-------|
| Id | Guid | Primary key |
| SourceId | Guid | FK → Source |
| CompetitorId | Guid | Denormalized for query performance |
| TeamId | Guid | Tenant isolation key |
| DetectedAt | DateTime | When the change was first observed |
| PreviousContent | text | Content before change (truncated if large) |
| CurrentContent | text | Content after change (truncated if large) |
| DiffSummary | string | Human-readable summary of what changed |
| SignificanceScore | float | 0.0 (noise) to 1.0 (critical) |
| UserFeedback | enum? | Null, Relevant, Irrelevant |
| CreatedOn | DateTime | |

**Indexes**: (TeamId, CompetitorId, DetectedAt DESC),
(SourceId, DetectedAt DESC), (SignificanceScore DESC)

### FeedbackEvent (Entity, optional — if user feedback is rich)
| Field | Type | Notes |
|-------|------|-------|
| Id | Guid | |
| ChangeEventId | Guid | FK → ChangeEvent |
| UserId | Guid | FK → User |
| Feedback | enum | Relevant, Irrelevant |
| CreatedAt | DateTime | |

## Bounded Context: Briefings & Battlecards

### Briefing (Aggregate Root)
| Field | Type | Notes |
|-------|------|-------|
| Id | Guid | Primary key |
| TeamId | Guid | Tenant isolation key |
| CompetitorId | Guid | |
| Title | string | Generated headline |
| Summary | text | Concise narrative of meaningful changes |
| TimeRangeStart | DateTime | Period covered |
| TimeRangeEnd | DateTime | Period covered |
| SourceIds | Guid[] | Change events included |
| Status | enum | Generating, Complete, Failed |
| GeneratedAt | DateTime? | Null until complete |
| CreatedOn | DateTime | |

### Battlecard (Aggregate Root)
| Field | Type | Notes |
|-------|------|-------|
| Id | Guid | Primary key |
| TeamId | Guid | Tenant isolation key |
| CompetitorId | Guid | One battlecard per competitor |
| Version | int | Monotonically increasing |
| Sections | jsonb | Structured sections: pricing, features, positioning, notes |
| LastUpdatedAt | DateTime | |
| LastUpdatedBy | Guid? | User who triggered the update (null if auto) |
| PreviousVersionId | Guid? | Points to prior version for rollback |
| CreatedOn | DateTime | |

## Bounded Context: Alerting

### AlertConfig (Entity, owned by User per Competitor)
| Field | Type | Notes |
|-------|------|-------|
| Id | Guid | |
| UserId | Guid | FK → User |
| CompetitorId | Guid | |
| Channels | jsonb | [{ type: Slack, address: url }, { type: Email, address: email }] |
| DigestSchedule | enum | Realtime, DailyDigest, WeeklyDigest |
| QuietHoursStart | TimeOnly? | |
| QuietHoursEnd | TimeOnly? | |
| MinSignificance | float | Only alert for scores above this threshold |
| Enabled | bool | |
| CreatedOn | DateTime | |
| UpdatedOn | DateTime | |

**Unique constraint**: One config per (UserId, CompetitorId).

### AlertDelivery (Entity, log of sent alerts)
| Field | Type | Notes |
|-------|------|-------|
| Id | Guid | |
| AlertConfigId | Guid | FK → AlertConfig |
| ChangeEventId | Guid | FK → ChangeEvent |
| Channel | enum | Slack, Email |
| Status | enum | Pending, Sent, Failed |
| SentAt | DateTime? | |
| ErrorMessage | string? | |
| CreatedOn | DateTime | |

## Reliability & Compliance

### OutboxMessage
| Field | Type | Notes |
|-------|------|-------|
| Id | Guid | |
| AggregateType | string | |
| AggregateId | Guid | |
| EventType | string | Assembly-qualified type name |
| Payload | jsonb | Serialized event |
| CreatedOn | DateTime | |
| ProcessedOn | DateTime? | Null until processed by outbox dispatcher |

### AuditLog (append-only)
| Field | Type | Notes |
|-------|------|-------|
| Id | Guid | |
| TeamId | Guid | |
| UserId | Guid | Who performed the action |
| Action | string | e.g., CompetitorRegistered, SourcePaused, AlertSent |
| EntityType | string | |
| EntityId | Guid | |
| Payload | jsonb | Before/after state or relevant metadata |
| CreatedOn | DateTime | Immutable — never updated |
