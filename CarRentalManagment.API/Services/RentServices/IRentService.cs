namespace CarRentalManagement.API.Services.Rents;

public interface IRentService
{
    List<Rent> GetAll();
    Rent? GetById(int id);
}
