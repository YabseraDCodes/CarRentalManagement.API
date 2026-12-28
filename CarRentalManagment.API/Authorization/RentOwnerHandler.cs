using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace CarRentalManagement.API.Authorization;

public class RentOwnerHandler : AuthorizationHandler<OperationAuthorizationRequirement, Rent>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        OperationAuthorizationRequirement requirement,
        Rent resource)
    {
        if (context.User.IsInRole("Renter"))
        {
            var renterId = context.User.FindFirstValue("renterId");
            if (renterId is not null && resource.RenterId.ToString() == renterId)
            {
                context.Succeed(requirement);
            }
        }

        if (context.User.IsInRole("RentalAgency") && requirement.Name == RentOperations.Read.Name)
        {
            var agencyId = context.User.FindFirstValue("rentalAgencyId");
            if (agencyId is not null && resource.RentalAgencyId.ToString() == agencyId)
            {
                context.Succeed(requirement);
            }
        }

        return Task.CompletedTask;
    }
}
