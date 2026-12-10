namespace CarRentalManagement.API.Services.Rents;

public interface IRentService
{
    List<Rent> GetAll(RentQuery query);
    Rent? GetById(int id);
}
