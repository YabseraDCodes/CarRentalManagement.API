namespace CarRentalManagement.API.Services.Renters;

public class RenterService : IRenterService
{
    private readonly List<Renter> allRenters = RenterSeedData.Renters;

    public List<RenterDTO> GetAll(RenterQuery query)
    {
        return allRenters
            .Where(renter => query.FirstName == null || renter.FirstName.Contains(query.FirstName, StringComparison.OrdinalIgnoreCase))
            .Where(renter => query.LastName == null || renter.LastName.Contains(query.LastName, StringComparison.OrdinalIgnoreCase))
            .Select(renter => renter.ToDTO())
            .ToList();
    }

    public RenterDTO? GetById(int id)
    {
        var renter = allRenters.FirstOrDefault(renter => renter.Id == id);
        return renter?.ToDTO();
    }
}
