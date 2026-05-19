using ExpenseTracker.Application.DTOs.Analytics;
using ExpenseTracker.Application.Exceptions;
using ExpenseTracker.Application.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ExpenseTracker.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AnalyticsController : ControllerBase
{
    private readonly IAnalyticsService _analyticsService;
    private readonly IValidator<AnalyticsFilterDto> _filterValidator;

    public AnalyticsController(
        IAnalyticsService analyticsService,
        IValidator<AnalyticsFilterDto> filterValidator)
    {
        _analyticsService = analyticsService;
        _filterValidator = filterValidator;
    }

    private Guid GetUserId()
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.Parse(userIdString!);
    }

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummaryAsync([FromQuery] AnalyticsFilterDto filter)
    {
        var validationResult = await _filterValidator.ValidateAsync(filter);
        if (!validationResult.IsValid)
        {
            throw new BadRequestException(string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)));
        }

        var result = await _analyticsService.GetSummaryAsync(GetUserId(), filter);
        return Ok(result);
    }

    [HttpGet("by-category")]
    public async Task<IActionResult> GetCategoryBreakdownAsync([FromQuery] AnalyticsFilterDto filter)
    {
        var validationResult = await _filterValidator.ValidateAsync(filter);
        if (!validationResult.IsValid)
        {
            throw new BadRequestException(string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)));
        }

        var result = await _analyticsService.GetCategoryBreakdownAsync(GetUserId(), filter);
        return Ok(result);
    }

    [HttpGet("monthly-trend")]
    public async Task<IActionResult> GetMonthlyTrendAsync([FromQuery] AnalyticsFilterDto filter)
    {
        var validationResult = await _filterValidator.ValidateAsync(filter);
        if (!validationResult.IsValid)
        {
            throw new BadRequestException(string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)));
        }

        var result = await _analyticsService.GetMonthlyTrendAsync(GetUserId(), filter);
        return Ok(result);
    }
}
