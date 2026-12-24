using DocmanApi.Domain;
using DocmanApi.Features.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace DocmanApi.Infrastructure;

public sealed class DbInitializer(
    DocmanDbContext db,
    IPasswordHasher<User> passwordHasher,
    IOptions<AdministratorSeedOptions> administratorOptions)
{
    public async Task InitializeAsync(CancellationToken cancellationToken)
    {
        await db.Database.MigrateAsync(cancellationToken);

        var categoryNames = new[] { "Saúde", "Financeiro", "Notas", "Contratos" };
        foreach (var categoryName in categoryNames)
        {
            if (!await db.Categories.IgnoreQueryFilters().AnyAsync(
                    category => category.Name == categoryName && !category.IsDeleted, cancellationToken))
            {
                db.Categories.Add(new Category(categoryName));
            }
        }

        var seed = administratorOptions.Value;
        var normalizedEmail = seed.Email.Trim().ToLowerInvariant();
        if (!string.IsNullOrWhiteSpace(seed.Email) &&
            !string.IsNullOrWhiteSpace(seed.Password) &&
            !await db.Users.IgnoreQueryFilters().AnyAsync(
                user => user.Email == normalizedEmail, cancellationToken))
        {
            var admin = new User(seed.Name, seed.Email, string.Empty, UserRole.Administrator);
            var hash = passwordHasher.HashPassword(admin, seed.Password);
            admin.SetPasswordHash(hash);
            db.Users.Add(admin);
        }

        await db.SaveChangesAsync(cancellationToken);
    }
}
