using Microsoft.AspNetCore.Mvc;
using VideoCatalogue.Interfaces;
using VideoCatalogue.Models;

namespace VideoCatalogue.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MediaController : ControllerBase
{
    private readonly IFileSystem _fileSystem;
    private const long MaxUploadBytes = 209_715_200; // 200 MB

    public MediaController(IFileSystem fileSystem)
    {
        _fileSystem = fileSystem;
    }

    [NonAction]
    public long GetMaxBytes()
    {
        return MaxUploadBytes;
    }

    [HttpGet]
    public IActionResult Get()
    {
        var mediaRoot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/media");
        Console.WriteLine(mediaRoot);
        if (!Directory.Exists(mediaRoot))
        {
            Directory.CreateDirectory(mediaRoot);
        }

        var files = _fileSystem.EnumerateFiles(mediaRoot, "*.mp4", SearchOption.TopDirectoryOnly)
            .OrderBy(Path.GetFileName)
            .Select(fullPath => new MediaModel
            {
                Name = Path.GetFileName(fullPath),
                SizeBytes = System.IO.File.Exists(fullPath) ? new FileInfo(fullPath).Length : 0,
                Url = $"/media/{Path.GetFileName(fullPath)}"
            });

        return Ok(files);
    }

    [HttpPost]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxUploadBytes)]
    [RequestSizeLimit(MaxUploadBytes)]
    public async Task<IActionResult> Post([FromForm] IFormFile[] files)
    {
        if (files == null || files.Length == 0)
        {
            return BadRequest(new { message = "No files provided." });
        }

        var mediaRoot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/media");
        if (!Directory.Exists(mediaRoot))
        {
            Directory.CreateDirectory(mediaRoot);
        }

        long totalFileSize = 0;
        foreach (var file in files)
        {
            if (file.Length == 0)
            {
                return BadRequest(new { message = "One or more files are empty." });
            }

            if (file.Length > MaxUploadBytes)
            {
                return StatusCode(StatusCodes.Status413PayloadTooLarge, new { message = "File exceeds 200MB limit." });
            }

            var extension = Path.GetExtension(file.FileName);
            if (!string.Equals(extension, ".mp4", System.StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new { message = "Only .mp4 files are allowed." });
            }

            totalFileSize += file.Length;
        }

        if (totalFileSize > MaxUploadBytes)
        {
            return StatusCode(StatusCodes.Status413PayloadTooLarge, new { message = "Files exceed 200MB limit." });
        }

        foreach (var file in files)
        {
            var destinationPath = Path.Combine(mediaRoot, Path.GetFileName(file.FileName));
            await using var fileStream = new FileStream(destinationPath, FileMode.Create, FileAccess.Write, FileShare.None);
            await file.CopyToAsync(fileStream);
        }

        return Ok(new { message = "Upload successful." });
    }
}


