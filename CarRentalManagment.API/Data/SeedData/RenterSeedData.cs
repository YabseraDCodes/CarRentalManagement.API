using CarRentalManagment.API.Models;

namespace CarRentalManagment.API.Data.SeedData
{
    public static class RenterSeedData
    {
        public static List<Renter> Renters { get; } =
        [
            new Renter
            {
                Id = 1,
                FirstName = "Abel",
                LastName = "Mekonnen",
                Address = "Bole, Addis Ababa",
                PhoneNumber = "+251911200001",
                Email = "abel.mekonnen@email.com",
                NationalID = 100200301
            },
            new Renter
            {
                Id = 2,
                FirstName = "Meron",
                LastName = "Alemu",
                Address = "Kazanchis, Addis Ababa",
                PhoneNumber = "+251911200002",
                Email = "meron.alemu@email.com",
                NationalID = 100200302
            },
            new Renter
            {
                Id = 3,
                FirstName = "Yonas",
                LastName = "Tadesse",
                Address = "Tabor, Hawassa",
                PhoneNumber = "+251911200003",
                Email = "yonas.tadesse@email.com",
                NationalID = 100200303
            },
            new Renter
            {
                Id = 4,
                FirstName = "Liya",
                LastName = "Bekele",
                Address = "Sarbet, Addis Ababa",
                PhoneNumber = "+251911200004",
                Email = "liya.bekele@email.com",
                NationalID = 100200304
            }
        ];
    }
}
