namespace CarRentalManagement.API.Services.Rents;

public class RentService : IRentService
{
    private readonly List<Rent> allRents = RentSeedData.Rents;
    private static readonly List<Rent> _rents = new List<Rent>();

    private static int _nextId = 1;
    private static int _nextRenterId = 1;

    private readonly IVehicleService _vehicleService;

    public RentService(IVehicleService vehicleService)
    {
        _vehicleService = vehicleService;
    }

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

    public Rent? GetById(int id) =>
        _rents.FirstOrDefault(rent => rent.Id == id)
        ?? allRents.FirstOrDefault(rent => rent.Id == id);

    public Result<Rent> CreateRent(CreateRentDTO createDTO)
    {
        var vehicle = _vehicleService.GetById(createDTO.VehicleId);

        if(vehicle is null)
        {
            return Result<Rent>.Fail("VEHICLE_NOT_FOUND", $"Vehicle with ID {createDTO.VehicleId} not found.", 404);
        }

        if (!vehicle.IsAvailable)
        {
            return Result<Rent>.Fail("VEHICLE_NOT_AVAILABLE", $"Vehicle with ID {createDTO.VehicleId} is not available.", 409);
        }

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
        //return r
        return Result<Rent>.Ok(r);
    }
}
