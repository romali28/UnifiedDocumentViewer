using Keyloop.DocumentViewer.Application.DTOs;
using Keyloop.DocumentViewer.Application.Interfaces;
using Keyloop.DocumentViewer.Application.Validators;
using Keyloop.DocumentViewer.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Keyloop.DocumentViewer.Api.Controllers;

[ApiController]
[Route("api/vehicles")]
public class VehicleDocumentsController : ControllerBase
{
    private readonly IDocumentAggregationService
        _documentAggregationService;

    public VehicleDocumentsController(
        IDocumentAggregationService documentAggregationService)
    {
        _documentAggregationService =
            documentAggregationService;
    }

    [HttpGet("{vin}/documents")]
    [ProducesResponseType(
        typeof(DocumentSearchResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(DocumentSearchResponse),
        StatusCodes.Status503ServiceUnavailable)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<DocumentSearchResponse>>
        GetDocuments(
            [FromRoute] string vin,
            CancellationToken cancellationToken)
    {
        if (!VinValidator.IsValid(vin))
        {
            return Problem(
                title: "Invalid VIN",
                detail: "VIN must contain exactly 17 " +
                        "permitted alphanumeric characters " +
                        "and must not contain I, O or Q.",
                statusCode:
                    StatusCodes.Status400BadRequest);
        }

        var request = new DocumentSearchRequest
        {
            Vin = vin
        };

        var response =
            await _documentAggregationService.SearchAsync(
                request,
                cancellationToken);

        return response.Status switch
        {
            SearchStatus.Success => Ok(response),

            SearchStatus.PartialSuccess => Ok(response),

            SearchStatus.Failed => StatusCode(
                StatusCodes.Status503ServiceUnavailable,
                response),

            _ => Problem(
                title: "Unexpected search status",
                statusCode:
                    StatusCodes.Status500InternalServerError)
        };
    }
}