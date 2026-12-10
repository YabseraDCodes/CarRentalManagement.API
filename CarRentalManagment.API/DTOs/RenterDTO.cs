namespace CarRentalManagement.API.DTOs;

public record RenterDTO(
    int Id,
    string FirstName,
    string LastName,
    string Address,
    string PhoneNumber,
    string Email
);
