namespace CSFFModFramework.Gif;

/// <summary>
/// Runtime representation of a decoded GIF: frame sprites + per-frame delays.
/// Built by GifLoader and looked up by name from GifAnimationService.
/// </summary>
public class GifFrameSet
{
    public string Name;
    public Sprite[] Frames;
    public float[] Delays;    // per-frame delay in seconds (Safe variant from UnityGifDecoder)

    /// <summary>
    /// Decode-time default only: GifLoader's two decoders set it true, and nothing writes it afterwards. One frame set
    /// is shared by every card that names the GIF, so the Loop a card's definition asks for travels on
    /// <see cref="GifSelection"/> and is kept per <see cref="GifPlayer"/> (before plan row P10-21 each resolve stamped
    /// it here, and the last card resolved decided for all of them).
    /// </summary>
    public bool Loop;
}

/// <summary>
/// The GIF one card's definition picked: the shared decoded frames plus the Loop of the play definition that matched
/// (CookingGif, a ConditionSets entry or CardGif). The default value (no frames) means no GIF applies.
/// </summary>
public readonly struct GifSelection
{
    public readonly GifFrameSet FrameSet;
    public readonly bool Loop;

    public GifSelection(GifFrameSet frameSet, bool loop)
    {
        FrameSet = frameSet;
        Loop = loop;
    }
}
