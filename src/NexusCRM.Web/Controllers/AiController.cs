using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexusCRM.Application.Common.Interfaces;
using NexusCRM.Application.Common.Models;

namespace NexusCRM.Web.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class AiController(IAiAssistantService aiService) : ControllerBase
{
    [HttpPost("chat")]
    public async Task<IActionResult> Chat([FromBody] AiChatRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Message)) 
            return BadRequest(new { error = "Pesan tidak boleh kosong." });

        try
        {
            var response = await aiService.ChatAsync(request);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Gagal memproses pesan AI: " + ex.Message });
        }
    }
}