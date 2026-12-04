using Cloudy.Application.Features.Resources;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace Cloudy.Api.Controllers;

[ApiController]
[Route("api/resources")]
public class ResourcesController(IMediator mediator) : ControllerBase
{
    [HttpPost("upload")]
    public async Task<IActionResult> UploadFile(IFormFile? file, CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest("File is empty.");
        }

        await using var stream = file.OpenReadStream();

        var command = new UploadFileCommand(file.FileName, file.ContentType, file.Length, stream);

        var result = await mediator.Send(command, cancellationToken);

        return Ok(result);
    }
}