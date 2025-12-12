using Gemini.Structured.Output.Application.Interfaces;
using Gemini.Structured.Output.Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace Gemini.Structured.Output.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContentController : ControllerBase
{
    private readonly IContentGenerationService _contentGenerationService;
    private readonly ILogger<ContentController> _logger;

    public ContentController(IContentGenerationService contentGenerationService, ILogger<ContentController> logger)
    {
        _contentGenerationService = contentGenerationService ?? throw new ArgumentNullException(nameof(contentGenerationService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    [HttpPost("generate")]
    public async Task<ActionResult<object>> GenerateContent([FromBody] ContentGenerationRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Prompt))
            {
                return BadRequest("Prompt is required");
            }

            var content = await _contentGenerationService.GenerateContentAsync(request.Prompt, request.Schema, request.Model, cancellationToken);

            return Ok(content);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating content");
            return StatusCode(500, "An error occurred while generating content");
        }
    }
}