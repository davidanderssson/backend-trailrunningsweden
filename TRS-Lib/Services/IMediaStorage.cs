namespace TRS_Lib.Services;

public interface IMediaStorage
{
    // False when the S3 settings are missing
    bool IsConfigured { get; }
    // Stores the file under the key and returns its URL
    Task<string> UploadAsync(string key, Stream content, string contentType, CancellationToken cancellationToken = default);
    Task DeleteAsync(string key, CancellationToken cancellationToken = default);
}
