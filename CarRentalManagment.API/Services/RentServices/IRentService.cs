namespace CarRentalManagement.API.Services.Rents;

public interface IRentService
{
    List<Rent> GetAll(RentQuery query);
    Rent? GetById(int id);
    Rent CreateRent(CreateRentDTO createDTO);
}
