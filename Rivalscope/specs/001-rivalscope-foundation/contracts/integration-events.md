# Integration Events: Rivalscope

Events are published via MassTransit on Azure Service Bus. All events
carry `TeamId` for tenant-aware routing and filtering.

## SourceRegisteredIntegrationEvent
Published when a competitor source is registered and ready for monitoring.

```json
{
  "eventId": "guid",
  "sourceId": "guid",
  "competitorId": "guid",
  "teamId": "guid",
  "url": "https://acme.com/pricing",
  "type": "webPage",
  "occurredOn": "2026-06-29T12:00:00Z"
}
```

## ChangeDetectedIntegrationEvent
Published when a change is detected on a monitored source.

```json
{
  "eventId": "guid",
  "changeEventId": "guid",
  "sourceId": "guid",
  "competitorId": "guid",
  "teamId": "guid",
  "diffSummary": "Enterprise plan increased from $99 to $149/mo",
  "significanceScore": 0.85,
  "detectedAt": "2026-06-29T14:00:00Z"
}
```

## ChangeScoredIntegrationEvent
Published after significance scoring is applied to a change event.

```json
{
  "eventId": "guid",
  "changeEventId": "guid",
  "sourceId": "guid",
  "competitorId": "guid",
  "teamId": "guid",
  "significanceScore": 0.85,
  "scoringModel": "hybrid-v1",
  "scoredAt": "2026-06-29T14:01:00Z"
}
```

## BriefingGeneratedIntegrationEvent
Published when a briefing generation completes.

```json
{
  "eventId": "guid",
  "briefingId": "guid",
  "competitorId": "guid",
  "teamId": "guid",
  "title": "Acme Corp Weekly Briefing",
  "changeCount": 3,
  "generatedAt": "2026-06-29T15:00:00Z"
}
```

## AlertDispatchedIntegrationEvent
Published when an alert is dispatched through a channel.

```json
{
  "eventId": "guid",
  "alertDeliveryId": "guid",
  "userId": "guid",
  "teamId": "guid",
  "channel": "slack",
  "status": "sent",
  "dispatchedAt": "2026-06-29T14:02:00Z"
}
```

## Consumer Idempotency

All consumers MUST deduplicate by `eventId` (idempotency key) before
processing. Processed event IDs are stored with a TTL of 7 days in Redis.
