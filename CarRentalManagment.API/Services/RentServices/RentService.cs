namespace CarRentalManagement.API.Services.Rents;

public class RentService : IRentService
{
    private readonly List<Rent> allRents = RentSeedData.Rents;

    public List<Rent> GetAll() => allRents;

    public Rent? GetById(int id) => allRents.FirstOrDefault(rent => rent.Id == id);
}
