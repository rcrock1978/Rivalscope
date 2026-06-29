# Quickstart: Rivalscope Validation Guide

Run these scenarios to verify the feature works end-to-end after
implementation. Each scenario references contracts and data model
details instead of duplicating them.

## Prerequisites

- Docker and docker-compose installed
- .NET 9 SDK
- Python 3.12
- PostgreSQL 16 (started via docker-compose)
- Redis (started via docker-compose)

## Setup

```bash
# Start infrastructure
docker-compose up -d postgres redis

# Apply EF Core migrations
dotnet ef database update -p src/Infrastructure -s src/WebApi

# Start the API
dotnet run --project src/WebApi

# In a separate terminal, start the AI service
cd src/Rivalscope.AiService
pip install -r requirements.txt
python main.py
```

## Scenario 1: Register a Competitor with Sources

**Validates**: API contract `POST /api/v1/competitors` → data model
`Competitor` + `Source` entities and lifecycle.

```bash
curl -X POST http://localhost:5000/api/v1/competitors \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d '{
    "name": "Acme Corp",
    "description": "Primary ERP competitor",
    "sources": [
      { "url": "https://acme.com/pricing", "type": "webPage", "fetchIntervalHours": 6 }
    ]
  }'
```

**Expected**: HTTP 201 with competitor id and sources in `draft` state.

```bash
# List competitors
curl http://localhost:5000/api/v1/competitors \
  -H "Authorization: Bearer $TOKEN"
```

**Expected**: HTTP 200 with the registered competitor in the list.

## Scenario 2: Activate a Source and Trigger Monitoring

**Validates**: State transition Draft → Active, monitoring schedule
starts.

```bash
# Activate competitor (transitions all sources from Draft → Active)
curl -X PUT http://localhost:5000/api/v1/competitors/$COMPETITOR_ID/activate \
  -H "Authorization: Bearer $TOKEN"
```

**Expected**: HTTP 200, source health becomes `healthy` or `degraded`
depending on reachability.

## Scenario 3: Verify Change Detection

**Validates**: Data model `ChangeEvent`, scoring, and significance
filtering.

After monitoring runs and a change is detected on the source:

```bash
# Get recent changes
curl "http://localhost:5000/api/v1/competitors/$COMPETITOR_ID/changes?minScore=0.3" \
  -H "Authorization: Bearer $TOKEN"
```

**Expected**: HTTP 200 with change events, each having a
`significanceScore` and `diffSummary`.

```bash
# Provide feedback on a change
curl -X POST http://localhost:5000/api/v1/changes/$CHANGE_ID/feedback \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d '{ "feedback": "relevant" }'
```

**Expected**: HTTP 200.

## Scenario 4: Generate and Retrieve a Briefing

**Validates**: Integration between `ChangeEvent` → `Briefing` creation.

```bash
# Generate briefing
curl -X POST http://localhost:5000/api/v1/competitors/$COMPETITOR_ID/briefings \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d '{
    "timeRangeStart": "2026-06-22T00:00:00Z",
    "timeRangeEnd": "2026-06-29T00:00:00Z"
  }'
```

**Expected**: HTTP 202 with `briefingId` and `status: "generating"`.

```bash
# Poll until complete
curl http://localhost:5000/api/v1/briefings/$BRIEFING_ID \
  -H "Authorization: Bearer $TOKEN"
```

**Expected**: HTTP 200 with `status: "complete"` and a `summary` field.

## Scenario 5: Configure Alerts and Verify Delivery

**Validates**: `AlertConfig` data model, Slack/email integration.

```bash
# Configure Slack alert
curl -X PUT http://localhost:5000/api/v1/alerts/configs/$COMPETITOR_ID \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d '{
    "channels": [{ "type": "slack", "address": "https://hooks.slack.com/..." }],
    "digestSchedule": "realtime",
    "minSignificance": 0.3,
    "enabled": true
  }'
```

**Expected**: HTTP 200. After a new change is detected, verify the
Slack channel receives the alert within 5 minutes.

## Scenario 6: View Pricing History

**Validates**: `ChangeEvent` → pricing diff timeline, data model query.

```bash
curl "http://localhost:5000/api/v1/competitors/$COMPETITOR_ID/pricing-history?from=2026-06-01&to=2026-06-29" \
  -H "Authorization: Bearer $TOKEN"
```

**Expected**: HTTP 200 with chronological list of pricing changes,
each showing before/after values and detection date.

## Scenario 7: Role-Based Access Enforcement

**Validates**: `FR-ROLE-002` — Viewer cannot mutate resources.

```bash
# Authenticate as a Viewer, attempt to register a competitor
curl -X POST http://localhost:5000/api/v1/competitors \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $VIEWER_TOKEN" \
  -d '{ "name": "Test", "sources": [] }'
```

**Expected**: HTTP 403 Forbidden with RFC 7807 problem-detail body.

## Health Checks

```bash
curl http://localhost:5000/health
```

**Expected**: HTTP 200 with status of database, message bus, and
AI service connectivity.
