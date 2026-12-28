namespace CarRentalManagment.API.Models;

public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = "Renter";
    public int? RenterId { get; set; }
    public int? RentalAgencyId { get; set; }
}
