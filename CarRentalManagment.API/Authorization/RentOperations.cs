using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace CarRentalManagement.API.Authorization;

public static class RentOperations
{
    public static readonly OperationAuthorizationRequirement Read = new()
    {
        Name = nameof(Read)
    };

    public static readonly OperationAuthorizationRequirement Cancel = new()
    {
        Name = nameof(Cancel)
    };
}
