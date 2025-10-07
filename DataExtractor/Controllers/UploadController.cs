using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using DataExtractor.Models;

namespace DataExtractor.Controllers;

public class UploadController : Controller
{
    private readonly ILogger<UploadController> _logger;
    private readonly IWebHostEnvironment _env;

    public UploadController(ILogger<UploadController> logger, IWebHostEnvironment env)
    {
        _logger = logger;
        _env = env;
    }

    [HttpGet("/upload")]
    public IActionResult Index()
    {
        return View(); // optional if you want a form view
    }

    [HttpPost("/upload")]
    [RequestSizeLimit(10_000_000)] // limit: 10 MB
    public async Task<IActionResult> Upload(IFormFile file)
    {
        // Validate file
        if (file == null || file.Length == 0)
            return BadRequest("No file uploaded.");

        // Only accept PDFs
        if (file.ContentType != "application/pdf")
            return BadRequest("Only PDF files are allowed.");

        // Save to /wwwroot/uploads
        var uploadsDir = Path.Combine(_env.WebRootPath, "uploads");
        Directory.CreateDirectory(uploadsDir);

        var filePath = Path.Combine(uploadsDir, Path.GetFileName(file.FileName));

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        return Ok(new { message = "File uploaded successfully", file = file.FileName });
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
