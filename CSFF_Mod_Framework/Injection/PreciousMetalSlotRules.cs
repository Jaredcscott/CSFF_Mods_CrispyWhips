namespace CSFFModFramework.Injection;

/// <summary>
/// The pure rule behind <see cref="PreciousMetalSlotGuard"/> (framework 2.29.4, EA 0.70b, owner decision Q3
/// "Block in C#", 2026-12-03). BCL types only, so <c>Development_Tools/Tests/Framework-PreciousMetalSlotGuard.Tests.ps1</c>
/// calls it by reflection from the built DLL.
///
/// <para>
/// EA 0.70 put Gold (Metal Type 150), Silver (160) and Lead (170) on the same Metal Nugget card as copper (100) to
/// iron (200). A blueprint slot's <c>Special4</c> range is one interval, so a slot meant for "any metal" (Special4
/// off, or a range such as 0..200) cannot keep iron while leaving the three out. A slot is GUARDED when its range
/// admits some value in 150..170 AND some value outside it; a guarded slot of a mod blueprint refuses a card whose
/// Metal Type is in 150..170. A slot for one precious metal (vanilla's lead crucible: 170..170) is never guarded.
/// </para>
/// </summary>
internal static class PreciousMetalSlotRules
{
    internal const float Low = 150f;
    internal const float High = 170f;

    // Metal Type values are whole numbers; half a step either way absorbs float noise from averaged transfers.
    private const float Tolerance = 0.5f;

    /// <summary>True when a slot's Special4 rule takes the precious band and some other metal too.</summary>
    /// <param name="active">Special4.Active: an inactive range accepts every value (vanilla <c>OptionalRangeValue.IsInRange</c>).</param>
    /// <param name="min">Special4.FloatValue.</param>
    /// <param name="max">Special4.MaxValue. Equal to min: that value only. Below min: min and above.</param>
    internal static bool IsGuardedRange(bool active, float min, float max)
    {
        if (!active) return true;
        if (Approximately(min, max)) return false;                  // one exact value: wholly inside or outside
        if (min > max) return min <= High + Tolerance;              // open-ended [min, inf): always reaches past 170
        bool overlaps = min <= High + Tolerance && max >= Low - Tolerance;
        bool reachesOutside = min < Low - Tolerance || max > High + Tolerance;
        return overlaps && reachesOutside;
    }

    /// <summary>True for a Metal Type in the gold..lead band (150..170).</summary>
    internal static bool IsPrecious(float metalType) => metalType >= Low - Tolerance && metalType <= High + Tolerance;

    /// <summary>
    /// The decision for one check that vanilla accepted: refuse when the slot is spent (not a DontSpend tool slot),
    /// guarded, and the card carries a precious Metal Type.
    /// </summary>
    internal static bool Refuse(bool slotIsSpent, bool active, float min, float max, bool cardHasMetalType, float cardMetalType)
        => slotIsSpent && cardHasMetalType && IsPrecious(cardMetalType) && IsGuardedRange(active, min, max);

    internal static bool Approximately(float a, float b) => Math.Abs(a - b) < 0.001f;
}
