using Cloudy.Application.Abstract.Persistence;
using Cloudy.Domain;
using Mediator;

namespace Cloudy.Application.Features.Resources;

public sealed record UploadFileCommand(string Name, string MimeType, long Size, Stream Content)
    : IRequest<UploadFileResponse>;

public sealed record UploadFileResponse(Guid Id);

internal sealed class UploadFileCommandHandler(IDbContext dbContext, TimeProvider timeProvider)
    : IRequestHandler<UploadFileCommand, UploadFileResponse>
{
    public async ValueTask<UploadFileResponse> Handle(UploadFileCommand request, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;

        var id = Guid.NewGuid();
        var key = $"{now:yyyy}/{now:MM}/{now:dd}/{id}";

        var file = new Resource
        {
            Id = id,
            Key = key,
            Name = request.Name,
            MimeType = request.MimeType,
            Size = request.Size,
            CreatedAt = now
        };

        dbContext.Resources.Add(file);
        
        await dbContext.SaveChangesAsync(cancellationToken);
        
        return new UploadFileResponse(id);
    }
}