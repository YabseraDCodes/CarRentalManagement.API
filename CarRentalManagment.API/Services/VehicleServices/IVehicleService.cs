namespace CarRentalManagement.API.Services.Vehicles;

public interface IVehicleService
{
    List<Vehicle> GetAll(VehicleQuery query);
    Vehicle? GetById(int id);
}