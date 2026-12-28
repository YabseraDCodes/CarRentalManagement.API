namespace CarRentalManagement.API.Services.Rents;

public interface IRentService
{
    List<Rent> GetAll(RentQuery query);
    Rent? GetById(int id);
    Task<Result<Rent>> CreateRentAsync(CreateRentDTO createDTO);
    Task<Result<Rent>> UpdateStatusAsync(int id, RentalStatus status, CancellationToken ct = default);
}
