namespace Domain.Enums;

public static class UserRoles
{
    // Everyone is an admin for now. A role with fewer permissions is added here and in the list.
    public static readonly List<string> Roles = [
        Owner,
        Admin
    ];
    public const string Owner = "Owner";
    public const string Admin = "Admin";

    // Ready-made combination for [Authorize(Roles = UserRoles.Management)]
    public const string Management = Owner + "," + Admin;
}
