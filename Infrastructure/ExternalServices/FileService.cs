using Application.InterfacesServices;
using Domain.AppConstants;
using Domain.Exceptions;
using Microsoft.AspNetCore.Hosting;

namespace Infrastructure.ExternalServices;

public class FileService(IWebHostEnvironment Env) : IFileService
{
    public async Task<string> SaveImage(Stream content, CancellationToken cancellationToken)
    {
        // The type is read from the first bytes, because a file name can say anything
        var header = new byte[12];
        var read = await content.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false, cancellationToken);
        var extension = GetExtension(header.AsSpan(0, read)) ?? throw new UnsupportedMediaTypeException("Only JPG, PNG and WEBP images are allowed");

        var folder = Path.Combine(Env.WebRootPath ?? Path.Combine(Env.ContentRootPath, "wwwroot"), MyAppConstants.UploadsFolder);
        Directory.CreateDirectory(folder);
        // A random name: it can't be guessed and never replaces another file
        var name = $"{Guid.NewGuid():N}{extension}";
        await using var file = File.Create(Path.Combine(folder, name));
        await file.WriteAsync(header.AsMemory(0, read), cancellationToken);
        await content.CopyToAsync(file, cancellationToken);
        return $"/{MyAppConstants.UploadsFolder}/{name}";
    }

    private static string? GetExtension(ReadOnlySpan<byte> header)
    {
        if (header.StartsWith(new byte[] { 0xFF, 0xD8, 0xFF })) return ".jpg";
        if (header.StartsWith(new byte[] { 0x89, 0x50, 0x4E, 0x47 })) return ".png";
        if (header.Length >= 12 && header[..4].SequenceEqual("RIFF"u8) && header[8..12].SequenceEqual("WEBP"u8)) return ".webp";
        return null;
    }
}
