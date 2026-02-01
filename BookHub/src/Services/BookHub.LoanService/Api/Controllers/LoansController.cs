using BookHub.LoanService.Application.Services;
using BookHub.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BookHub.LoanService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LoansController : ControllerBase
{
    private readonly ILoanService _loanService;

    public LoansController(ILoanService loanService)
    {
        _loanService = loanService;
    }


    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<LoanDto>>> GetAll(CancellationToken cancellationToken)
    {
        var loans = await _loanService.GetAllLoansAsync(cancellationToken);
        return Ok(loans);
    }



    [HttpGet("{id:guid}")]
    public async Task<ActionResult<LoanDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var loan = await _loanService.GetLoanByIdAsync(id, cancellationToken);
        if (loan == null) return NotFound();

        var currentUserId = GetCurrentUserId();
        if (loan.UserId != currentUserId && !IsAdmin())
            return Forbid();

        return Ok(loan);
    }




    [HttpGet("user/{userId:guid}")]
    public async Task<ActionResult<IEnumerable<LoanDto>>> GetByUserId(Guid userId, CancellationToken cancellationToken)
    {
        var currentUserId = GetCurrentUserId();
        if (currentUserId != userId && !IsAdmin())
            return Forbid();

        var loans = await _loanService.GetLoansByUserIdAsync(userId, cancellationToken);
        return Ok(loans);
    }





    [HttpGet("overdue")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<LoanDto>>> GetOverdue(CancellationToken cancellationToken)
    {
        var loans = await _loanService.GetOverdueLoansAsync(cancellationToken);
        return Ok(loans);
    }


    [HttpPost]
    public async Task<ActionResult<LoanDto>> Create([FromBody] CreateLoanDto dto, CancellationToken cancellationToken)
    {
        var currentUserId = GetCurrentUserId();
        if (currentUserId != dto.UserId)
            return Forbid();

        try
        {
            var loan = await _loanService.CreateLoanAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = loan.Id }, loan);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }



    [HttpPut("{id:guid}/return")]
    public async Task<ActionResult<LoanDto>> Return(Guid id, CancellationToken cancellationToken)
    {
        var loan = await _loanService.GetLoanByIdAsync(id, cancellationToken);
        if (loan == null)
            return NotFound();

        var currentUserId = GetCurrentUserId();
        if (loan.UserId != currentUserId && !IsAdmin())
            return Forbid();

        try
        {
            var returnedLoan = await _loanService.ReturnLoanAsync(id, cancellationToken);
            return Ok(returnedLoan);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    #region Helpers

    private Guid GetCurrentUserId()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier) ??
                  User.FindFirstValue("sub");
        return Guid.Parse(sub!);
    }

    private bool IsAdmin() => User.IsInRole("Admin");

    #endregion
}
