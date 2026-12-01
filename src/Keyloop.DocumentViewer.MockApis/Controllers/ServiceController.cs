using Microsoft.AspNetCore.Mvc;
using Keyloop.DocumentViewer.MockApis.Data;
using Keyloop.DocumentViewer.MockApis.Models;

namespace Keyloop.DocumentViewer.MockApis.Controllers;

[ApiController]
[Route("api/service/documents")]
public class ServiceController : ControllerBase
{
    [HttpGet("{vin}")]
    public async Task<ActionResult<
        IReadOnlyList<ExternalDocument>>> GetDocuments(
        string vin,
        CancellationToken cancellationToken,
        [FromQuery] string mode = "success")
    {
        switch (mode.ToLowerInvariant())
        {
            case "failure":
                return StatusCode(
                    StatusCodes.Status503ServiceUnavailable,
                    new { message = "Service system unavailable." });

            case "empty":
                return Ok(Array.Empty<ExternalDocument>());

            case "timeout":
                await Task.Delay(
                    TimeSpan.FromSeconds(10),
                    cancellationToken);
                break;

            case "success":
                await Task.Delay(
                    TimeSpan.FromMilliseconds(1200),
                    cancellationToken);
                break;

            default:
                return BadRequest(
                    new { message = "Unsupported simulation mode." });
        }

        var documents =
            MockDocumentStore.GetServiceDocuments(vin);

        return Ok(documents);
    }
}