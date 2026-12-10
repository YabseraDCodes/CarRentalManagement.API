namespace CarRentalManagement.API.DTOs;

public class CreateRentDTO
{
	public int VehicleId { get; set; }
	public int RentalAgencyId { get; set; }
	public int RenterId { get; set; }
	public DateTime StartDate { get; set; }
	public DateTime EndDate { get; set; }
}