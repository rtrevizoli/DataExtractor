using Microsoft.EntityFrameworkCore;
using DataExtractor.Models.Enums;
using DataExtractor.Data;
using DataExtractor.Services.Pdf;

namespace DataExtractor.Workers;

public class PdfProcessingWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<PdfProcessingWorker> _logger;
    private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(4);

    public PdfProcessingWorker(IServiceScopeFactory scopeFactory, ILogger<PdfProcessingWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("PDF processing worker started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                // Fetch pending jobs
                var pending = await db.UploadFiles
                    .Where(f => f.StatusId == (int)UploadStatus.Pending
                            || f.StatusId == (int)UploadStatus.Error)
                    .OrderBy(f => f.StatusId)
                    .ThenBy(f => f.UploadedAt)
                    .Take(1)
                    .ToListAsync(stoppingToken);

                if (pending.Count == 0)
                {
                    _logger.LogInformation("Waiting for entry");
                    await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
                    continue;
                }

                foreach (var file in pending)
                {
                    await _semaphore.WaitAsync(stoppingToken);

                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            using var innerScope = _scopeFactory.CreateScope();
                            var innerDb = innerScope.ServiceProvider.GetRequiredService<AppDbContext>();

                            // Reload file from this new context (safe context)
                            var trackedFile = await innerDb.UploadFiles.FindAsync(file.Id, stoppingToken);
                            if (trackedFile == null) return;

                            trackedFile.StatusId = (int)UploadStatus.Processing;
                            await innerDb.SaveChangesAsync(stoppingToken);

                            _logger.LogInformation($"Processing file, {trackedFile.Id}: {trackedFile.FileName}");

                            _logger.LogInformation("BF extracting...");
                            using var extractorScope = _scopeFactory.CreateAsyncScope();
                            var extractor = extractorScope.ServiceProvider.GetRequiredService<IPdfExtractor>();
                            await extractor.ExtractAsync(trackedFile.FileName, stoppingToken);
                            _logger.LogInformation("AF extracting...");


                            trackedFile.StatusId = (int)UploadStatus.Processed;
                            await innerDb.SaveChangesAsync(stoppingToken);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError($"Error processing file, {file.Id}: {file.FileName} - {ex.Message}");

                            using var errScope = _scopeFactory.CreateScope();
                            var errDb = errScope.ServiceProvider.GetRequiredService<AppDbContext>();
                            var errFile = await errDb.UploadFiles.FindAsync(file.Id, stoppingToken);

                            if (errFile != null)
                            {
                                errFile.StatusId = (int)UploadStatus.Error;
                                await errDb.SaveChangesAsync(stoppingToken);
                            }
                        }
                        finally
                        {
                            _semaphore.Release();
                        }
                    }, stoppingToken);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Worker loop failed - {ex.Message}");
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }
}