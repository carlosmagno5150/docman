using FluentValidation;

namespace DocmanApi.Features.Categories;

public sealed class CategoryRequestValidator : AbstractValidator<CategoryRequest>
{
    public CategoryRequestValidator() =>
        RuleFor(request => request.Name).NotEmpty().MaximumLength(120);
}
