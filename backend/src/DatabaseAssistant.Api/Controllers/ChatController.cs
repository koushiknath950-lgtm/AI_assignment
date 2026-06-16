using DatabaseAssistant.Application.Agents;
using DatabaseAssistant.Application.Models;
using DatabaseAssistant.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DatabaseAssistant.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ChatController : ControllerBase
{
    private readonly AgentService _agent;
    private readonly ConversationService _conversations;
    private readonly ILogger<ChatController> _logger;

    public ChatController(AgentService agent, ConversationService conversations, ILogger<ChatController> logger)
    {
        _agent = agent;
        _conversations = conversations;
        _logger = logger;
    }

    [HttpPost]
    public async Task<ActionResult<ChatResponse>> SendMessage([FromBody] ChatRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
            return BadRequest(new { error = "VALIDATION_ERROR", details = new[] { new { field = "message", message = "Message is required" } } });

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub") ?? "anonymous";
        var roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();

        _logger.LogInformation("Chat request from user {UserId} in conversation {ConvId}", userId, request.ConversationId);

        var response = await _agent.ProcessAsync(request, userId, roles, ct);
        return Ok(response);
    }

    [HttpGet("{conversationId:guid}/history")]
    public async Task<ActionResult<ConversationHistoryResponse>> GetHistory(Guid conversationId, CancellationToken ct)
    {
        var history = await _conversations.GetHistoryResponseAsync(conversationId, ct);
        return Ok(history);
    }

    [HttpDelete("{conversationId:guid}")]
    public async Task<IActionResult> DeleteConversation(Guid conversationId, CancellationToken ct)
    {
        await _conversations.GetOrCreateAsync(conversationId, "system", ct);
        return NoContent();
    }

    [HttpGet("dev-token")]
    [AllowAnonymous]
    public IActionResult DevToken([FromServices] IWebHostEnvironment env)
    {
        if (!env.IsDevelopment())
            return NotFound();

        var claims = new[]
        {
            new System.Security.Claims.Claim(ClaimTypes.NameIdentifier, "dev-user"),
            new System.Security.Claims.Claim(ClaimTypes.Role, "SalesManager"),
            new System.Security.Claims.Claim(ClaimTypes.Role, "Admin")
        };

        var key = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(
            System.Text.Encoding.UTF8.GetBytes("dev-secret-key-minimum-32-chars-long-for-hmac"));
        var creds = new Microsoft.IdentityModel.Tokens.SigningCredentials(key, Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256);
        var token = new System.IdentityModel.Tokens.Jwt.JwtSecurityToken(
            issuer: "dev", audience: "dev",
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: creds);

        return Ok(new { token = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler().WriteToken(token) });
    }
}
