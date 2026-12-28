namespace CarRentalManagement.API.Storage;

public class LocalFileStorage : IFileStorage
{
    private readonly string _root;

    public LocalFileStorage(IWebHostEnvironment env)
    {
        // Keep uploads outside wwwroot and outside the project directory
        _root = Path.GetFullPath(Path.Combine(env.ContentRootPath, "..", "carrental-uploads"));
        Directory.CreateDirectory(_root);
    }

    public async Task<string> SaveAsync(Stream content, string storedName, CancellationToken ct = default)
    {
        var fullPath = ResolveSafePath(storedName);
        await using var fileStream = new FileStream(
            fullPath,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            bufferSize: 81920,
            useAsync: true);

        await content.CopyToAsync(fileStream, ct);
        return storedName;
    }

    public Task<Stream?> OpenAsync(string storedName, CancellationToken ct = default)
    {
        var fullPath = ResolveSafePath(storedName);
        if (!File.Exists(fullPath))
            return Task.FromResult<Stream?>(null);

        Stream stream = new FileStream(
            fullPath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            bufferSize: 81920,
            useAsync: true);

        return Task.FromResult<Stream?>(stream);
    }

    public Task DeleteAsync(string storedName, CancellationToken ct = default)
    {
        var fullPath = ResolveSafePath(storedName);
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }

        return Task.CompletedTask;
    }

    private string ResolveSafePath(string storedName)
    {
        var fullPath = Path.GetFullPath(Path.Combine(_root, storedName));
        if (!fullPath.StartsWith(_root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Invalid file reference.");
        }

        return fullPath;
    }
}
