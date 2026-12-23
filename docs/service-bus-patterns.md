# Azure Service Bus processing patterns

The sample `MessageProcessor` isolates business processing from the broker transport.

## Recommended host responsibilities
- Create an Azure Service Bus processor with explicit concurrency and prefetch settings.
- Pass the message ID, body, and cancellation token to the application handler.
- Complete the message only after successful processing.
- Abandon or allow retry for transient failures; route repeatedly failing messages to a dead-letter queue.
- Make handlers idempotent because message delivery can be repeated.
- Use Managed Identity where supported rather than storing connection strings.

The repository contains a transport-agnostic handler example. It is not yet wired to a live Azure namespace, and no cloud resources are provisioned by this sample.
