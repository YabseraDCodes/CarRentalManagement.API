namespace CarRentalManagement.API.Storage;

public interface IFileStorage
{
    Task<string> SaveAsync(Stream content, string storedName, CancellationToken ct = default);
    Task<Stream?> OpenAsync(string storedName, CancellationToken ct = default);
    Task DeleteAsync(string storedName, CancellationToken ct = default);
}
