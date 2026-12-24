using DocmanApi.Domain;
using DocmanApi.Features.Categories;
using DocmanApi.Features.Documents;
using DocmanApi.Features.Authentication;

namespace DocmanTests;

public sealed class DomainRulesTests
{
    [Theory]
    [InlineData(".txt")]
    [InlineData(".PDF")]
    [InlineData(".docx")]
    [InlineData(".csv")]
    public void SupportedExtensionsAreAccepted(string extension)
    {
        Assert.True(DocumentRules.HasSupportedExtension(extension));
    }

    [Theory]
    [InlineData(".exe")]
    [InlineData(".jpg")]
    [InlineData("")]
    public void UnsupportedExtensionsAreRejected(string extension)
    {
        Assert.False(DocumentRules.HasSupportedExtension(extension));
    }

    [Fact]
    public void ContentTypeMustMatchExtension()
    {
        Assert.True(DocumentRules.HasSupportedContentType(".pdf", "application/pdf"));
        Assert.False(DocumentRules.HasSupportedContentType(".pdf", "text/plain"));
    }

    [Fact]
    public void MaximumFileSizeIsTwentyMegabytes()
    {
        Assert.Equal(20 * 1024 * 1024, DocumentRules.MaximumFileSizeInBytes);
    }

    [Fact]
    public void TagsAreTrimmedDeduplicatedAndEmptyValuesRemoved()
    {
        var tags = TagRules.Normalize("  contrato, , urgente, CONTRATO  ");

        Assert.Equal("contrato,urgente", tags);
    }

    [Fact]
    public void EmptyTagsAreStoredAsNull()
    {
        Assert.Null(TagRules.Normalize(" , "));
        Assert.Null(TagRules.Normalize(null));
    }

    [Fact]
    public void UserNormalizesEmailAndDefaultsToRegularUser()
    {
        var user = new User(" Ana ", " ANA@EXAMPLE.COM ", "hash");

        Assert.Equal("Ana", user.Name);
        Assert.Equal("ana@example.com", user.Email);
        Assert.Equal(UserRole.User, user.Role);
        Assert.True(user.IsActive);
        Assert.False(user.IsDeleted);
    }

    [Fact]
    public void FirstRegisteredUserBecomesAdministrator()
    {
        Assert.Equal(UserRole.Administrator, UserRegistrationRules.RoleFor(false));
    }

    [Fact]
    public void SubsequentRegisteredUsersRemainRegularUsers()
    {
        Assert.Equal(UserRole.User, UserRegistrationRules.RoleFor(true));
    }

    [Fact]
    public async Task RegistrationValidatorRejectsMissingRequiredFields()
    {
        var result = await new RegisterRequestValidator()
            .ValidateAsync(new RegisterRequest("", "", ""));

        Assert.False(result.IsValid);
    }

    [Fact]
    public void CategoryAndDocumentSupportSoftDelete()
    {
        var category = new Category("Notas");
        var document = new Document(
            "notes.txt", "internal.txt", "text/plain", ".txt", 10,
            category.Id, Guid.NewGuid(), null);

        category.SoftDelete();
        document.SoftDelete();

        Assert.True(category.IsDeleted);
        Assert.True(document.IsDeleted);
    }

    [Fact]
    public async Task CategoryValidatorRejectsBlankNames()
    {
        var result = await new CategoryRequestValidator().ValidateAsync(new CategoryRequest(" "));

        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task DocumentValidatorRequiresFileAndCategory()
    {
        var result = await new DocumentCreateRequestValidator()
            .ValidateAsync(new DocumentCreateRequest());

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(DocumentCreateRequest.File));
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(DocumentCreateRequest.CategoryId));
    }
}
