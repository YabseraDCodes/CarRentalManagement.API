namespace CarRentalManagement.API.Services.AuthServices;

public interface ITokenService
{
    string CreateAccessToken(User user);
    string CreateRefreshToken();
}
