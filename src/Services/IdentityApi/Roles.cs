namespace IdentityApi;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Underwriter = "Underwriter";
    public const string Member = "Member";

    public static readonly string[] All = [Admin, Underwriter, Member];
}