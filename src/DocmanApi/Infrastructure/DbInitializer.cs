using DocmanApi.Domain;
using Microsoft.EntityFrameworkCore;

namespace DocmanApi.Infrastructure;

public sealed class DbInitializer(DocmanDbContext db)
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

        await db.SaveChangesAsync(cancellationToken);
    }
}
