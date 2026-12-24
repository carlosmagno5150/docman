using DocmanApi.Common;
using DocmanApi.Domain;
using DocmanApi.Infrastructure;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DocmanApi.Features.Categories;

[ApiController]
[Authorize]
[Route("api/categories")]
public sealed class CategoryController(
    DocmanDbContext db,
    IValidator<CategoryRequest> validator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CategoryResponse>>> List(CancellationToken cancellationToken) =>
        Ok(await db.Categories.AsNoTracking().OrderBy(category => category.Name)
            .Select(category => new CategoryResponse(
                category.Id, category.Name, category.CreatedAt, category.UpdatedAt))
            .ToListAsync(cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CategoryResponse>> Get(Guid id, CancellationToken cancellationToken)
    {
        var category = await db.Categories.AsNoTracking().SingleOrDefaultAsync(
            item => item.Id == id, cancellationToken);
        return category is null ? throw NotFoundException() : Ok(ToResponse(category));
    }

    [HttpPost]
    [Authorize(Policy = "Administrator")]
    public async Task<ActionResult<CategoryResponse>> Create(
        CategoryRequest request,
        CancellationToken cancellationToken)
    {
        await EnsureValid(request, cancellationToken);
        var normalizedName = request.Name.Trim();
        if (await db.Categories.IgnoreQueryFilters().AnyAsync(
                category => !category.IsDeleted && category.Name == normalizedName, cancellationToken))
        {
            throw DuplicateName();
        }

        var category = new Category(normalizedName);
        db.Categories.Add(category);
        await db.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = category.Id }, ToResponse(category));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = "Administrator")]
    public async Task<ActionResult<CategoryResponse>> Update(
        Guid id,
        CategoryRequest request,
        CancellationToken cancellationToken)
    {
        await EnsureValid(request, cancellationToken);
        var category = await db.Categories.SingleOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw NotFoundException();
        var normalizedName = request.Name.Trim();
        if (await db.Categories.IgnoreQueryFilters().AnyAsync(
                item => item.Id != id && !item.IsDeleted && item.Name == normalizedName, cancellationToken))
        {
            throw DuplicateName();
        }

        category.Rename(normalizedName);
        await db.SaveChangesAsync(cancellationToken);
        return Ok(ToResponse(category));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "Administrator")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var category = await db.Categories.SingleOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw NotFoundException();
        if (await db.Documents.AnyAsync(document => document.CategoryId == id, cancellationToken))
        {
            throw new ApiException(StatusCodes.Status409Conflict, "Category has documents.", "Categories with active documents cannot be deleted.");
        }

        category.SoftDelete();
        await db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private async Task EnsureValid(CategoryRequest request, CancellationToken cancellationToken)
    {
        var result = await validator.ValidateAsync(request, cancellationToken);
        if (!result.IsValid)
        {
            throw new ApiException(StatusCodes.Status400BadRequest, "Invalid category.", string.Join(" ", result.Errors.Select(error => error.ErrorMessage)));
        }
    }

    private static CategoryResponse ToResponse(Domain.Category category) =>
        new(category.Id, category.Name, category.CreatedAt, category.UpdatedAt);

    private static ApiException NotFoundException() =>
        new(StatusCodes.Status404NotFound, "Category not found.", "The requested category does not exist.");

    private static ApiException DuplicateName() =>
        new(StatusCodes.Status409Conflict, "Duplicate category name.", "An active category with this name already exists.");
}
