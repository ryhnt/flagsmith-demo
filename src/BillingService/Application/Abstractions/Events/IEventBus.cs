namespace BillingService.Application.Abstractions.Events;

// Write side bir değişikliği event olarak yayınlar; projection'lar bunu query store'a işler.
public interface IEventBus
{
    ValueTask PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken = default) where TEvent : class;
}
