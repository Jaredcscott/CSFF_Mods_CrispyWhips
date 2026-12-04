using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace CSFFModFramework.Util;

/// <summary>
/// Shared reflection utility methods for accessing and modifying game object fields at runtime.
/// Used by ProducedCardService, mods, and other framework components.
/// </summary>
internal static class ReflectionHelpers
{
    private static readonly BindingFlags InstanceFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    /// <summary>
    /// Gets the value of a named field from an object using reflection.
    /// </summary>
    public static object GetFieldValue(object owner, string fieldName)
    {
        if (owner == null || string.IsNullOrEmpty(fieldName)) return null;
        var field = owner.GetType().GetField(fieldName, InstanceFlags);
        return field?.GetValue(owner);
    }

    /// <summary>
    /// Attempts to get an integer value from a field, handling int, long, short, and byte types.
    /// </summary>
    public static bool TryGetIntFieldValue(object owner, string fieldName, out int value)
    {
        value = 0;
        var raw = GetFieldValue(owner, fieldName);
        return TryGetIntValue(raw, out value);
    }

    /// <summary>
    /// Attempts to convert a value to an integer, handling int, long, short, and byte types.
    /// </summary>
    public static bool TryGetIntValue(object value, out int result)
    {
        switch (value)
        {
            case int intValue:
                result = intValue;
                return true;
            case long longValue:
                result = (int)longValue;
                return true;
            case short shortValue:
                result = shortValue;
                return true;
            case byte byteValue:
                result = byteValue;
                return true;
            default:
                result = 0;
                return false;
        }
    }

    /// <summary>
    /// Sets a field value if the field exists and the value type matches.
    /// </summary>
    public static bool SetFieldValueIfPresent(Type ownerType, object owner, string fieldName, object value)
    {
        var field = AccessTools.Field(ownerType, fieldName);
        if (field == null || value == null)
            return false;

        if (!field.FieldType.IsInstanceOfType(value))
            return false;

        field.SetValue(owner, value);
        return true;
    }

    /// <summary>
    /// Sets a numeric field value with type conversion if needed.
    /// </summary>
    public static bool SetNumericFieldIfPresent(Type ownerType, object owner, string fieldName, int value)
    {
        var field = AccessTools.Field(ownerType, fieldName);
        if (field == null)
            return false;

        try
        {
            object converted = field.FieldType.IsEnum
                ? Enum.ToObject(field.FieldType, value)
                : Convert.ChangeType(value, field.FieldType);
            field.SetValue(owner, converted);
            return true;
        }
        catch (Exception ex)
        {
            Log.Debug($"ReflectionHelpers.SetNumericFieldIfPresent: conversion/set failed for {ownerType.Name}.{fieldName}: {ex.GetType().Name} {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Creates a Vector2, Vector2Int, or similar struct with x and y fields.
    /// </summary>
    public static object CreateVectorLike(Type vectorType, int x, int y)
    {
        if (vectorType == null)
            return null;

        try
        {
            if (vectorType == typeof(Vector2Int))
                return new Vector2Int(x, y);

            var instance = Activator.CreateInstance(vectorType);
            var xField = AccessTools.Field(vectorType, "x");
            var yField = AccessTools.Field(vectorType, "y");
            if (xField != null && yField != null)
            {
                xField.SetValue(instance, Convert.ChangeType(x, xField.FieldType));
                yField.SetValue(instance, Convert.ChangeType(y, yField.FieldType));
            }

            return instance;
        }
        catch (Exception ex)
        {
            Log.Debug($"ReflectionHelpers.CreateVectorLike: failed for {vectorType.Name}: {ex.GetType().Name} {ex.Message}");
            return null;
        }
    }

    // ── Inheritance-walking member access ────────────────────────────────────

    /// <summary>
    /// Walks the inheritance chain to find a field by name (DeclaredOnly at each level).
    /// Returns null silently if not found — avoids AccessTools.Field log spam for optional fields.
    /// </summary>
    public static FieldInfo FindField(Type type, string name)
    {
        for (var t = type; t != null && t != typeof(object); t = t.BaseType)
        {
            var f = t.GetField(name, InstanceFlags | BindingFlags.DeclaredOnly);
            if (f != null) return f;
        }
        return null;
    }

    /// <summary>
    /// Walks the inheritance chain to find a property by name.
    /// </summary>
    public static PropertyInfo FindProperty(Type type, string name)
    {
        for (var t = type; t != null && t != typeof(object); t = t.BaseType)
        {
            var p = t.GetProperty(name, InstanceFlags | BindingFlags.DeclaredOnly);
            if (p != null) return p;
        }
        return null;
    }

    /// <summary>
    /// Gets a member value via property first, then field, walking the inheritance chain.
    /// Returns null silently on failure.
    /// </summary>
    public static object GetMemberValue(object instance, string name)
    {
        if (instance == null || string.IsNullOrEmpty(name)) return null;
        try
        {
            var t = instance.GetType();
            var prop = FindProperty(t, name);
            if (prop?.CanRead == true) return prop.GetValue(instance, null);
            return FindField(t, name)?.GetValue(instance);
        }
        catch (Exception ex) { Log.Debug($"ReflectionHelpers.GetMemberValue: read failed for member '{name}' on {instance.GetType().Name}: {Log.ExceptionText(ex)}"); return null; }
    }

    /// <summary>
    /// Sets a member value via property setter (including non-public) then field, walking the inheritance chain.
    /// Returns true on success.
    /// </summary>
    public static bool SetMemberValue(object instance, string name, object value)
    {
        if (instance == null || string.IsNullOrEmpty(name)) return false;
        try
        {
            var t = instance.GetType();
            var prop = FindProperty(t, name);
            if (prop != null)
            {
                var setter = prop.GetSetMethod(nonPublic: true);
                if (setter != null)
                {
                    setter.Invoke(instance, new[] { value });
                    Api.StatAccess.InvalidateIfStatValue(instance, name);
                    return true;
                }
            }
            var field = FindField(t, name);
            if (field != null)
            {
                field.SetValue(instance, value);
                Api.StatAccess.InvalidateIfStatValue(instance, name);
                return true;
            }
        }
        catch (Exception ex) { Log.Debug($"ReflectionHelpers.SetMemberValue: write failed for member '{name}' on {instance.GetType().Name}: {Log.ExceptionText(ex)}"); }
        return false;
    }

    // ── Array append ─────────────────────────────────────────────────────────

    /// <summary>
    /// Returns a new array with <paramref name="element"/> appended to the end.
    /// Replaces the common Array.CreateInstance / Array.Copy / SetValue pattern.
    /// </summary>
    public static T[] AppendToArray<T>(T[] array, T element)
    {
        var newArr = new T[(array?.Length ?? 0) + 1];
        if (array != null && array.Length > 0)
            Array.Copy(array, newArr, array.Length);
        newArr[newArr.Length - 1] = element;
        return newArr;
    }

    // ── Initializers ─────────────────────────────────────────────────────────

    /// <summary>
    /// Initializes all null fields in an object with their default values, recursively up to a depth limit.
    /// Used to ensure ProducedCards and other nested structures have proper initialized fields.
    /// Only fields Unity itself would serialize are touched: the engine reads a null runtime-only
    /// field as "not set", so filling one changes game behaviour (see UnitySerializesField).
    /// </summary>
    public static int InitializeSerializableDefaults(object owner, int depth)
    {
        if (owner == null || depth < 0) return 0;

        int initialized = 0;
        foreach (var field in owner.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
        {
            if (field.IsInitOnly) continue;
            if (!UnitySerializesField(field)) continue;

            var fieldType = field.FieldType;
            if (fieldType == typeof(string) || fieldType.IsPrimitive || fieldType.IsEnum || fieldType == typeof(decimal))
                continue;
            if (typeof(UnityEngine.Object).IsAssignableFrom(fieldType))
                continue;

            var currentValue = field.GetValue(owner);
            if (currentValue != null)
                continue;

            object replacement = null;
            if (fieldType.IsArray)
            {
                replacement = Array.CreateInstance(fieldType.GetElementType() ?? typeof(object), 0);
            }
            else if (!fieldType.IsAbstract && !fieldType.IsInterface
                     && Reflection.ReflectionCache.HasParameterlessCtor(fieldType))
            {
                try
                {
                    replacement = Activator.CreateInstance(fieldType);
                }
                catch (Exception ex)
                {
                    Log.Debug($"ReflectionHelpers.InitializeSerializableDefaults: CreateInstance failed for field '{field.Name}' ({fieldType.Name}) on {owner.GetType().Name}: {Log.ExceptionText(ex)}");
                    replacement = null;
                }
            }

            if (replacement == null)
                continue;

            field.SetValue(owner, replacement);
            initialized++;

            if (depth > 0 && !(replacement is Array) && !(replacement is IList))
                initialized += InitializeSerializableDefaults(replacement, depth - 1);
        }

        return initialized;
    }

    /// <summary>
    /// True when Unity's serializer would populate this field, so a null in it is a loader gap worth
    /// filling. Unity leaves [NonSerialized] fields, non-public fields without [SerializeField], and
    /// fields of non-[Serializable] classes null, and the game treats that null as meaningful:
    /// <c>CardDrop.DropDurabilities</c> is a [NonSerialized] <c>TransferedDurabilities</c> whose
    /// parameterless constructor marks every stat Active at 0, and a non-null one makes
    /// <c>ProduceCards</c> hand it to <c>InGameCardBase.Init</c>, which then zeroes every active
    /// durability of the spawned card (.decomp/GameManager.cs ProduceCards, InGameCardBase.cs Init;
    /// chain traced on the EA 0.68b decompile, 2026-09-25). Before 2.26.7 this helper filled it on
    /// every mod ProducedCards drop.
    /// </summary>
    private static bool UnitySerializesField(FieldInfo field)
    {
        if (field.IsNotSerialized) return false;
        if (!field.IsPublic && !field.IsDefined(typeof(SerializeField), true)) return false;

        var t = field.FieldType;
        if (t.IsArray) t = t.GetElementType();
        else if (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(List<>)) t = t.GetGenericArguments()[0];
        if (t == null) return false;
        if (t.IsValueType || t == typeof(string) || typeof(UnityEngine.Object).IsAssignableFrom(t)) return true;
        return t.IsSerializable; // true for [Serializable] classes; false for e.g. TransferedDurabilities
    }

    /// <summary>
    /// The instance method <paramref name="name"/> on <paramref name="type"/> (public or not, declared or
    /// inherited) whose first parameters are exactly <paramref name="leading"/> and whose remaining parameters
    /// are all optional; null when there is none. A game update that appends a defaulted parameter (EA 0.70b
    /// added <c>TemporaryStatApplication _Application = null</c> to <c>GameManager.ChangeStatValue</c>) breaks
    /// an exact-types lookup but not this one. Call it with <see cref="PadOptionalArgs"/>.
    /// </summary>
    public static MethodInfo FindMethodWithOptionalTail(Type type, string name, params Type[] leading)
    {
        if (type == null || string.IsNullOrEmpty(name)) return null;
        leading ??= Type.EmptyTypes;
        MethodInfo exact = null, tailed = null;
        foreach (var m in AccessTools.GetDeclaredMethods(type).Concat(type.GetMethods(InstanceFlags)))
        {
            if (m.Name != name || m.IsStatic) continue;
            var ps = m.GetParameters();
            if (ps.Length < leading.Length) continue;
            bool match = true;
            for (int i = 0; i < leading.Length && match; i++) match = ps[i].ParameterType == leading[i];
            for (int i = leading.Length; i < ps.Length && match; i++) match = ps[i].IsOptional;
            if (!match) continue;
            if (ps.Length == leading.Length) exact ??= m;
            else tailed ??= m;
        }
        return exact ?? tailed;
    }

    /// <summary>
    /// <paramref name="leading"/> followed by the default value of each further parameter of
    /// <paramref name="method"/>, so <c>MethodInfo.Invoke</c> receives the full argument count it requires
    /// (it never fills optional parameters itself). A default with no recorded value is passed as null,
    /// which Invoke turns into the type's default for a value type.
    /// </summary>
    public static object[] PadOptionalArgs(MethodInfo method, params object[] leading)
    {
        leading ??= Array.Empty<object>();
        var ps = method.GetParameters();
        if (ps.Length <= leading.Length) return leading;
        var args = new object[ps.Length];
        Array.Copy(leading, args, leading.Length);
        for (int i = leading.Length; i < ps.Length; i++)
        {
            var d = ps[i].DefaultValue;
            args[i] = d == null || d is DBNull || d == Type.Missing ? null : d;
        }
        return args;
    }
}
