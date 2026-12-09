using CarRentalManagment.API.Models;

namespace CarRentalManagment.API.Data.SeedData
{
    public static class RentalAgencySeedData
    {
        public static List<RentalAgency> Agencies { get; } =
        [
            new RentalAgency
            {
                Id = 1,
                Name = "Horizon Wheels",
                Address = "Bole Road, Addis Ababa",
                PhoneNumber = "+251911100001",
                Email = "contact@horizonwheels.et",
                OwnerName = "Sara Bekele",
                OwnerAddress = "CMC, Addis Ababa"
            },
            new RentalAgency
            {
                Id = 2,
                Name = "Rift Valley Rentals",
                Address = "Lake Road, Hawassa",
                PhoneNumber = "+251911100002",
                Email = "info@riftvalleyrentals.et",
                OwnerName = "Daniel Tesfaye",
                OwnerAddress = "Piazza, Hawassa"
            },
            new RentalAgency
            {
                Id = 3,
                Name = "Merkato Motors",
                Address = "Addis Ketema, Addis Ababa",
                PhoneNumber = "+251911100003",
                Email = "hello@merkatomotors.et",
                OwnerName = "Hana Girma",
                OwnerAddress = "Merkato, Addis Ababa"
            }
        ];
    }
}
