using Microsoft.AspNetCore.Mvc;
using TextSummarizerAPI.Models;
using TextSummarizerAPI.Services;

namespace TextSummarizerAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SummarizerController : ControllerBase
{
    [HttpPost("summarize")]
    public async Task<IActionResult> Summarize(
        [FromBody] SummaryRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Text))
        {
            return BadRequest(
                "Text is required."
            );
        }

        var service =
            new SummarizerService();

        string summary =
            await service.SummarizeText(
                request.Text
            );

        return Ok(new
        {
            originalTextLength =
                request.Text.Length,

            summary = summary
        });
    }
}