namespace CarRentalManagement.API.Services.Vehicles;

public interface IVehicleService
{
    List<Vehicle> GetAll();
    Vehicle? GetById(int id);
}