using System.Net;
using Amazon.S3;
using Amazon.S3.Model;
using Cloudy.Application.Abstract.Storage;
using Cloudy.Application.Abstract.Storage.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Cloudy.Infrastructure.Storage;

internal sealed class MinioStorage(IAmazonS3 s3, IOptions<MinioOptions> options, ILogger<MinioStorage> logger)
    : IStorage
{
    public async Task<bool> UploadFileAsync(UploadFileModel model, CancellationToken cancellationToken = default)
    {
        try
        {
            var request = new PutObjectRequest
            {
                BucketName = options.Value.BucketName,
                Key = model.Key,
                ContentType = model.MimeType,
                InputStream = model.Content,
                AutoCloseStream = true
            };

            var response = await s3.PutObjectAsync(request, cancellationToken);

            return response.HttpStatusCode == HttpStatusCode.OK;
        }
        catch (AmazonS3Exception ex)
        {
            // TODO: add proper exception handling
            logger.LogError(ex, "Exception while uploading file: {Message}.", ex.Message);
            return false;
        }
    }
}