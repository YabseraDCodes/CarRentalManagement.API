namespace CarRentalManagment.API.Models;

public enum ComplaintCategory
{
    Late,
    VehicleIssue,
    Billing,
    Staff,
    Cleanliness,
    Other
}

public class Complaint
{
    public int Id { get; set; }
    public int RentId { get; set; }
    public int RenterId { get; set; }
    public string Text { get; set; } = string.Empty;
    public ComplaintCategory Category { get; set; } = ComplaintCategory.Other;
    public double Confidence { get; set; }
    public bool IsClassified { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
