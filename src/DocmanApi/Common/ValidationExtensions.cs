using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace DocmanApi.Common;

public static class ValidationExtensions
{
    public static ValidationProblemDetails ToProblemDetails(this FluentValidation.Results.ValidationResult result)
    {
        var errors = result.Errors
            .GroupBy(error => error.PropertyName)
            .ToDictionary(group => group.Key, group => group.Select(error => error.ErrorMessage).ToArray());
        return new ValidationProblemDetails(errors)
        {
            Title = "One or more validation errors occurred.",
            Status = StatusCodes.Status400BadRequest
        };
    }

    public static async Task<ActionResult?> ValidateAsync<T>(
        this ControllerBase controller,
        IValidator<T> validator,
        T model,
        CancellationToken cancellationToken)
    {
        var result = await validator.ValidateAsync(model, cancellationToken);
        return result.IsValid ? null : controller.BadRequest(result.ToProblemDetails());
    }
}
