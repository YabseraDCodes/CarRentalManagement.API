using CarRentalManagment.API.Models;

namespace CarRentalManagment.API.Data.SeedData
{
    public static class RentSeedData
    {
        public static List<Rent> Rents { get; } =
        [
            new Rent
            {
                Id = 1,
                VehicleId = 2,
                RentalAgencyId = 1,
                RenterId = 1,
                StartDate = new DateTime(2026, 12, 1),
                EndDate = new DateTime(2026, 12, 6),
                TotalPrice = 22500m,
                RentalStatus = RentalStatus.Active
            },
            new Rent
            {
                Id = 2,
                VehicleId = 6,
                RentalAgencyId = 3,
                RenterId = 2,
                StartDate = new DateTime(2026, 12, 10),
                EndDate = new DateTime(2026, 12, 13),
                TotalPrice = 6600m,
                RentalStatus = RentalStatus.Approved
            },
            new Rent
            {
                Id = 3,
                VehicleId = 1,
                RentalAgencyId = 1,
                RenterId = 3,
                StartDate = new DateTime(2026, 11, 2),
                EndDate = new DateTime(2026, 11, 5),
                TotalPrice = 5400m,
                RentalStatus = RentalStatus.Completed
            },
            new Rent
            {
                Id = 4,
                VehicleId = 4,
                RentalAgencyId = 2,
                RenterId = 4,
                StartDate = new DateTime(2026, 12, 20),
                EndDate = new DateTime(2026, 12, 22),
                TotalPrice = 2400m,
                RentalStatus = RentalStatus.Pending
            },
            new Rent
            {
                Id = 5,
                VehicleId = 5,
                RentalAgencyId = 2,
                RenterId = 1,
                StartDate = new DateTime(2026, 11, 15),
                EndDate = new DateTime(2026, 11, 18),
                TotalPrice = 12000m,
                RentalStatus = RentalStatus.Cancelled
            }
        ];
    }
}
