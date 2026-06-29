# MCP Tools: Rivalscope AI Agent Interface

The system exposes tools via the Model Context Protocol (MCP) server for
AI agent consumption. Tools are schema-defined, authorized per tenant,
rate-limited, and audited.

## fetch_source

Fetch the current content of a monitored source and optionally diff
against the last known snapshot.

**Input**:
```json
{
  "sourceId": "guid",
  "teamId": "guid",
  "includeDiff": true
}
```

**Output**:
```json
{
  "url": "https://acme.com/pricing",
  "content": "...",
  "lastFetchedAt": "2026-06-29T14:00:00Z",
  "diff": { "hasChanged": true, "summary": "..." }
}
```

## diff_content

Compare two versions of a source and return a structured diff.

**Input**:
```json
{
  "sourceId": "guid",
  "fromVersion": "2026-06-22T14:00:00Z",
  "toVersion": "2026-06-29T14:00:00Z"
}
```

## score_significance

Score a detected change for significance using the system's scoring
model.

**Input**:
```json
{
  "changeEventId": "guid",
  "content": { "previous": "...", "current": "..." },
  "sourceType": "webPage"
}
```

## post_briefing

Request generation of a briefing for a competitor.

**Input**:
```json
{
  "competitorId": "guid",
  "teamId": "guid",
  "timeRangeStart": "2026-06-22T00:00:00Z",
  "timeRangeEnd": "2026-06-29T00:00:00Z"
}
```
