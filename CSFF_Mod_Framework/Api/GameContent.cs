using CSFFModFramework.Data;

namespace CSFFModFramework.Api;

/// <summary>
/// Look up runtime game objects by UniqueID or name. Wraps the game's own
/// <c>UniqueIDScriptable.GetFromID</c> for <see cref="UniqueIDScriptable"/>
/// types, the framework's per-type ScriptableObject indexes for non-UID
/// types (<c>CardTag</c>, <c>ActionTag</c>, etc.), and the framework's
/// sprite index (vanilla + mod <c>Resource/Picture</c> art) for <see cref="Sprite"/>.
///
/// Use after <see cref="FrameworkEvents.Loaded"/> has fired — earlier calls
/// may return null because indexes are not yet built.
/// </summary>
public static class GameContent
{
    /// <summary>
    /// Resolve <paramref name="idOrName"/> to a <typeparamref name="T"/>.
    /// For <see cref="UniqueIDScriptable"/> subtypes, <paramref name="idOrName"/>
    /// is treated as a UniqueID. For other ScriptableObject subtypes, it's
    /// treated as <c>ScriptableObject.name</c>. For <see cref="Sprite"/>, it's
    /// a sprite name (same index WarpResolver uses for Sprite-typed WarpData).
    /// Returns null if not found.
    /// </summary>
    public static T Find<T>(string idOrName) where T : UnityEngine.Object
    {
        if (string.IsNullOrEmpty(idOrName)) return null;

        // Sprite: not a ScriptableObject — served from the sprite index
        if (typeof(Sprite).IsAssignableFrom(typeof(T)))
        {
            if (Database.SpriteDict.TryGetValue(idOrName, out var sprite) && sprite is T tSprite)
                return tSprite;
            return null;
        }

        // UniqueIDScriptable: delegate to the game's own resolver
        if (typeof(UniqueIDScriptable).IsAssignableFrom(typeof(T)))
        {
            var uid = GameRegistry.GetByUid(idOrName);
            if (uid is T tUid) return tUid;
        }

        // ScriptableObject (any): per-type then flat name lookup
        if (typeof(ScriptableObject).IsAssignableFrom(typeof(T)))
        {
            var typed = Database.GetTypedSO(typeof(T), idOrName);
            if (typed is T tTyped) return tTyped;

            if (Database.AllScriptableObjectDict.TryGetValue(idOrName, out var so) && so is T tSO)
                return tSO;
        }

        return null;
    }

    /// <summary>
    /// Type-erased variant of <see cref="Find{T}"/>. Useful when the target type
    /// is only known at runtime (e.g. resolved from JSON metadata).
    /// </summary>
    public static UnityEngine.Object Find(Type type, string idOrName)
    {
        if (type == null || string.IsNullOrEmpty(idOrName)) return null;

        if (typeof(Sprite).IsAssignableFrom(type))
            return Database.SpriteDict.TryGetValue(idOrName, out var sprite) ? sprite : null;

        if (typeof(UniqueIDScriptable).IsAssignableFrom(type))
        {
            var uid = GameRegistry.GetByUid(idOrName);
            if (uid != null && type.IsInstanceOfType(uid)) return uid;
        }

        if (typeof(ScriptableObject).IsAssignableFrom(type))
        {
            var typed = Database.GetTypedSO(type, idOrName);
            if (typed != null && type.IsInstanceOfType(typed)) return typed;

            if (Database.AllScriptableObjectDict.TryGetValue(idOrName, out var so)
                && type.IsInstanceOfType(so))
                return so;
        }

        return null;
    }

    /// <summary>
    /// All loaded objects of the given type, copied into a new list when called:
    /// safe to enumerate while registering or removing objects of that type.
    /// </summary>
    public static IEnumerable<T> All<T>() where T : UnityEngine.Object
    {
        var result = new List<T>();
        if (typeof(UniqueIDScriptable).IsAssignableFrom(typeof(T)))
        {
            var dict = GameRegistry.AllUniqueObjects;
            if (dict != null)
            {
                foreach (DictionaryEntry entry in dict)
                    if (entry.Value is T t) result.Add(t);
            }
            return result;
        }

        if (typeof(ScriptableObject).IsAssignableFrom(typeof(T)))
        {
            foreach (var kv in Database.AllScriptableObjectDict)
                if (kv.Value is T t) result.Add(t);
        }
        return result;
    }
}
