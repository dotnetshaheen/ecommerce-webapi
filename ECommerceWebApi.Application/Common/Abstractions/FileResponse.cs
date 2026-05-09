namespace ECommerceWebApi.Application.Common.Abstractions;

public class FileResponse
{
    public byte[] Content { get; init; } = Array.Empty<byte>();
    public string ContentType { get; init; } = string.Empty;
    public string FileName { get; init; } = string.Empty;

    public static FileResponse Create(byte[] content, string contentType, string fileName) 
        => new() { Content = content, ContentType = contentType, FileName = fileName };
}
