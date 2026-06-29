# API Contracts: Rivalscope REST Endpoints

Base path: `/api/v1`
Auth: Bearer JWT (OIDC/OAuth2)
Content-Type: `application/json`
Errors: RFC 7807 problem-detail responses
Idempotency: All POST/PUT/DELETE commands support `Idempotency-Key` header

## Source Registry

### Register Competitor
`POST /api/v1/competitors`

**Request**:
```json
{
  "name": "Acme Corp",
  "description": "Primary competitor in ERP space",
  "sources": [
    { "url": "https://acme.com/pricing", "type": "webPage", "fetchIntervalHours": 6 },
    { "url": "https://acme.com/changelog.xml", "type": "rssFeed", "fetchIntervalHours": 24 }
  ]
}
```

**Response 201**:
```json
{
  "id": "guid",
  "name": "Acme Corp",
  "lifecycleState": "draft",
  "sources": [ { "id": "guid", "url": "...", "type": "webPage", "lifecycleState": "draft" } ],
  "createdOn": "2026-06-29T12:00:00Z"
}
```

### List Competitors
`GET /api/v1/competitors?page=1&pageSize=20&state=active`

**Response 200**:
```json
{
  "items": [ { "id": "guid", "name": "Acme Corp", "sourceCount": 3, "lifecycleState": "active", "lastChangeAt": "..." } ],
  "page": 1,
  "pageSize": 20,
  "totalCount": 5
}
```

### Get Competitor
`GET /api/v1/competitors/{id}`

### Update Competitor
`PUT /api/v1/competitors/{id}`

### Delete Competitor
`DELETE /api/v1/competitors/{id}` (soft-delete → Archived)

### Update Source
`PUT /api/v1/competitors/{competitorId}/sources/{sourceId}`

### Pause/Resume Source
`POST /api/v1/competitors/{competitorId}/sources/{sourceId}/pause`
`POST /api/v1/competitors/{competitorId}/sources/{sourceId}/resume`

### Remove Source
`DELETE /api/v1/competitors/{competitorId}/sources/{sourceId}` (soft-delete)

## Change Detection

### Get Recent Changes
`GET /api/v1/competitors/{competitorId}/changes?from=...&to=...&minScore=0.5&page=1`

**Response 200**:
```json
{
  "items": [
    {
      "id": "guid",
      "sourceId": "guid",
      "detectedAt": "2026-06-29T14:00:00Z",
      "diffSummary": "Pricing page: Enterprise plan increased from $99 to $149/mo",
      "significanceScore": 0.85,
      "userFeedback": null
    }
  ],
  "page": 1,
  "pageSize": 20,
  "totalCount": 12
}
```

### Submit Change Feedback
`POST /api/v1/changes/{changeId}/feedback`

**Request**:
```json
{ "feedback": "relevant" }
```

## Briefings

### Generate Briefing
`POST /api/v1/competitors/{competitorId}/briefings`

**Request**:
```json
{
  "timeRangeStart": "2026-06-22T00:00:00Z",
  "timeRangeEnd": "2026-06-29T00:00:00Z"
}
```

**Response 202**:
```json
{ "briefingId": "guid", "status": "generating" }
```

### Get Briefing
`GET /api/v1/briefings/{briefingId}`

### List Briefings
`GET /api/v1/competitors/{competitorId}/briefings?page=1`

## Battlecards

### Get Battlecard
`GET /api/v1/competitors/{competitorId}/battlecard`

### Get Battlecard Version History
`GET /api/v1/competitors/{competitorId}/battlecard/versions`

### Revert Battlecard
`POST /api/v1/competitors/{competitorId}/battlecard/revert`

**Request**:
```json
{ "version": 3 }
```

## Pricing & Feature History

### Get Pricing History
`GET /api/v1/competitors/{competitorId}/pricing-history?from=...&to=...`

### Get Feature Diff History
`GET /api/v1/competitors/{competitorId}/feature-history?from=...&to=...`

## Alert Configuration

### List Alert Configs
`GET /api/v1/alerts/configs`

### Set Alert Config
`PUT /api/v1/alerts/configs/{competitorId}`

**Request**:
```json
{
  "channels": [ { "type": "slack", "address": "https://hooks.slack.com/..." } ],
  "digestSchedule": "realtime",
  "quietHoursStart": "22:00",
  "quietHoursEnd": "07:00",
  "minSignificance": 0.3,
  "enabled": true
}
```

### Delete Alert Config
`DELETE /api/v1/alerts/configs/{competitorId}`

## Health

### Health Check
`GET /health` — Returns 200 when DB, message bus, and AI service are reachable.
