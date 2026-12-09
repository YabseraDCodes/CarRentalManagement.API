namespace CarRentalManagement.API.Services.Renters;

public class RenterService : IRenterService
{
    private readonly List<Renter> allRenters = RenterSeedData.Renters;

    public List<Renter> GetAll() => allRenters;

    public Renter? GetById(int id) => allRenters.FirstOrDefault(renter => renter.Id == id);
}
