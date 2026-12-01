using Amazon;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;

namespace TRS_Lib.Services;

// Stores media in an S3-compatible bucket (a Railway bucket). Registered as a singleton; the client is thread safe.
public sealed class S3MediaStorage : IMediaStorage, IDisposable
{
    private readonly S3Settings? _settings;
    private readonly AmazonS3Client? _client;

    public S3MediaStorage(S3Settings? settings)
    {
        _settings = settings;
        if (settings is null)
        {
            return;
        }

        _client = new AmazonS3Client(
            new BasicAWSCredentials(settings.AccessKeyId, settings.SecretAccessKey),
            new AmazonS3Config
            {
                ServiceURL = settings.Endpoint,
                AuthenticationRegion = settings.Region,
                ForcePathStyle = settings.ForcePathStyle,
                // The SDK's default checksums are AWS-specific; other S3 providers may reject them
                RequestChecksumCalculation = RequestChecksumCalculation.WHEN_REQUIRED,
                ResponseChecksumValidation = ResponseChecksumValidation.WHEN_REQUIRED
            });
    }

    public bool IsConfigured => _client is not null;

    public async Task<string> UploadAsync(string key, Stream content, string contentType, CancellationToken cancellationToken = default)
    {
        var (client, settings) = Require();
        await client.PutObjectAsync(new PutObjectRequest
        {
            BucketName = settings.Bucket,
            Key = key,
            InputStream = content,
            ContentType = contentType,
            AutoCloseStream = false
        }, cancellationToken);
        return ObjectUrl(settings, key);
    }

    public async Task DeleteAsync(string key, CancellationToken cancellationToken = default)
    {
        var (client, settings) = Require();
        await client.DeleteObjectAsync(settings.Bucket, key, cancellationToken);
    }

    public void Dispose() => _client?.Dispose();

    private (AmazonS3Client, S3Settings) Require()
    {
        return _client is not null && _settings is not null
            ? (_client, _settings)
            : throw new InvalidOperationException("The S3 settings are not configured.");
    }

    // The object's URL in the bucket. The bucket is private, so the URL needs credentials (or a presigned URL) to open.
    private static string ObjectUrl(S3Settings settings, string key)
    {
        var endpoint = new Uri(settings.Endpoint);
        return settings.ForcePathStyle
            ? $"{endpoint.GetLeftPart(UriPartial.Authority)}/{settings.Bucket}/{key}"
            : $"{endpoint.Scheme}://{settings.Bucket}.{endpoint.Authority}/{key}";
    }
}
