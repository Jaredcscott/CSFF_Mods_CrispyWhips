// Host-free: no BepInEx or UnityEngine reference (logs through MumLog), so
// Development_Tools/Tests/MUM-ComparisonWarnOnce.Tests.ps1 can compile it and drive the warn-once.
using System;
using System.Collections.Generic;

namespace mod_update_manager
{
    public class ModComparisonView
    {
        public class UpdateStats
        {
            public int TotalMods { get; set; }
            public int ModsUpToDate { get; set; }
            public int ModsNeedingUpdate { get; set; }
            public int CriticalUpdates { get; set; }
            public int ModsUnchecked { get; set; }
        }

        public static UpdateStats GenerateStats(List<InstalledModInfo> mods)
        {
            var stats = new UpdateStats
            {
                TotalMods = mods.Count,
                ModsUpToDate = 0,
                ModsNeedingUpdate = 0,
                CriticalUpdates = 0,
                ModsUnchecked = 0
            };

            foreach (var mod in mods)
            {
                if (mod.CheckFailed || string.IsNullOrEmpty(mod.LatestVersion))
                {
                    stats.ModsUnchecked++;
                }
                else if (mod.NeedsUpdate)
                {
                    stats.ModsNeedingUpdate++;
                    if (IsCriticalUpdate(mod.Version, mod.LatestVersion))
                        stats.CriticalUpdates++;
                }
                else
                {
                    stats.ModsUpToDate++;
                }
            }

            return stats;
        }

        private static int CountVersionsBehind(string currentVersion, string latestVersion)
        {
            try
            {
                var curParts = (currentVersion ?? "").Split('.');
                var latParts = (latestVersion ?? "").Split('.');
                int maxLen = Math.Max(curParts.Length, latParts.Length);
                for (int i = 0; i < maxLen; i++)
                {
                    int cur = i < curParts.Length && int.TryParse(curParts[i], out int c) ? c : 0;
                    int lat = i < latParts.Length && int.TryParse(latParts[i], out int l) ? l : 0;
                    if (lat != cur)
                        return Math.Max(0, lat - cur);
                }
                return 0;
            }
            catch (Exception ex)
            {
                // Data-read path (version string parse, runs per mod per stats refresh): a visible
                // warning, once per cause, so an unexpected version format silently reporting
                // "0 behind" is diagnosable under BepInEx's default log filter.
                ReportParseFallback("CountVersionsBehind", currentVersion, latestVersion, "0 versions behind", ex);
                return 0;
            }
        }

        public static bool IsMajorUpdate(string currentVersion, string latestVersion) =>
            DetectBreakingChanges(currentVersion, latestVersion);

        private static bool DetectBreakingChanges(string currentVersion, string latestVersion)
        {
            if (string.IsNullOrEmpty(currentVersion) || string.IsNullOrEmpty(latestVersion))
                return false;

            try
            {
                var currentParts = currentVersion.Split('.');
                var latestParts = latestVersion.Split('.');

                if (currentParts.Length > 0 && latestParts.Length > 0 &&
                    int.TryParse(currentParts[0], out int curMajor) &&
                    int.TryParse(latestParts[0], out int latMajor))
                {
                    return latMajor > curMajor;
                }

                return false;
            }
            catch (Exception ex)
            {
                // Same as CountVersionsBehind: one visible warning per cause, reading "not major".
                ReportParseFallback("DetectBreakingChanges", currentVersion, latestVersion, "not a major update", ex);
                return false;
            }
        }

        // Causes already warned about this session: the method name plus the exception type. The parse
        // runs per mod on every stats refresh, so a warning per call would flood the log.
        private static readonly HashSet<string> WarnedCauses = new HashSet<string>();

        /// <summary>
        /// The version-parse fallback of CountVersionsBehind and DetectBreakingChanges: one LogWarning
        /// (through MumLog) per method and exception type for the session, naming the versions read and
        /// what the fallback reports. Diagnostic only: the caller's return value does not change.
        /// </summary>
        internal static bool ReportParseFallback(string method, string currentVersion, string latestVersion, string fallback, Exception ex)
        {
            string cause = method + ":" + (ex == null ? "null" : ex.GetType().FullName);
            lock (WarnedCauses)
            {
                if (!WarnedCauses.Add(cause)) return false;
            }
            MumLog.Warning("[ModComparisonView] " + method + "('" + currentVersion + "', '" + latestVersion + "') failed, so it reads "
                + fallback + ": " + (ex == null ? "no exception" : ex.Message)
                + ". Further " + cause + " failures this session are not logged.");
            return true;
        }

        private static bool IsCriticalUpdate(string currentVersion, string latestVersion)
        {
            var behind = CountVersionsBehind(currentVersion, latestVersion);
            return behind > 3 || DetectBreakingChanges(currentVersion, latestVersion);
        }
    }
}
