using DocmanApi.Domain;

namespace DocmanApi.Features.Authentication;

public static class UserRegistrationRules
{
    public static UserRole RoleFor(bool hasExistingUsers) =>
        hasExistingUsers ? UserRole.User : UserRole.Administrator;
}
