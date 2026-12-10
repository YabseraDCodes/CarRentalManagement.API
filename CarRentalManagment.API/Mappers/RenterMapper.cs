namespace CarRentalManagement.API.Mappers;

public static class RenterMapper
{
    public static RenterDTO ToDTO(this Renter renter)
    {
        return new RenterDTO(
            renter.Id,
            renter.FirstName,
            renter.LastName,
            renter.Address,
            renter.PhoneNumber,
            renter.Email);
    }
}
