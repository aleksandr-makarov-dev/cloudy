namespace Cloudy.Application.Abstract.Storage.Models;

public record UploadFileModel(string Key, string MimeType, Stream Content);