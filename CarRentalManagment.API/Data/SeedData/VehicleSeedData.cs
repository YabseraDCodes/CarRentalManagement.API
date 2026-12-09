using CarRentalManagment.API.Models;

namespace CarRentalManagment.API.Data.SeedData
{
    public static class VehicleSeedData
    {
        public static List<Vehicle> Vehicles { get; } =
        [
            new Vehicle
            {
                Id = 1,
                Brand = "Toyota",
                Model = "Corolla",
                Year = 2022,
                LicensePlate = "AA-12345",
                Color = "White",
                PricePerDay = 1800m,
                IsAvailable = true,
                RentalAgencyId = 1
            },
            new Vehicle
            {
                Id = 2,
                Brand = "Toyota",
                Model = "Land Cruiser",
                Year = 2021,
                LicensePlate = "AA-23456",
                Color = "Black",
                PricePerDay = 4500m,
                IsAvailable = false,
                RentalAgencyId = 1
            },
            new Vehicle
            {
                Id = 3,
                Brand = "Hyundai",
                Model = "Tucson",
                Year = 2023,
                LicensePlate = "AA-34567",
                Color = "Silver",
                PricePerDay = 2800m,
                IsAvailable = true,
                RentalAgencyId = 1
            },
            new Vehicle
            {
                Id = 4,
                Brand = "Suzuki",
                Model = "Swift",
                Year = 2020,
                LicensePlate = "HU-11111",
                Color = "Red",
                PricePerDay = 1200m,
                IsAvailable = true,
                RentalAgencyId = 2
            },
            new Vehicle
            {
                Id = 5,
                Brand = "Nissan",
                Model = "Patrol",
                Year = 2019,
                LicensePlate = "HU-22222",
                Color = "Blue",
                PricePerDay = 4000m,
                IsAvailable = true,
                RentalAgencyId = 2
            },
            new Vehicle
            {
                Id = 6,
                Brand = "Volkswagen",
                Model = "Golf",
                Year = 2024,
                LicensePlate = "AA-45678",
                Color = "Gray",
                PricePerDay = 2200m,
                IsAvailable = false,
                RentalAgencyId = 3
            },
            new Vehicle
            {
                Id = 7,
                Brand = "Toyota",
                Model = "Hiace",
                Year = 2018,
                LicensePlate = "AA-56789",
                Color = "White",
                PricePerDay = 3000m,
                IsAvailable = true,
                RentalAgencyId = 3
            }
        ];
    }
}
