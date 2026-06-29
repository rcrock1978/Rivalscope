# Feature Specification: Rivalscope — Competitive Intelligence Platform

**Feature Directory**: `specs/001-rivalscope-foundation`

**Created**: 2026-06-29

**Status**: Draft

**Input**: User description from MSP-08 PRD

## Clarifications

### Session 2026-06-29

- Q: Should there be distinct user roles with different permission levels? → A: Three or more roles: Admin, Editor, Viewer with granular permissions.
- Q: What is the lifecycle for sources and competitors? → A: Full lifecycle with versioning: Draft → Active → Paused → Archived for both.
- Q: How should empty/initial states be handled? → A: Standard empty state with guidance — friendly message and call to action for new users; "No recent changes" with last-checked timestamp during quiet periods.
- Q: What exact CRUD operations distinguish Admin from Editor?
  → A: Admin: full access (CRUD on competitors, sources, alerts,
  billing, team management). Editor: can register sources, configure
  alerts, view briefings. Viewer: read-only (briefings, alerts, history).

## User Scenarios & Testing

### User Story 1 — Register and manage competitor sources (Priority: P1)

As a product marketer or competitive analyst with Admin or Editor
access, I want to register the websites, pricing pages, changelogs, and
social feeds of my competitors so that the system knows what to monitor
without manual reconfiguration each time.

**Why this priority**: Without tracked sources, no monitoring can occur.
This is the foundation every other feature depends on.

**Independent Test**: Register a competitor with 2–3 sources (a pricing
page, a changelog RSS, a social feed), verify the system accepts and stores
them, then update one source URL and remove another. All operations
complete with clear success/failure feedback.

**Acceptance Scenarios**:

1. **Given** I am an authenticated team member, **When** I register a new
   competitor with a name and at least one source URL, **Then** the
   competitor is added to my registry and a confirmation is shown within 2
   seconds.
2. **Given** a competitor exists in my registry, **When** I update one of
   its source URLs, **Then** the change is saved and the old URL is
   retained in history.
3. **Given** a competitor has registered sources, **When** I remove a
   source, **Then** it stops being monitored and the change is reflected
   immediately.

---

### User Story 2 — Detect and score changes (Priority: P1)

As a product marketer, I want the system to automatically detect changes
on my tracked sources and surface only the meaningful ones so that I do
not waste time on noise like layout tweaks or version bumps.

**Why this priority**: Detection with significance scoring is the core
value proposition — it directly addresses the problem of manual,
noise-filled tracking.

**Independent Test**: Set up a monitored pricing page, trigger a
meaningful price change (e.g., +15 % on a plan), and verify that the
system flags it as significant within a reasonable time window. Introduce
a trivial CSS-only change and confirm it is scored low or suppressed.

**Acceptance Scenarios**:

1. **Given** a source is actively monitored, **When** its content changes
   meaningfully (e.g., new feature announcement, price change), **Then**
   a change event is recorded with a significance score and a summary of
   what changed.
2. **Given** a source changes only in non-meaningful ways (e.g., layout
   class rename, whitespace), **Then** the change is either recorded with
   a low significance score or suppressed from the alert stream.
3. **Given** a previously scored change, **When** a user provides feedback
   (mark as relevant / irrelevant), **Then** the system records the
   feedback and may adjust future significance scoring for similar changes.

---

### User Story 3 — View briefings and alerts (Priority: P2)

As a product marketer, I want to receive concise briefings of what
competitors changed recently and get alerts via Slack or email so that I
stay informed without constantly checking the dashboard.

**Why this priority**: Briefings and alerts deliver the value of detection
in a consumable, timely format — this is how users get the insight without
manual effort.

**Independent Test**: After change events have been recorded, request a
briefing for a specific competitor and verify it summarises the recent
meaningful changes. Configure a Slack channel for alerts and trigger a
new change event, then confirm the alert arrives in the channel.

**Acceptance Scenarios**:

1. **Given** recent change events exist for a competitor, **When** I
   request a briefing, **Then** I receive a concise summary of meaningful
   changes with dates, significance scores, and links to source details.
2. **Given** a meaningful change is detected, **When** alert delivery is
   configured (Slack or email), **Then** an alert is sent within 5 minutes
   containing the change summary and significance.
3. **Given** I have configured alert preferences (channels, quiet hours),
   **When** alerts are generated, **Then** they respect my delivery
   preferences.

---

### User Story 4 — Track pricing and feature diff history (Priority: P2)

As a product marketer, I want to see a timeline of pricing and feature
changes for each competitor so that I can spot trends and inform
positioning decisions.

**Why this priority**: Historical context transforms isolated alerts into
strategic intelligence — it answers "how did we get here?"

**Independent Test**: After several change events have accumulated for a
competitor's pricing source, view the pricing history timeline and verify
it shows each change with before/after values and dates. Introduce a new
feature entry on a competitor's site and confirm it appears in the feature
diff history.

**Acceptance Scenarios**:

1. **Given** multiple change events exist for a competitor's pricing page,
   **When** I view the pricing history, **Then** I see a chronological
   timeline with before/after values and detection dates.
2. **Given** a competitor adds or removes a listed feature, **When** I
   view the feature diff history, **Then** the addition or removal is
   displayed with context.
3. **Given** a historical change, **When** I view its details, **Then** I
   can see the original and new content side by side.

---

### User Story 5 — Auto-update battlecards (Priority: P3)

As a product marketer, I want battlecards to stay current automatically so
that my team always has accurate competitive positioning at hand.

**Why this priority**: Battlecards are a key sales and marketing asset;
automating their freshness eliminates a manual, error-prone task.

**Independent Test**: After change events and briefings have been
generated for a competitor, view the battlecard and verify it reflects the
latest known pricing, feature set, and positioning. Trigger a new
meaningful change and confirm the battlecard updates within 30 minutes.

**Acceptance Scenarios**:

1. **Given** a competitor has recent change events and briefings, **When**
   I view their battlecard, **Then** it reflects the latest known pricing,
   feature comparisons, and positioning.
2. **Given** a meaningful change is detected and scored, **When** the
   automatic update cycle runs, **Then** the affected battlecard sections
   are updated and the change is logged.
3. **Given** an auto-updated battlecard, **When** I review it, **Then** I
   can see what changed and when, and manually revert if needed.

---

### Edge Cases

- What happens when a monitored source becomes permanently unavailable
  (404, domain expired)? The system marks it as failed, stops retrying
  after a configurable threshold, and alerts the user.
- What happens when a source returns inconsistent or malformed content?
  The system logs the failure, records a low-confidence change event, and
  continues monitoring without blocking other sources.
- What happens when two users configure alerts for the same competitor?
  Each user's alert preferences are independent; both receive alerts for
  changes they are subscribed to.
- What does a first-time user see? A dashboard with a friendly empty
  state and call to action ("Add your first competitor to get started").
- What does a user see when a monitored source has had no changes?
  The view shows "No recent changes" with the last-checked timestamp.
- What happens when a Viewer attempts to configure a source or alert?
  The request is rejected at the API layer with a 403 Forbidden
  response and the action is logged.
- What happens when a competitor is deleted? All associated sources,
  change events, briefings, and battlecards are soft-deleted; the data is
  retained for a configurable grace period before purging.
- What happens during a third-party API rate limit or outage? The system
  backs off with exponential retry, logs the incident, and resumes
  monitoring once the service recovers.

## Requirements

### Functional Requirements

- **FR-001**: Users MUST be able to register competitors with a name and
  one or more source URLs (web pages, RSS feeds, social profiles).
  (Requires Admin or Editor role.)
- **FR-ROLE-001**: The system MUST support at least three roles: Admin
  (full access), Editor (can configure sources and alerts), and Viewer
  (read-only access to briefings, alerts, and history).
- **FR-ROLE-002**: Role-based access MUST be enforced at the API layer;
  viewers MUST NOT be able to create, update, or delete sources,
  competitors, or alert configurations.
- **FR-002**: Users MUST be able to view, update, pause, and remove
  registered sources. Sources and competitors follow a lifecycle:
  Draft (initial setup) → Active (being monitored) → Paused (monitoring
  suspended) → Archived (retired, data preserved).
- **FR-003**: The system MUST automatically detect content changes on
  monitored sources at configurable intervals. Default: 6 hours.
  Minimum: 15 minutes. Maximum: 7 days.
- **FR-004**: The system MUST assign a significance score to each detected
  change, filtering or suppressing low-significance noise.
- **FR-005**: Users MUST be able to provide feedback on change significance
  (relevant / irrelevant), and the system SHOULD incorporate feedback to
  improve future scoring.
- **FR-006**: Users MUST be able to request and view a briefing that
  summarises meaningful changes for a selected competitor and time range.
- **FR-007**: Users MUST be able to configure alert delivery channels
  (Slack, email) and preferences (per-competitor, quiet hours, digest vs
  real-time).
- **FR-008**: The system MUST send alerts within 5 minutes of a
  meaningful change being detected. (See also SC-004 for the same SLA.)
- **FR-009**: Users MUST be able to view a chronological history of
  pricing and feature changes per competitor with before/after values.
- **FR-010**: The system MUST auto-generate and maintain battlecards that
  reflect the latest known competitor intelligence.
- **FR-011**: Users MUST be able to review battlecard changes and revert
  specific sections if needed.
- **FR-012**: The system MUST support multi-tenant isolation — each
  team's data is invisible to all other teams.
- **FR-013**: The system MUST log all state-changing operations in an
  append-only audit trail.
- **FR-014**: Source monitoring, change detection, alert delivery, and
  briefing generation MUST operate without user intervention once
  configured.

### Key Entities

- **Competitor**: A tracked business entity with name, metadata, and
  associated sources. Belongs to one team. Follows lifecycle:
  Draft → Active → Paused → Archived.
- **Source**: A monitored URL or feed (web page, RSS, social profile)
  belonging to a competitor. Tracks fetch schedule, last-checked
  timestamp, health status, and lifecycle state:
  Draft → Active → Paused → Archived.
- **ChangeEvent**: A detected change on a source with before/after
  content, significance score, timestamp, and user feedback state.
- **Briefing**: A generated summary of meaningful changes for a given
  competitor and time window. May be one-time or scheduled.
- **Battlecard**: A living competitive comparison document for a
  competitor, auto-populated from the latest change events and briefings.
- **AlertConfig**: Per-user delivery preferences (channels, competitors,
  digest schedule, quiet hours).

## Success Criteria

### Measurable Outcomes

- **SC-001**: Users can register a competitor with 3 sources and receive
  confirmation in under 2 seconds.
- **SC-002**: Meaningful changes are detected and scored within 15 minutes
  of appearing on the source.
- **SC-003**: At least 90 % of alerts delivered to users are rated as
  relevant (not noise) by user feedback.
- **SC-004**: Alerts reach the user's configured channel within 5 minutes
  of change detection.
- **SC-005**: Users can view a pricing or feature diff history and
  identify changes over the past 90 days in under 3 seconds.
- **SC-006**: Battlecards reflect the latest known intelligence within
  30 minutes of a detected change.
- **SC-007**: The system maintains 99.9 % uptime for change detection and
  alert delivery during business hours.

## Assumptions

- **User connectivity**: Users have stable internet access and use a
  modern web browser or receive alerts via Slack/email.
- **Scope boundaries**: Native mobile apps are out of scope for the
  initial release; a responsive web interface suffices.
- **Authentication**: The system integrates with an existing OpenID
  Connect identity provider; users authenticate via SSO.
- **Third-party dependencies**: Slack webhooks and SMTP are available for
  alert delivery. Monitored sources are publicly accessible or accessible
  via provided credentials.
- **Data retention**: Change event history is retained for 12 months;
  sources and competitor data are retained until explicitly removed.
- **Source types**: Initial release supports web pages, RSS/Atom feeds,
  and JSON API endpoints. Social API access depends on platform
  availability and rate limits.
- **Team scale**: Initial target is teams of 2–20 users monitoring 1–15
  competitors each with up to 5 sources per competitor.
