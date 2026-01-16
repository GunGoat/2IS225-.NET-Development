using System.Text.Json;

namespace _2IS225_Project_EnvironmentCrime.Extensions;

/// <summary>
/// Extension methods for storing and retrieving objects in session.
/// </summary>
public static class SessionExtensions
{
    /// <summary>
    /// Stores an object in session as a JSON string.
    /// </summary>
    public static void Set<T>(this ISession session, string key, T value)
    {
        session.SetString(key, JsonSerializer.Serialize(value));
    }

    /// <summary>
    /// Retrieves an object from session by deserializing the stored JSON string.
    /// </summary>
    public static T? Get<T>(this ISession session, string key)
    {
        var value = session.GetString(key);
        return value == null
            ? default
            : JsonSerializer.Deserialize<T>(value);
    }
}