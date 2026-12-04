using CSFFModFramework.Loading;

namespace CSFFModFramework.Api;

/// <summary>
/// Read-only view of mods discovered and loaded by the framework.
/// Populated by the time <see cref="FrameworkEvents.Loaded"/> fires.
/// Before load completes, or after a load phase failed, <see cref="All"/> holds only
/// the mods discovered so far (possibly none) and warns once.
/// </summary>
public static class ModRegistry
{
    // Warn once per session: LoadSucceeded stays false for the rest of the session after one failed phase.
    private static bool _incompleteLoadWarned;

    /// <summary>All mods the framework discovered this session, sorted by name.</summary>
    public static IReadOnlyList<ModInfo> All
    {
        get
        {
            if (!LoadOrchestrator.LoadSucceeded && !_incompleteLoadWarned)
            {
                _incompleteLoadWarned = true;
                FrameworkLog.Warn("ModRegistry.All queried while framework load has not completed successfully (still loading, or a load phase failed) - the list holds only the mods discovered so far and may be empty");
            }

            var src = LoadOrchestrator.LoadedMods;
            if (src == null || src.Count == 0)
                return Array.Empty<ModInfo>();

            var list = new List<ModInfo>(src.Count);
            foreach (var m in src) list.Add(new ModInfo(m));
            return list;
        }
    }

    /// <summary>Find a mod by its <see cref="ModInfo.Name"/>. Case-insensitive. Returns null if not found.</summary>
    public static ModInfo Get(string name)
    {
        if (string.IsNullOrEmpty(name)) return null;
        var src = LoadOrchestrator.LoadedMods;
        if (src == null) return null;

        foreach (var m in src)
        {
            if (string.Equals(m.Name, name, StringComparison.OrdinalIgnoreCase))
                return new ModInfo(m);
        }
        return null;
    }

    /// <summary>True if a mod with the given name was discovered this session.</summary>
    public static bool IsLoaded(string name) => Get(name) != null;
}
