# Research: Rivalscope Technical Decisions

## 1. Message Broker: Azure Service Bus vs RabbitMQ

**Decision**: Azure Service Bus with MassTransit

**Rationale**:
- The project's cloud strategy is Azure-first (Section 14.3 of PRD)
- Azure Service Bus is a fully managed service — no cluster to operate
- KEDA has native Azure Service Bus scaler, enabling event-driven
  autoscaling of workers with zero configuration
- MassTransit abstracts the transport, so the programming model is
  identical regardless of broker choice — switching later is low-cost
- Managed service reduces MVP operational burden

**Alternatives considered**:
- RabbitMQ on AKS: More control but adds operational overhead
  (clustering, monitoring, upgrades). Viable but unnecessary for MVP.
- RabbitMQ via CloudAMQP: Managed but additional SaaS vendor and cost.

## 2. Front-end Framework: Blazor vs JS SPA

**Decision**: Blazor (WebAssembly + Server hybrid, PWA-capable)

**Rationale**:
- The portfolio and developer background are .NET-first
  (PRD: "matching a senior .NET background")
- Blazor enables sharing types, DTOs, and validation logic between
  front-end and back-end — reduces duplication and drift
- Blazor WebAssembly supports PWA (offline, installable) out of the box,
  meeting the spec's responsive web interface requirement
- Single language across the stack simplifies hiring, code review,
  and onboarding
- .NET 9 Blazor has significantly improved performance and
  interactivity compared to earlier versions

**Alternatives considered**:
- React: Largest ecosystem, best PWA support, larger hiring pool.
  Split-language stack adds complexity for a .NET-focused team.
- Vue: Good PWA support, simpler than React, but same
  multi-language concern.
