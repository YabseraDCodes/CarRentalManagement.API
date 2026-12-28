namespace CarRentalManagement.API.Services.AuthServices;

public interface IAuthService
{
    Result<UserResponseDTO> Register(RegisterDTO dto);
    Result<AuthResponseDTO> Login(LoginDTO dto);
    Result<AuthResponseDTO> Refresh(string refreshToken);
    void Logout(string refreshToken);
}
