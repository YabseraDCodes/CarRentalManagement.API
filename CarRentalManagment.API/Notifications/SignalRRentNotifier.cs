using CarRentalManagement.API.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace CarRentalManagement.API.Notifications;

public interface IRentStatusNotifier
{
    Task NotifyStatusChangedAsync(int rentId, RentalStatus status, CancellationToken ct = default);
}

public class SignalRRentNotifier : IRentStatusNotifier
{
    private readonly IHubContext<RentHub> _hub;

    public SignalRRentNotifier(IHubContext<RentHub> hub)
    {
        _hub = hub;
    }

    public Task NotifyStatusChangedAsync(int rentId, RentalStatus status, CancellationToken ct = default)
    {
        var payload = new RentStatusDto(rentId, status.ToString());
        return _hub.Clients
            .Group($"rent-{rentId}")
            .SendAsync(RentHubEvents.RentStatusChanged, payload, ct);
    }
}
