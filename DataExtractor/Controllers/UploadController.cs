using System.Diagnostics;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Net.Http.Headers;
using Microsoft.EntityFrameworkCore;
using DataExtractor.Data;
using DataExtractor.Models;

namespace DataExtractor.Controllers
{
    [Route("[controller]")]
    public class UploadController : Controller
    {
        private readonly ILogger<UploadController> _logger;
        private readonly IWebHostEnvironment _env;
        private readonly AppDbContext _context;

        public UploadController(ILogger<UploadController> logger, IWebHostEnvironment env, AppDbContext context)
        {
            _logger = logger;
            _env = env;
            _context = context;
        }

        [HttpGet("/upload")]
        public IActionResult Index() => View();

        [HttpPost("/upload")]
        [DisableRequestSizeLimit]
        public async Task<IActionResult> Upload()
        {
            if (!MediaTypeHeaderValue.TryParse(Request.ContentType, out var contentType))
                return BadRequest(new { message = "Invalid content type" });

            var boundary = MultipartRequestHelper.GetBoundary(contentType, int.MaxValue);
            var reader = new MultipartReader(boundary, Request.Body);

            var section = await reader.ReadNextSectionAsync();
            if (section == null)
                return BadRequest(new { message = "No file uploaded" });

            if (!ContentDispositionHeaderValue.TryParse(section.ContentDisposition, out var contentDisposition) ||
                string.IsNullOrEmpty(contentDisposition.FileName.Value))
            {
                return BadRequest(new { message = "No file uploaded" });
            }

            var fileName = Path.GetFileName(contentDisposition.FileName.Value);

            if (!fileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                return BadRequest(new { message = "Only PDF files are allowed", file = fileName });

            var uploadsDir = Path.Combine(_env.WebRootPath, "uploads");
            Directory.CreateDirectory(uploadsDir);
            var filePath = Path.Combine(uploadsDir, fileName);

            string fileHash;
            try
            {
                using var sha256 = SHA256.Create();
                await using var fileStream = System.IO.File.Create(filePath);

                var buffer = new byte[64 * 1024]; // 64 KB chunks
                int bytesRead;
                while ((bytesRead = await section.Body.ReadAsync(buffer, 0, buffer.Length)) > 0)
                {
                    await fileStream.WriteAsync(buffer, 0, bytesRead);
                    sha256.TransformBlock(buffer, 0, bytesRead, null, 0);
                }

                sha256.TransformFinalBlock(Array.Empty<byte>(), 0, 0);
                fileHash = BitConverter.ToString(sha256.Hash).Replace("-", "").ToLowerInvariant();
            }
            catch (IOException ex)
            {
                _logger.LogError(ex, "I/O error saving {File}", fileName);
                return BadRequest(new { message = $"File could not be saved: {ex.Message}", file = fileName });
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogError(ex, "Access denied saving {File}", fileName);
                return BadRequest(new { message = $"Access denied saving file: {ex.Message}", file = fileName });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error saving {File}", fileName);
                return StatusCode(500, new { message = "Unexpected error saving file", error = ex.Message });
            }

            // Save metadata to DB
            var uploadFile = new UploadFile(fileName, fileHash);
            try
            {
                _context.UploadFiles.Add(uploadFile);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("UNIQUE") == true)
            {
                return Conflict(new { message = "File already exists in database", file = fileName });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Database error saving {File}", fileName);
                return StatusCode(500, new { message = "Database error", error = ex.Message });
            }

            return Ok(new { message = "File uploaded successfully", file = fileName });
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() => View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }

    public static class MultipartRequestHelper
    {
        public static string GetBoundary(MediaTypeHeaderValue contentType, int lengthLimit)
        {
            var boundary = HeaderUtilities.RemoveQuotes(contentType.Boundary).Value;
            if (string.IsNullOrWhiteSpace(boundary))
                throw new InvalidDataException("Missing content-type boundary.");
            if (boundary.Length > lengthLimit)
                throw new InvalidDataException($"Multipart boundary length limit {lengthLimit} exceeded.");
            return boundary;
        }
    }
}
