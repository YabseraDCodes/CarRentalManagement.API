namespace CarRentalManagement.API.Services.RentalAgencies;

public interface IRentalAgencyService
{
    List<RentalAgencyDTO> GetAll(RentalAgencyQuery query);
    RentalAgencyDTO? GetById(int id);
}
