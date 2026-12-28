namespace CarRentalManagement.API.Services.PhotoServices;

public interface IPhotoService
{
    Task<Result<PhotoDTO>> StoreAsync(IFormFile? file, string urlPrefix, CancellationToken ct = default);
    Task<Stream?> OpenAsync(string storedName, CancellationToken ct = default);
    Task DeleteAsync(string storedName, CancellationToken ct = default);
}
