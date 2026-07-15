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

}