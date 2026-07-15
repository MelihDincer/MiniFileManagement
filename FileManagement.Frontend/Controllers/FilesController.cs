using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using FileManagement.Frontend.Models;

namespace FileManagement.Frontend.Controllers;

public class FilesController : Controller
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;


    public FilesController(
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration)
    {
        _httpClient = httpClientFactory.CreateClient();
        _configuration = configuration;
    }



    public async Task<IActionResult> Index()
{
    var apiUrl = _configuration["ApiSettings:BaseUrl"] + "api/files";

    var response = await _httpClient.GetAsync(apiUrl);

    if (!response.IsSuccessStatusCode)
    {
        return View(new List<FileItemViewModel>());
    }

    var files = await response.Content.ReadFromJsonAsync<List<FileItemViewModel>>();

    return View(files ?? new List<FileItemViewModel>());
}

[HttpGet]
public IActionResult Upload()
{
    return View();
}
    [HttpPost]
public async Task<IActionResult> Upload(IFormFile file)
{
    if (file == null || file.Length == 0)
    {
        TempData["Swal.Title"] = "Uyarı";
        TempData["Swal.Text"] = "Lütfen bir dosya seçiniz.";
        TempData["Swal.Icon"] = "warning";

        return RedirectToAction(nameof(Upload));
    }

    var apiUrl = _configuration["ApiSettings:BaseUrl"] + "api/files/upload";

    using var content = new MultipartFormDataContent();

    using var stream = file.OpenReadStream();

    var fileContent = new StreamContent(stream);

    content.Add(fileContent, "file", file.FileName);

    var response = await _httpClient.PostAsync(apiUrl, content);

    if (response.IsSuccessStatusCode)
    {
        TempData["Swal.Title"] = "Başarılı";
        TempData["Swal.Text"] = "Dosya başarıyla yüklendi.";
        TempData["Swal.Icon"] = "success";
    }
    else
    {
        TempData["Swal.Title"] = "Hata";
        TempData["Swal.Text"] = "Dosya yüklenemedi.";
        TempData["Swal.Icon"] = "error";
    }

    return RedirectToAction(nameof(Index));
}

[HttpGet]
public async Task<IActionResult> Download(string fileName)
{
    var apiUrl =
        _configuration["ApiSettings:BaseUrl"]
        + "api/files/download/"
        + fileName;


    var response =
        await _httpClient.GetAsync(apiUrl);


    if (!response.IsSuccessStatusCode)
    {
        return NotFound();
    }


    var bytes =
        await response.Content.ReadAsByteArrayAsync();


    return File(
        bytes,
        "application/octet-stream",
        fileName
    );
}
    
}