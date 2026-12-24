using DocmanApi.Domain;
using FluentValidation;

namespace DocmanApi.Features.Documents;

public sealed class DocumentCreateRequestValidator : AbstractValidator<DocumentCreateRequest>
{
    public DocumentCreateRequestValidator()
    {
        RuleFor(request => request.File).NotNull().WithMessage("A file is required.");
        RuleFor(request => request.CategoryId).NotEmpty();
        RuleFor(request => request.Tags).MaximumLength(TagRules.MaximumLength);
    }
}

public sealed class DocumentUpdateRequestValidator : AbstractValidator<DocumentUpdateRequest>
{
    public DocumentUpdateRequestValidator()
    {
        RuleFor(request => request.CategoryId).NotEmpty();
        RuleFor(request => request.Tags).MaximumLength(TagRules.MaximumLength);
    }
}
