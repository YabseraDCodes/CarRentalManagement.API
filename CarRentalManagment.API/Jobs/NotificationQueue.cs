using System.Threading.Channels;
using CarRentalManagement.API.Notifications;

namespace CarRentalManagement.API.Jobs;

public class NotificationQueue
{
    private readonly Channel<RentCreatedEvent> _channel =
        Channel.CreateBounded<RentCreatedEvent>(1000);

    public int ApproximateCount => _channel.Reader.CanCount ? _channel.Reader.Count : 0;

    // Never pass the HTTP request CancellationToken here; once enqueued, the job outlives the request
    public ValueTask EnqueueAsync(RentCreatedEvent evt)
        => _channel.Writer.WriteAsync(evt, CancellationToken.None);

    public IAsyncEnumerable<RentCreatedEvent> ReadAllAsync(CancellationToken ct)
        => _channel.Reader.ReadAllAsync(ct);
}
