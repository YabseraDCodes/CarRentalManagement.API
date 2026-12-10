namespace CarRentalManagement.API.Services.Vehicles;


public class VehicleService : IVehicleService
{
    private readonly List<Vehicle> allVehicles = VehicleSeedData.Vehicles;

    public PaginatedResultDTO<Vehicle> GetAll(VehicleQuery query)
    {
        

        var result = allVehicles
            .Where(v => query.IsAvailable == null || query.IsAvailable == v.IsAvailable)
            .Where(v => query.AgencyId == null || query.AgencyId == v.RentalAgencyId)
            .ToList();

        var totalCount = result.Count;

        var toReturn = result
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToList();

        PaginatedResultDTO<Vehicle> resultDTO = new PaginatedResultDTO<Vehicle>
        {
            TotalCount = totalCount,
            Page = query.Page,
            PageSize = query.PageSize,
            Data = toReturn
        };

        return resultDTO;
    }

    public Vehicle? GetById(int id)
    {
        var result = allVehicles.FirstOrDefault(v => v.Id == id);

        return result;
    }
}