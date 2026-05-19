using ExpenseTracker.Application.DTOs.Transaction;
using ExpenseTracker.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ExpenseTracker.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TransactionsController : ControllerBase
{
    private readonly ITransactionService _transactionService;

    public TransactionsController(ITransactionService transactionService)
    {
        _transactionService = transactionService;
    }

    private Guid GetUserId()
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.Parse(userIdString!);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAsync([FromQuery] TransactionFilterDto filterDto)
    {
        var result = await _transactionService.GetTransactionsAsync(GetUserId(), filterDto);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetByIdAsync(Guid id)
    {
        var transaction = await _transactionService.GetTransactionByIdAsync(GetUserId(), id);
        return Ok(transaction);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync(CreateTransactionDto dto)
    {
        var transaction = await _transactionService.CreateTransactionAsync(GetUserId(), dto);
        return CreatedAtAction(nameof(GetByIdAsync), new { id = transaction.Id }, transaction);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAsync(Guid id, UpdateTransactionDto dto)
    {
        var transaction = await _transactionService.UpdateTransactionAsync(GetUserId(), id, dto);
        return Ok(transaction);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAsync(Guid id)
    {
        await _transactionService.DeleteTransactionAsync(GetUserId(), id);
        return NoContent();
    }
}
