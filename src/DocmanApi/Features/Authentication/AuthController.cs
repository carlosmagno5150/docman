using DocmanApi.Common;
using DocmanApi.Domain;
using DocmanApi.Infrastructure;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DocmanApi.Features.Authentication;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(
    DocmanDbContext db,
    IPasswordHasher<User> passwordHasher,
    ITokenService tokenService,
    IValidator<RegisterRequest> registerValidator,
    IValidator<LoginRequest> loginValidator) : ControllerBase
{
    [HttpPost("register")]
    [ProducesResponseType<AuthResponse>(StatusCodes.Status201Created)]
    public async Task<ActionResult<AuthResponse>> Register(
        RegisterRequest request,
        CancellationToken cancellationToken)
    {
        var validation = await registerValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return BadRequest(validation.ToProblemDetails());
        }

        var email = request.Email.Trim().ToLowerInvariant();
        if (await db.Users.IgnoreQueryFilters().AnyAsync(
                user => user.Email == email && !user.IsDeleted, cancellationToken))
        {
            throw new ApiException(StatusCodes.Status409Conflict, "Duplicate email.", "An active user with this email already exists.");
        }

        var hasExistingUsers = await db.Users.IgnoreQueryFilters()
            .AnyAsync(cancellationToken);
        var role = UserRegistrationRules.RoleFor(hasExistingUsers);
        var user = new User(request.Name, email, string.Empty, role);
        user.SetPasswordHash(passwordHasher.HashPassword(user, request.Password));
        db.Users.Add(user);
        await db.SaveChangesAsync(cancellationToken);
        return Created(string.Empty, CreateResponse(user));
    }

    [HttpPost("login")]
    [ProducesResponseType<AuthResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var validation = await loginValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return BadRequest(validation.ToProblemDetails());
        }

        var email = request.Email.Trim().ToLowerInvariant();
        var user = await db.Users.IgnoreQueryFilters()
            .SingleOrDefaultAsync(candidate => candidate.Email == email, cancellationToken);
        if (user is null || user.IsDeleted || !user.IsActive ||
            passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password)
            == PasswordVerificationResult.Failed)
        {
            throw new ApiException(StatusCodes.Status401Unauthorized, "Invalid credentials.", "The email or password is invalid.");
        }

        return Ok(CreateResponse(user));
    }

    private AuthResponse CreateResponse(User user)
    {
        var token = tokenService.CreateToken(user);
        return new AuthResponse(user.Id, user.Name, user.Email, user.Role.ToString(), token.Token, token.ExpiresAt);
    }
}
