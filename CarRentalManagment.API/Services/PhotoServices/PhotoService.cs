using CarRentalManagement.API.Storage;

namespace CarRentalManagement.API.Services.PhotoServices;

public class PhotoService : IPhotoService
{
    private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

    private static readonly string[] AllowedExtensions =
    [
        ".jpg", ".jpeg", ".png", ".webp"
    ];

    private static readonly string[] AllowedContentTypes =
    [
        "image/jpeg", "image/png", "image/webp"
    ];

    private readonly IFileStorage _storage;

    public PhotoService(IFileStorage storage)
    {
        _storage = storage;
    }

    public async Task<Result<PhotoDTO>> StoreAsync(
        IFormFile? file,
        string urlPrefix,
        CancellationToken ct = default)
    {
        if (file is null || file.Length == 0)
        {
            return Result<PhotoDTO>.Fail("FILE_EMPTY", "The file is empty.", 400);
        }

        if (file.Length > MaxFileSizeBytes)
        {
            return Result<PhotoDTO>.Fail("FILE_TOO_LARGE", "Maximum size is 5 MB.", 400);
        }

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(ext))
        {
            return Result<PhotoDTO>.Fail(
                "FILE_TYPE_NOT_ALLOWED",
                "Only JPEG, PNG and WebP images are accepted.",
                400);
        }

        if (!AllowedContentTypes.Contains(file.ContentType, StringComparer.OrdinalIgnoreCase))
        {
            return Result<PhotoDTO>.Fail(
                "FILE_TYPE_NOT_ALLOWED",
                "Only JPEG, PNG and WebP images are accepted.",
                400);
        }

        await using var stream = file.OpenReadStream();
        var header = new byte[8];
        var bytesRead = await stream.ReadAsync(header.AsMemory(0, header.Length), ct);

        // Rewind before saving so the stored file does not lose its first 8 bytes
        stream.Position = 0;

        if (!FileSignature.IsValidHeader(header, bytesRead, ext))
        {
            return Result<PhotoDTO>.Fail(
                "INVALID_FILE_SIGNATURE",
                "The file contents do not match the declared image type.",
                400);
        }

        var storedName = $"{Guid.NewGuid():N}{ext}";
        await _storage.SaveAsync(stream, storedName, ct);

        var verifiedContentType = ext switch
        {
            ".png" => "image/png",
            ".webp" => "image/webp",
            _ => "image/jpeg"
        };

        return Result<PhotoDTO>.Ok(new PhotoDTO
        {
            StoredName = storedName,
            OriginalName = Path.GetFileName(file.FileName),
            ContentType = verifiedContentType,
            Url = urlPrefix
        });
    }

    public Task<Stream?> OpenAsync(string storedName, CancellationToken ct = default)
        => _storage.OpenAsync(storedName, ct);

    public Task DeleteAsync(string storedName, CancellationToken ct = default)
        => _storage.DeleteAsync(storedName, ct);
}
