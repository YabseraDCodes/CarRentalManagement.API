namespace CarRentalManagement.API.Services.Rents;

public class RentService : IRentService
{
    private readonly List<Rent> allRents = RentSeedData.Rents;
    private static readonly List<Rent> _rents = new List<Rent>();

    private static int _nextId = 1;
    private static int _nextRenterId = 1;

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

    public Rent? GetById(int id) => _rents.FirstOrDefault(rent => rent.Id == id);

    public Rent CreateRent(CreateRentDTO createDTO)
    {
        Rent r = new Rent
        {
            Id = _nextId++,
            VehicleId = createDTO.VehicleId,
            RentalAgencyId = createDTO.RentalAgencyId,
            RenterName = createDTO.RenterName,
            RenterId = createDTO.RenterId ?? _nextRenterId++,
            RenterPhone = createDTO.RenterPhone,
            StartDate = createDTO.StartDate,
            EndDate = createDTO.EndDate,
            TotalPrice = createDTO.TotalPrice,
            RentalStatus = RentalStatus.Approved
        };

        _rents.Add(r);
        return r;
    }
}
