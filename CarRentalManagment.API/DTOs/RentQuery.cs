namespace CarRentalManagement.API.DTOs;

public class RentQuery
{
    public int? VehicleId { get; set; }
    public int? RentalAgencyId { get; set; }
    public int? RenterId { get; set; }
    public RentalStatus? Status { get; set; }
    public DateTime? StartDateFrom { get; set; }
    public DateTime? StartDateTo { get; set; }
    public decimal TotalPrice { get; set; }
}
