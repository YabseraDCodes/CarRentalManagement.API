namespace CarRentalManagement.API.Jobs;

public class OrphanedFileSweeper : BackgroundService
{
    private readonly string _uploadsRoot;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<OrphanedFileSweeper> _logger;

    public OrphanedFileSweeper(
        IWebHostEnvironment env,
        IServiceScopeFactory scopeFactory,
        ILogger<OrphanedFileSweeper> logger)
    {
        _uploadsRoot = Path.GetFullPath(Path.Combine(env.ContentRootPath, "..", "carrental-uploads"));
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                SweepOrphanedFiles();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Orphaned file sweep failed.");
            }

            try
            {
                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }
    }

    private void SweepOrphanedFiles()
    {
        if (!Directory.Exists(_uploadsRoot))
            return;

        using var scope = _scopeFactory.CreateScope();
        var vehicles = scope.ServiceProvider.GetRequiredService<IVehicleService>();
        var rents = scope.ServiceProvider.GetRequiredService<IRentService>();

        var referencedFiles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var v in vehicles.GetAll(new VehicleQuery()).Data)
        {
            if (!string.IsNullOrEmpty(v.PhotoFileName))
                referencedFiles.Add(v.PhotoFileName);
        }

        foreach (var r in rents.GetAll(new RentQuery()))
        {
            if (!string.IsNullOrEmpty(r.ConfirmationPhoto))
                referencedFiles.Add(r.ConfirmationPhoto);
        }

        var cutoff = DateTime.UtcNow.AddHours(-1);
        var deleted = 0;

        foreach (var filePath in Directory.EnumerateFiles(_uploadsRoot))
        {
            var fileName = Path.GetFileName(filePath);
            if (!referencedFiles.Contains(fileName) && File.GetCreationTimeUtc(filePath) < cutoff)
            {
                File.Delete(filePath);
                deleted++;
            }
        }

        if (deleted > 0)
        {
            _logger.LogInformation("OrphanedFileSweeper deleted {Count} unreferenced upload(s).", deleted);
        }
    }
}
