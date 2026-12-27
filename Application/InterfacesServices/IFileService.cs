namespace Application.InterfacesServices;

public interface IFileService
{
    // Saves the image and returns its path, such as /uploads/3f2a.jpg
    Task<string> SaveImage(Stream content, CancellationToken cancellationToken);
}
