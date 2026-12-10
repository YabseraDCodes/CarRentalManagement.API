namespace CarRentalManagement.API.Services.Vehicles;

public interface IVehicleService
{
    PaginatedResultDTO<Vehicle> GetAll(VehicleQuery query);
    Vehicle? GetById(int id);
}