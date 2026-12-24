using DocmanApi.Domain;
using Microsoft.EntityFrameworkCore;

namespace DocmanApi.Infrastructure;

public sealed class DocmanDbContext(DbContextOptions<DocmanDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(user => user.Id);
            entity.Property(user => user.Email).HasMaxLength(320).IsRequired();
            entity.Property(user => user.Name).HasMaxLength(200).IsRequired();
            entity.Property(user => user.PasswordHash).IsRequired();
            entity.HasIndex(user => user.Email).HasFilter("IsDeleted = 0").IsUnique();
            entity.HasQueryFilter(user => !user.IsDeleted);
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(category => category.Id);
            entity.Property(category => category.Name).HasMaxLength(120).UseCollation("NOCASE").IsRequired();
            entity.HasIndex(category => category.Name).HasFilter("IsDeleted = 0").IsUnique();
            entity.HasQueryFilter(category => !category.IsDeleted);
        });

        modelBuilder.Entity<Document>(entity =>
        {
            entity.HasKey(document => document.Id);
            entity.Property(document => document.OriginalFileName).HasMaxLength(255).IsRequired();
            entity.Property(document => document.StoredFileName).HasMaxLength(255).IsRequired();
            entity.Property(document => document.ContentType).HasMaxLength(200).IsRequired();
            entity.Property(document => document.Extension).HasMaxLength(10).IsRequired();
            entity.Property(document => document.Tags).HasMaxLength(Domain.TagRules.MaximumLength);
            entity.HasIndex(document => document.OriginalFileName).HasFilter("IsDeleted = 0").IsUnique();
            entity.HasQueryFilter(document => !document.IsDeleted);
            entity.HasOne(document => document.Category)
                .WithMany(category => category.Documents)
                .HasForeignKey(document => document.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(document => document.User)
                .WithMany()
                .HasForeignKey(document => document.IdUser)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
