namespace CarRentalManagement.API.Services.RentalAgencies;

public class RentalAgencyService : IRentalAgencyService
{
    private readonly List<RentalAgency> allAgencies = RentalAgencySeedData.Agencies;

    public List<RentalAgency> GetAll() => allAgencies;

    public RentalAgency? GetById(int id) => allAgencies.FirstOrDefault(agency => agency.Id == id);
}
