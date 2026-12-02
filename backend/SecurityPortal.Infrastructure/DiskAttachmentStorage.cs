using SecurityPortal.Application;
using SecurityPortal.Application.Ports;

namespace SecurityPortal.Infrastructure;

public class DiskAttachmentStorage(string directory) : IAttachmentStorage
{
    public async Task<string> SaveAsync(byte[] content, CancellationToken ct)
    {
        Directory.CreateDirectory(directory);
        var name = Guid.NewGuid().ToString("N");
        await File.WriteAllBytesAsync(Path.Combine(directory, name), content, ct);
        return name;
    }

    public Task<byte[]> ReadAsync(string path, CancellationToken ct) =>
        File.ReadAllBytesAsync(Resolve(path), ct);

    public Task DeleteAsync(string path, CancellationToken ct)
    {
        File.Delete(Resolve(path));
        return Task.CompletedTask;
    }

    private string Resolve(string path)
    {
        if (path.Length != 32 || !Guid.TryParseExact(path, "N", out _))
            throw new InvalidDataException("Invalid attachment storage key.");
        return Path.Combine(directory, path);
    }
}
