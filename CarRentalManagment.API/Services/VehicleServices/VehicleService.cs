namespace CarRentalManagement.API.Services.Vehicles;


public class VehicleService : IVehicleService
{
    private readonly List<Vehicle> allVehicles = VehicleSeedData.Vehicles;

    public List<Vehicle> GetAll()
    {
        return allVehicles;
    }

    public Vehicle? GetById(int id)
    {
        var result = allVehicles.FirstOrDefault(v => v.Id == id);

        return result;
    }
}