using System.Threading.Channels;
using PaymentService.Application.Abstractions.Events;

namespace PaymentService.Infrastructure.Events;

// Bellek içi kuyruk. Gerçekte RabbitMQ, Azure Service Bus, Kafka vb. olur.
public sealed class InMemoryEventBus : IEventBus
{
    private readonly Channel<object> _channel = Channel.CreateUnbounded<object>();

    public ChannelReader<object> Reader => _channel.Reader;

    public ValueTask PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken = default) where TEvent : class =>
        _channel.Writer.WriteAsync(@event, cancellationToken);
}
