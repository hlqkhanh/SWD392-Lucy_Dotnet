namespace Lucy.Identity.Api.Storage;

public sealed class FileUserStoreOptions
{
    public const string SectionName = "UserStore";

    public string FilePath { get; set; } = "App_Data/users.json";
}
