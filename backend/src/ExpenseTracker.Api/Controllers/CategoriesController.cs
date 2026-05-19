using ExpenseTracker.Application.DTOs.Category;
using ExpenseTracker.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ExpenseTracker.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    private Guid GetUserId()
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.Parse(userIdString!);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAsync()
    {
        var categories = await _categoryService.GetCategoriesAsync(GetUserId());
        return Ok(categories);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetByIdAsync(Guid id)
    {
        var category = await _categoryService.GetCategoryByIdAsync(GetUserId(), id);
        if (category == null) return NotFound();
        return Ok(category);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync(CreateCategoryDto dto)
    {
        var category = await _categoryService.CreateCategoryAsync(GetUserId(), dto);
        return CreatedAtAction(nameof(GetByIdAsync), new { id = category.Id }, category);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAsync(Guid id, UpdateCategoryDto dto)
    {
        var category = await _categoryService.UpdateCategoryAsync(GetUserId(), id, dto);
        return Ok(category);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAsync(Guid id)
    {
        await _categoryService.DeleteCategoryAsync(GetUserId(), id);
        return NoContent();
    }
}
