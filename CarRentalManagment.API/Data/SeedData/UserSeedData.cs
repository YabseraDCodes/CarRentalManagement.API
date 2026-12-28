using Microsoft.AspNetCore.Identity;

namespace CarRentalManagment.API.Data.SeedData;

public static class UserSeedData
{
    public static List<User> Users { get; } = CreateSeedUsers();

    private static List<User> CreateSeedUsers()
    {
        var hasher = new PasswordHasher<User>();

        var abel = new User
        {
            Id = 1,
            FullName = "Abel Mekonnen",
            PhoneNumber = "+251911200001",
            Role = "Renter",
            RenterId = 1
        };
        abel.PasswordHash = hasher.HashPassword(abel, "Pass1234!");

        var meron = new User
        {
            Id = 2,
            FullName = "Meron Alemu",
            PhoneNumber = "+251911200002",
            Role = "Renter",
            RenterId = 2
        };
        meron.PasswordHash = hasher.HashPassword(meron, "Pass1234!");

        var sara = new User
        {
            Id = 3,
            FullName = "Sara Bekele",
            PhoneNumber = "+251911100001",
            Role = "RentalAgency",
            RentalAgencyId = 1
        };
        sara.PasswordHash = hasher.HashPassword(sara, "Pass1234!");

        return [abel, meron, sara];
    }
}
