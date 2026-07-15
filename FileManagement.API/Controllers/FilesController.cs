using Microsoft.AspNetCore.Mvc;
using FileManagement.Api.Services;

namespace FileManagement.Api.Controllers;


[ApiController]
[Route("api/[controller]")]
public class FilesController : ControllerBase
{

    private readonly FileService _service;


    public FilesController(FileService service)
    {
        _service = service;
    }


    [HttpPost("upload")]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        await _service.SaveFile(file);

        return Ok("Dosya yüklendi");
    }


    [HttpGet]
    public IActionResult GetFiles()
    {
        return Ok(_service.GetFiles());
    }

    [HttpGet("download/{fileName}")]
public IActionResult Download(string fileName)
{
    var path = Path.Combine(
        Directory.GetCurrentDirectory(),
        "Storage",
        fileName
    );


    if (!System.IO.File.Exists(path))
    {
        return NotFound();
    }


    var fileBytes = System.IO.File.ReadAllBytes(path);


    return File(
        fileBytes,
        "application/octet-stream",
        fileName
    );
}

}