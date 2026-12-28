using CarRentalManagement.API.Jobs;

namespace CarRentalManagement.API.Notifications;

public interface IEventBus
{
    ValueTask RaiseAsync(RentCreatedEvent evt);
}

public class InProcessEventBus : IEventBus
{
    private readonly NotificationQueue _queue;

    public InProcessEventBus(NotificationQueue queue)
    {
        _queue = queue;
    }

    public ValueTask RaiseAsync(RentCreatedEvent evt)
        => _queue.EnqueueAsync(evt);
}
