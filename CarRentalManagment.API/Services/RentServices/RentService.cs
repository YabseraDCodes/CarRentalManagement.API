namespace CarRentalManagement.API.Services.Rents;

public class RentService : IRentService
{
    private readonly List<Rent> allRents = RentSeedData.Rents;

    public List<Rent> GetAll(RentQuery query)
    {
        return allRents
            .Where(rent => query.VehicleId == null || rent.VehicleId == query.VehicleId)
            .Where(rent => query.RentalAgencyId == null || rent.RentalAgencyId == query.RentalAgencyId)
            .Where(rent => query.RenterId == null || rent.RenterId == query.RenterId)
            .Where(rent => query.Status == null || rent.RentalStatus == query.Status)
            .Where(rent => query.StartDateFrom == null || rent.StartDate >= query.StartDateFrom)
            .Where(rent => query.StartDateTo == null || rent.StartDate <= query.StartDateTo)
            .ToList();
    }

    public Rent? GetById(int id) => allRents.FirstOrDefault(rent => rent.Id == id);
}
