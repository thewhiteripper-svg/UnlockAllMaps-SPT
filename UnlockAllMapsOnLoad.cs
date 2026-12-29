using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace TheWhiteRipper.UnlockAllMaps;

/// <summary>
/// Removes the SPT 5.0 story ("tour") lock from every location that has it,
/// restoring the SPT 4.x default where maps are selectable from the start.
/// Only the story gate flags are cleared: access keys (keycards/prerequisites),
/// hard locks, enabled state and level restrictions are left untouched.
/// Runs at PostLoad (before mods that snapshot location bases at PostLoad+1,
/// such as MOAR) so their snapshot already has the story locks cleared.
/// </summary>
[Injectable(TypePriority = OnLoadOrder.PostLoad)]
public class UnlockAllMapsOnLoad(LocationTable locationTable, ISptLogger<UnlockAllMapsOnLoad> logger) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var unlocked = new List<string>();

        foreach (var (name, location) in locationTable.GetDictionary())
        {
            var locationBase = location?.Base;
            if (locationBase == null || !locationBase.LockedByQuest)
            {
                continue;
            }

            locationBase.LockedByQuest = false;
            locationBase.HiddenWhenLockedByQuest = false;
            unlocked.Add(locationBase.Id ?? name);
        }

        if (unlocked.Count > 0)
        {
            unlocked.Sort(StringComparer.OrdinalIgnoreCase);
            logger.Info($"[UnlockAllMaps] Removed story lock from {unlocked.Count} locations: {string.Join(", ", unlocked)}");
        }
        else
        {
            logger.Info("[UnlockAllMaps] No story-locked locations found.");
        }

        return Task.CompletedTask;
    }
}
