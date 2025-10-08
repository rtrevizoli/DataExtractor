using UglyToad.PdfPig;

namespace DataExtractor.Services.Pdf
{
    public class PdfExtractor : IPdfExtractor
    {
        private readonly string _uploadsPath;
        private readonly string _outputPath;
        private readonly ILogger<PdfExtractor> _logger;

        public PdfExtractor(IConfiguration config, ILogger<PdfExtractor> logger)
        {
            _uploadsPath = Path.GetFullPath(config["Paths:uploads"] ?? "uploads");
            _outputPath = Path.GetFullPath(config["Paths:output"] ?? "output");
            _logger = logger;
        }

        public async Task ExtractAsync(string pdfFileName, CancellationToken token)
        {
            var pdfSourcePath = Path.Combine(_uploadsPath, pdfFileName);
            _logger.LogInformation($"RTX | ExtractAsync, pdfSourcePath: {pdfSourcePath}");

            if (string.IsNullOrWhiteSpace(pdfSourcePath) || !File.Exists(pdfSourcePath))
                throw new FileNotFoundException("PDF source file not found", pdfSourcePath);

            var timestamp = DateTime.UtcNow.ToString("yyyyMMdd-HHmmssfff");
            var destFolder = Path.Combine(_outputPath, $"{timestamp}_{Path.GetFileNameWithoutExtension(pdfFileName)}");
            var imagesDestFoler = Path.Combine(destFolder, "images");
            Directory.CreateDirectory(imagesDestFoler);

            var pdfDestPath = Path.Combine(destFolder, pdfFileName);
            _logger.LogInformation($"RTX | ExtractAsync, pdfDestPath: {pdfDestPath}");

            // Copying file to output folder
            using (var sourceStream = new FileStream(pdfSourcePath, FileMode.Open, FileAccess.Read))
            using (var destinationStream = new FileStream(pdfDestPath, FileMode.Create))
            {
                await sourceStream.CopyToAsync(destinationStream);
            }

            if (string.IsNullOrWhiteSpace(pdfDestPath) || !File.Exists(pdfDestPath))
                throw new FileNotFoundException("PDF output file not found", pdfDestPath);

            _logger.LogInformation($"Extracting content from {pdfDestPath}");

            using var document = PdfDocument.Open(pdfDestPath);

            int imageCount = 0;
            foreach (var page in document.GetPages())
            {
                token.ThrowIfCancellationRequested();

                // Extract embedded images
                foreach (var img in page.GetImages())
                {
                    imageCount++;
                    var imagePath = Path.Combine(imagesDestFoler, $"page{page.Number:D3}_img{imageCount:D2}.png");
                    await File.WriteAllBytesAsync(imagePath, img.RawBytes.ToArray(), token);
                }

                // Extract captions and text
                var text = page.Text ?? "";
                var lines = text.Split('\n', StringSplitOptions.RemoveEmptyEntries);

                var textFile = Path.Combine(destFolder, $"page{page.Number:D3}_text.txt");
                await File.WriteAllLinesAsync(textFile, lines, token);
            }

            _logger.LogInformation($"Extracted {imageCount} images from {pdfDestPath}");
        }
    }
}
