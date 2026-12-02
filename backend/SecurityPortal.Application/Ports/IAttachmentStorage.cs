namespace SecurityPortal.Application.Ports;

public interface IAttachmentStorage
{
    Task<string> SaveAsync(byte[] content, CancellationToken ct);
    Task<byte[]> ReadAsync(string path, CancellationToken ct);
    Task DeleteAsync(string path, CancellationToken ct);
}
