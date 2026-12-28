using CarRentalManagement.API.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace CarRentalManagement.API.Hubs;

public static class RentHubEvents
{
    public const string RentStatusChanged = "RentStatusChanged";
}

public record RentStatusDto(int RentId, string Status);

[Authorize]
public class RentHub : Hub
{
    private readonly IRentService _rents;
    private readonly IAuthorizationService _auth;
    private readonly ILogger<RentHub> _logger;

    public RentHub(
        IRentService rents,
        IAuthorizationService auth,
        ILogger<RentHub> logger)
    {
        _rents = rents;
        _auth = auth;
        _logger = logger;
    }

    public async Task Watch(int rentId)
    {
        var rent = _rents.GetById(rentId);
        if (rent is null)
            throw new HubException("Rent not found.");

        // Reuse the Day 62 resource handler so renters cannot watch someone else's rent
        var can = await _auth.AuthorizeAsync(Context.User!, rent, RentOperations.Read);
        if (!can.Succeeded)
            throw new HubException("Not permitted.");

        await Groups.AddToGroupAsync(Context.ConnectionId, $"rent-{rentId}");
    }

    public override async Task OnConnectedAsync()
    {
        _logger.LogInformation("SignalR client connected: {ConnectionId}", Context.ConnectionId);
        await base.OnConnectedAsync();
    }
}
