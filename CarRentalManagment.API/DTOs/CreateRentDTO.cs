using System.ComponentModel.DataAnnotations;
namespace CarRentalManagement.API.DTOs;


public record CreateRentDTO
{
	[Range(1, int.MaxValue, ErrorMessage = "ID must be positive.")]
	public int VehicleId { get; init; }
    [Range(1, int.MaxValue, ErrorMessage = "ID must be positive.")]
    public int RentalAgencyId { get; init; }
    [Required(ErrorMessage = "Customer name is required.")]
    public string RenterName { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "ID must be positive.")]
    public int? RenterId { get; set; }
    [Required(ErrorMessage = "Customer's phone is required.")]
    [EthiopianMobile]
    public string RenterPhone { get; init; }
	public DateTime StartDate { get; init; }
	public DateTime EndDate { get; init; }
    [Required(ErrorMessage = "Total price is required.")]
    [ETBAttribute]
    public decimal TotalPrice { get; init; }
}
