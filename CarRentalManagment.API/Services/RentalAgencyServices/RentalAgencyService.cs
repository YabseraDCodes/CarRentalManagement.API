namespace CarRentalManagement.API.Services.RentalAgencies;

public class RentalAgencyService : IRentalAgencyService
{
    private readonly List<RentalAgency> allAgencies = RentalAgencySeedData.Agencies;

    public List<RentalAgencyDTO> GetAll(RentalAgencyQuery query)
    {
        var filteredResult = allAgencies
            .Where(a => string.IsNullOrWhiteSpace(query.Name) || a.Name.Contains(query.Name, StringComparison.OrdinalIgnoreCase))
            .Where(a => string.IsNullOrWhiteSpace(query.Address) || a.Address.Contains(query.Address, StringComparison.OrdinalIgnoreCase))
            .ToList();

        var result = filteredResult.Select(a => a.ToDTO()).ToList();

        return result;
    }

    public RentalAgencyDTO? GetById(int id)
    {
        var agency = allAgencies.FirstOrDefault(agency => agency.Id == id);
        return agency?.ToDTO();
    }
}
