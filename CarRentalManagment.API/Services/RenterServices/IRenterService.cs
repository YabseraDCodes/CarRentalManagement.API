namespace CarRentalManagement.API.Services.Renters;

public interface IRenterService
{
    List<RenterDTO> GetAll(RenterQuery query);
    RenterDTO? GetById(int id);
}
