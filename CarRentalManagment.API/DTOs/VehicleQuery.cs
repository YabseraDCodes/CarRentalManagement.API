namespace CarRentalManagement.API.DTOs;

public  class VehicleQuery
{
    public bool? IsAvailable { get; set; }
    public int? AgencyId { get; set; }
}