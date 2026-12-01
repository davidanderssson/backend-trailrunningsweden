using Microsoft.Extensions.Configuration;

namespace TRS_Lib.Services;

public class S3Settings
{
    public required string Endpoint { get; init; }
    public required string Region { get; init; }
    public required string Bucket { get; init; }
    public required string AccessKeyId { get; init; }
    public required string SecretAccessKey { get; init; }
    // Older Railway buckets need path-style URLs; the bucket's Credentials tab says which style to use
    public bool ForcePathStyle { get; init; }

    // The S3 section wins; otherwise the variables a Railway bucket provides (ENDPOINT, BUCKET, ...).
    // Null when something is missing, so the API still starts and only uploads fail.
    public static S3Settings? FromConfiguration(IConfiguration configuration)
    {
        string? Get(string key, string railwayName) =>
            NullIfEmpty(configuration[$"S3:{key}"]) ?? NullIfEmpty(configuration[railwayName]);

        var endpoint = Get("Endpoint", "ENDPOINT");
        var bucket = Get("Bucket", "BUCKET");
        var accessKeyId = Get("AccessKeyId", "ACCESS_KEY_ID");
        var secretAccessKey = Get("SecretAccessKey", "SECRET_ACCESS_KEY");
        if (endpoint is null || bucket is null || accessKeyId is null || secretAccessKey is null)
        {
            return null;
        }

        return new S3Settings
        {
            Endpoint = endpoint,
            Region = Get("Region", "REGION") ?? "auto",
            Bucket = bucket,
            AccessKeyId = accessKeyId,
            SecretAccessKey = secretAccessKey,
            ForcePathStyle = bool.TryParse(configuration["S3:ForcePathStyle"], out var pathStyle) && pathStyle
        };
    }

    private static string? NullIfEmpty(string? value) => string.IsNullOrWhiteSpace(value) ? null : value;
}
