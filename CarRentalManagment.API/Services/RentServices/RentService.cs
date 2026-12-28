using CarRentalManagement.API.Notifications;

namespace CarRentalManagement.API.Services.Rents;

public class RentService : IRentService
{
    private readonly List<Rent> allRents = RentSeedData.Rents;
    private static readonly List<Rent> _rents = new List<Rent>();

    private static int _nextId = 1;
    private static int _nextRenterId = 1;

    private readonly IVehicleService _vehicleService;
    private readonly IEventBus _events;
    private readonly IRentStatusNotifier _statusNotifier;

    public RentService(
        IVehicleService vehicleService,
        IEventBus events,
        IRentStatusNotifier statusNotifier)
    {
        _vehicleService = vehicleService;
        _events = events;
        _statusNotifier = statusNotifier;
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

    public async Task<Result<Rent>> CreateRentAsync(CreateRentDTO createDTO)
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

        // Enqueue onto background Channel<T> and return immediately
        await _events.RaiseAsync(new RentCreatedEvent(
            r.Id,
            r.RenterId,
            r.RenterName,
            r.RenterPhone,
            r.TotalPrice,
            DateTime.UtcNow));

        return Result<Rent>.Ok(r);
    }

    public async Task<Result<Rent>> UpdateStatusAsync(int id, RentalStatus status, CancellationToken ct = default)
    {
        var rent = GetById(id);
        if (rent is null)
        {
            return Result<Rent>.Fail("RENT_NOT_FOUND", $"Rent with ID {id} not found.", 404);
        }

        rent.RentalStatus = status;
        await _statusNotifier.NotifyStatusChangedAsync(rent.Id, status, ct);

        return Result<Rent>.Ok(rent);
    }
}
