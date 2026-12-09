namespace CarRentalManagement.API.Services.RentalAgencies;

public interface IRentalAgencyService
{
    List<RentalAgency> GetAll();
    RentalAgency? GetById(int id);
}
