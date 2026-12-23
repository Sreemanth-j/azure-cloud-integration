namespace ServiceBusWorker;

/// <summary>
/// Broker-agnostic message handler showing the application boundary used by
/// an Azure Service Bus processor. Wire this handler to the Azure.Messaging.ServiceBus
/// SDK in a host project and complete messages only after successful processing.
/// </summary>
public sealed class MessageProcessor(ILogger<MessageProcessor> logger)
{
    public async Task ProcessAsync(string messageId, string body, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(messageId))
            throw new ArgumentException("A message ID is required.", nameof(messageId));

        logger.LogInformation("Processing message {MessageId}", messageId);
        await HandleBusinessOperationAsync(body, cancellationToken);
        logger.LogInformation("Processed message {MessageId}", messageId);
    }

    private static Task HandleBusinessOperationAsync(string body, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(body))
            throw new InvalidOperationException("Message body cannot be empty.");

        cancellationToken.ThrowIfCancellationRequested();
        // Replace with an idempotent application command.
        return Task.CompletedTask;
    }
}
