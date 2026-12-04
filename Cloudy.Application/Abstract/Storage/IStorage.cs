using Cloudy.Application.Abstract.Storage.Models;

namespace Cloudy.Application.Abstract.Storage;

public interface IStorage
{
    Task<bool> UploadFileAsync(UploadFileModel model, CancellationToken cancellationToken = default);
}