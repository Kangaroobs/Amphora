namespace Api.Identity;

public sealed record AuthOptions(bool AllowRegistration)
{
    public const string SectionName = "Auth";
}
