namespace CSFFModFramework.Api;

/// <summary>
/// The arithmetic <see cref="StatAccess"/> uses to make a live stat READ a target value, kept to BCL types so
/// Development_Tools/Tests/Framework-StatAccessModifierArithmetic.Tests.ps1 can run it outside the game.
///
/// <para>The game's reading (EA 0.69e, <c>.decomp/InGameStat.cs</c> <c>CurrentValue</c>) is
/// <c>clamp(CurrentBaseValue + GlobalModifiedValue + CurrentCompositeValue + TemporaryModifiedValue
/// [+ AtBaseModifiedValue when not NotInBase], live min, live max)</c>, and a permanent change moves only the base.
/// So the base that makes the stat read N is N minus the modifier sum, whatever the current reading is; a delta
/// taken from the CLAMPED reading misses whenever the modifiers push the sum past the range (plan row AF1).</para>
/// </summary>
internal static class StatValueMath
{
    /// <summary>Every non-base term of the reading: AtBase counts only when the player is not out of base
    /// (<paramref name="notAtBase"/> false), as in <c>InGameStat.CurrentValue(_NotAtBase)</c>.</summary>
    internal static float ModifierSum(float global, float atBase, float composite, float temporary, bool notAtBase)
    {
        float sum = global + composite + temporary;
        if (!notAtBase) sum += atBase;
        return sum;
    }

    /// <summary>The base value at which the stat reads <paramref name="target"/> (before the live clamp).</summary>
    internal static float BaseForReading(float target, float modifierSum) => target - modifierSum;

    /// <summary>The permanent change that moves <paramref name="currentBase"/> to <see cref="BaseForReading"/>.</summary>
    internal static float PermanentDeltaForReading(float target, float currentBase, float modifierSum)
        => BaseForReading(target, modifierSum) - currentBase;
}
