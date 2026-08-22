namespace Perdios.Application.Common.Configuration;

public sealed class StorageOptions
{
    public const string SectionName = "Storage";

    public string LocalRootPath { get; set; } = "App_Data/storage";
    public int MaxFileSizeMb { get; set; } = 10;
}
