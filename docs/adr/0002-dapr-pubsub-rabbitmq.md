# 0002. Services communicate through Dapr, pub/sub over RabbitMQ

Status: Accepted

## Context
Contexts need to tell each other when something happens (a proposal is submitted, a case is decided) without being tightly coupled.

## Decision
- Each service has a Dapr sidecar (AppHost: `WithDaprSidecar`). The default is asynchronous pub/sub; service invocation only when an immediate answer is truly needed.
- The broker is RabbitMQ, component `pubsub` in `dapr/components/pubsub.yaml`.
- Retry: 3 times, 5 seconds apart (`dapr/components/resiliency.yaml`), then the message goes to the `<topic>.dlq` topic.

## Consequences
- Service code only knows the Dapr API (`DaprClient`, `[Topic]`); the broker can change by changing the component.
- Dapr delivers at least once: every handler must be idempotent.
- The RabbitMQ component does not retry by default (`requeueInFailure` is false), so `resiliency.yaml` is required.
- Verified 2026-11-28: a handler returning 500 was called 4 times, then the message went to the DLQ.
