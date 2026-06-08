using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Library.Api.Dto;
using Library.Application.Services;

namespace Library.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BorrowController : ControllerBase
{
    private readonly IBorrowService _borrowService;
    private readonly ILogger<BorrowController> _logger;

    public BorrowController(IBorrowService borrowService, ILogger<BorrowController> logger)
    {
        _borrowService = borrowService;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> Borrow([FromBody] BorrowRequest request, CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized(new { error = "Invalid or missing user id claim." });

        try
        {
            var borrowId = await _borrowService.BorrowAsync(userId, request.BookId, cancellationToken);
            return Ok(new { borrowId });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Borrow failed for user {UserId} book {BookId}", userId, request.BookId);
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during borrow for user {UserId} book {BookId}", userId, request.BookId);
            return StatusCode(500, new { error = "An unexpected error occurred." });
        }
    }

    [HttpPost("return")]
    public async Task<IActionResult> Return([FromBody] ReturnRequest request, CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized(new { error = "Invalid or missing user id claim." });

        try
        {
            await _borrowService.ReturnAsync(userId, request.BookId, cancellationToken);
            return Ok(new { returned = true });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Return failed for user {UserId} book {BookId}", userId, request.BookId);
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during return for user {UserId} book {BookId}", userId, request.BookId);
            return StatusCode(500, new { error = "An unexpected error occurred." });
        }
    }
}