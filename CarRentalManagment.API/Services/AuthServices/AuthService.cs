using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace CarRentalManagement.API.Services.AuthServices;

public class AuthService : IAuthService
{
    private static readonly List<User> _users = [.. UserSeedData.Users];
    private static readonly List<RefreshToken> _refreshTokens = new();
    private static int _nextUserId = _users.Count + 1;
    private static int _nextRenterId = RenterSeedData.Renters.Count + 1;
    private static int _nextAgencyId = RentalAgencySeedData.Agencies.Count + 1;

    private readonly PasswordHasher<User> _hasher = new();
    private readonly ITokenService _tokenService;
    private readonly JwtOptions _jwtOptions;

    public AuthService(ITokenService tokenService, IOptions<JwtOptions> jwtOptions)
    {
        _tokenService = tokenService;
        _jwtOptions = jwtOptions.Value;
    }

    public Result<UserResponseDTO> Register(RegisterDTO dto)
    {
        if (_users.Any(u => u.PhoneNumber == dto.PhoneNumber))
        {
            return Result<UserResponseDTO>.Fail(
                "PHONE_ALREADY_REGISTERED",
                "A user with this phone number already exists.",
                409);
        }

        if (dto.Role is not ("Renter" or "RentalAgency"))
        {
            return Result<UserResponseDTO>.Fail(
                "INVALID_ROLE",
                "Role must be either 'Renter' or 'RentalAgency'.",
                400);
        }

        var user = new User
        {
            Id = _nextUserId++,
            FullName = dto.FullName,
            PhoneNumber = dto.PhoneNumber,
            Role = dto.Role,
            RenterId = dto.Role == "Renter" ? _nextRenterId++ : null,
            RentalAgencyId = dto.Role == "RentalAgency" ? _nextAgencyId++ : null
        };

        user.PasswordHash = _hasher.HashPassword(user, dto.Password);
        _users.Add(user);

        return Result<UserResponseDTO>.Ok(new UserResponseDTO
        {
            Id = user.Id,
            FullName = user.FullName,
            PhoneNumber = user.PhoneNumber,
            Role = user.Role,
            RenterId = user.RenterId,
            RentalAgencyId = user.RentalAgencyId
        });
    }

    public Result<AuthResponseDTO> Login(LoginDTO dto)
    {
        var user = _users.FirstOrDefault(u => u.PhoneNumber == dto.PhoneNumber);

        if (user is null)
        {
            return Result<AuthResponseDTO>.Fail(
                "INVALID_CREDENTIALS",
                "Invalid phone or password.",
                401);
        }

        var verifyResult = _hasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
        if (verifyResult == PasswordVerificationResult.Failed)
        {
            return Result<AuthResponseDTO>.Fail(
                "INVALID_CREDENTIALS",
                "Invalid phone or password.",
                401);
        }

        return Result<AuthResponseDTO>.Ok(IssueTokenPair(user));
    }

    public Result<AuthResponseDTO> Refresh(string refreshToken)
    {
        var existing = _refreshTokens.FirstOrDefault(t => t.Token == refreshToken);

        if (existing is null)
        {
            return Result<AuthResponseDTO>.Fail(
                "INVALID_REFRESH_TOKEN",
                "Invalid refresh token.",
                401);
        }

        // If a revoked token is reused, revoke all active tokens for this user
        if (existing.RevokedUtc is not null)
        {
            foreach (var token in _refreshTokens.Where(t => t.UserId == existing.UserId && t.IsActive))
            {
                token.RevokedUtc = DateTime.UtcNow;
            }

            return Result<AuthResponseDTO>.Fail(
                "REFRESH_TOKEN_REUSED",
                "Refresh token has been revoked.",
                401);
        }

        if (!existing.IsActive)
        {
            return Result<AuthResponseDTO>.Fail(
                "REFRESH_TOKEN_EXPIRED",
                "Refresh token has expired.",
                401);
        }

        var user = _users.FirstOrDefault(u => u.Id == existing.UserId);
        if (user is null)
        {
            return Result<AuthResponseDTO>.Fail(
                "INVALID_REFRESH_TOKEN",
                "Invalid refresh token.",
                401);
        }

        var newPair = IssueTokenPair(user);
        existing.RevokedUtc = DateTime.UtcNow;
        existing.ReplacedBy = newPair.RefreshToken;

        return Result<AuthResponseDTO>.Ok(newPair);
    }

    public void Logout(string refreshToken)
    {
        var existing = _refreshTokens.FirstOrDefault(t => t.Token == refreshToken);
        if (existing is not null && existing.RevokedUtc is null)
        {
            existing.RevokedUtc = DateTime.UtcNow;
        }
    }

    private AuthResponseDTO IssueTokenPair(User user)
    {
        var accessToken = _tokenService.CreateAccessToken(user);
        var refreshTokenString = _tokenService.CreateRefreshToken();

        _refreshTokens.Add(new RefreshToken
        {
            Token = refreshTokenString,
            UserId = user.Id,
            ExpiresUtc = DateTime.UtcNow.AddDays(_jwtOptions.RefreshTokenDays)
        });

        return new AuthResponseDTO
        {
            AccessToken = accessToken,
            RefreshToken = refreshTokenString,
            ExpiresInMinutes = _jwtOptions.AccessTokenMinutes
        };
    }
}
