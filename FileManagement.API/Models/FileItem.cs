namespace FileManagement.Api.Models;

public class FileItem
{
    public string Name { get; set; } = string.Empty;

    public string Path { get; set; } = string.Empty;

    public long Size { get; set; }

    public DateTime CreatedDate { get; set; }
}