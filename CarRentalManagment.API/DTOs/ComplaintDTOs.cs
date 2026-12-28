using System.ComponentModel.DataAnnotations;

namespace CarRentalManagement.API.DTOs;

public class CreateComplaintDTO
{
    [Required]
    [StringLength(1000, MinimumLength = 5)]
    public string Text { get; set; } = string.Empty;
}

public class UpdateRentStatusDTO
{
    [Required]
    public RentalStatus Status { get; set; }
}
