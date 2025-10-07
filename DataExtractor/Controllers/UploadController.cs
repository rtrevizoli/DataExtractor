using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using DataExtractor.Models;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using DataExtractor.Data;

namespace DataExtractor.Controllers;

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
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost("/upload")]
    [RequestSizeLimit(10_000_000)] // limit: 10 MB
    public async Task<IActionResult> Upload(IFormFile file)
    {
        // Validate file
        if (file == null || file.Length == 0)
        {
            return BadRequest(new { message = "No file uploaded" });
        }

        // Only accept PDFs
        if (file.ContentType != "application/pdf")
        {
            return BadRequest(new { message = "Only PDF files are allowed", file = file.FileName });
        }

        var hash = await CalculateHash(file);
        var uploadFile = new UploadFile(file, hash);

        try
        {
            await _context.UploadFiles.AddAsync(uploadFile);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("UNIQUE") == true)
        {
            return BadRequest(new { message = $"File already exists: {ex.Message}", file = file.FileName });
        }

        return await SaveToUploadDir(file);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    private async Task<ObjectResult> SaveToUploadDir(IFormFile file)
    {
        try
        {
            // Save to /wwwroot/uploads
            var uploadsDir = Path.Combine(_env.WebRootPath, "uploads");
            Directory.CreateDirectory(uploadsDir);

            var filePath = Path.Combine(uploadsDir, Path.GetFileName(file.FileName));

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
        }
        catch (IOException ex)
        {
            // File system errors
            return BadRequest(new { message = $"File could not be saved: {ex.Message}", file = file.FileName });
        }
        catch (UnauthorizedAccessException ex)
        {
            // Permissions issue
            return BadRequest(new { message = $"File could not be saved: {ex.Message}", file = file.FileName });
        }

        return Ok(new { message = "File uploaded successfully", file = file.FileName });
    }

    private async Task<string> CalculateHash(IFormFile file)
    {
        using var stream = file.OpenReadStream();
        using var sha256 = SHA256.Create();
        var hashBytes = await sha256.ComputeHashAsync(stream);

        return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
    } 
}
