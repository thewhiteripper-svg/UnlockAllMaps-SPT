using SPTarkov.Server.Core.Models.Spt.Mod;

namespace TheWhiteRipper.UnlockAllMaps;

/// <summary>
/// Required mod metadata, read by the SPT mod loader.
/// Keep the version in sync with the &lt;Version&gt; property in the csproj.
/// </summary>
public record ModMetadata : IModMetadata
{
    public string ModGuid { get; init; } = "com.thewhiteripper.unlockallmaps";

    public string Name { get; init; } = "UnlockAllMaps";

    public string Author { get; init; } = "TheWhiteRipper";

    public List<string>? Contributors { get; init; }

    public SemanticVersioning.Version Version { get; init; } = new("1.0.0");

    public SemanticVersioning.Range SptVersion { get; init; } = new("~5.0.0");

    public List<string>? Incompatibilities { get; init; }

    public Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; }

    public string? Url { get; init; }

    public bool HasPrepatcher { get; init; } = false;

    public string License { get; init; } = "MIT";
}
