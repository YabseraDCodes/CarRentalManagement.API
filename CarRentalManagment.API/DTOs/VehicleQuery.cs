namespace CarRentalManagement.API.DTOs;

public  class VehicleQuery
{
    public bool? IsAvailable { get; set; }
    public int? AgencyId { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 3;
}