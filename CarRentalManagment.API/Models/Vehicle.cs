namespace CarRentalManagment.API.Models
{
    public class Vehicle
    {
        public int Id { get; set; }
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; }
        public string LicensePlate { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public decimal PricePerDay { get; set; }
        public bool IsAvailable { get; set; }
        public int RentalAgencyId { get; set; }
        public string? PhotoFileName { get; set; }
        public string? PhotoOriginalName { get; set; }
        public string? PhotoContentType { get; set; }
    }
}
