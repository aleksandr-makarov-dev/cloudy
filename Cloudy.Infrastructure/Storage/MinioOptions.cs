namespace Cloudy.Infrastructure.Storage;

public sealed class MinioOptions
{
    public const string SectionName = "Storage:Minio";

    public required string ServiceUrl { get; init; }
    public required string AccessKey { get; init; }
    public required string SecretKey { get; init; }
    public required string BucketName { get; init; }
}