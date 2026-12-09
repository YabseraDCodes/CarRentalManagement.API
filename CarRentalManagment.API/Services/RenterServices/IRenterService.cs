namespace CarRentalManagement.API.Services.Renters;

public interface IRenterService
{
    List<Renter> GetAll();
    Renter? GetById(int id);
}
