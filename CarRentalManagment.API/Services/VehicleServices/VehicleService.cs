namespace CarRentalManagement.API.Services.Vehicles;


public class VehicleService : IVehicleService
{
    private readonly List<Vehicle> allVehicles = VehicleSeedData.Vehicles;

    public List<Vehicle> GetAll(VehicleQuery query)
    {
        var result = allVehicles
            .Where(v => query.IsAvailable == null || query.IsAvailable == v.IsAvailable)
            .Where(v => query.AgencyId == null || query.AgencyId == v.RentalAgencyId)
            .ToList();

        return result;
    }

    public Vehicle? GetById(int id)
    {
        var result = allVehicles.FirstOrDefault(v => v.Id == id);

        return result;
    }
}