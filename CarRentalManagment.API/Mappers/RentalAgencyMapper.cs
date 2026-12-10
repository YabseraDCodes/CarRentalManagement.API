namespace CarRentalManagement.API.Mappers;

public static class RentalAgencyMapper
{
    public static RentalAgencyDTO ToDTO(this RentalAgency agency)
    {
        return new RentalAgencyDTO
            (
                agency.Id,
                agency.Name,
                agency.Address,
                agency.PhoneNumber,
                agency.Email
            );
    }
}
