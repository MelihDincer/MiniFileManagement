using FileManagement.Api.Models;

namespace FileManagement.Api.Services;

public class FileService
{
    private readonly string _folderPath;

    public FileService()
    {
        _folderPath = Path.Combine(
            Directory.GetCurrentDirectory(),
            "Storage"
        );

        if (!Directory.Exists(_folderPath))
        {
            Directory.CreateDirectory(_folderPath);
        }
    }


    public async Task SaveFile(IFormFile file)
    {
        var path = Path.Combine(
            _folderPath,
            file.FileName
        );

        using var stream = new FileStream(
            path,
            FileMode.Create
        );

        await file.CopyToAsync(stream);
    }


    public IEnumerable<FileItem> GetFiles()
    {
        var files = Directory.GetFiles(_folderPath);

        return files.Select(x => new FileItem
        {
            Name = Path.GetFileName(x),
            Path = x,
            Size = new FileInfo(x).Length,
            CreatedDate = File.GetCreationTime(x)
        });
    }
}