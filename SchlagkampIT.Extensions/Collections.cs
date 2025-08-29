using Microsoft.Extensions.Logging;

namespace SchlagkampIT.Extensions;

public static class Collections
{
    /// <summary>
    /// Get value of a specific column of a datarow
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="dr"></param>
    /// <param name="columnindex"></param>
    /// <returns></returns>
    public static T GetValue<T>(this IDictionary<string, object?> dict, string key, T defaultValue = default)
    {
        var success = dict.TryGetValue(key, out object? value);
        try
        {
            if (!success || (EqualityComparer<T>.Default.Equals(defaultValue, default(T)) && value is null))
            {
                return defaultValue;
            }

            // Attempt to convert the value to type T
            return (T)Convert.ChangeType(value!, typeof(T));
        }
        catch (Exception ex)
        {
            Log.CreateLogger(typeof(Collections)).LogError(ex, "Error converting dictionary value for key '{Key}' to type {Type}", key, typeof(T).FullName);
            // If conversion fails, return the default value of T
            return defaultValue;
        }
    }

    public static bool TryAdd<T>(this ICollection<T> collection, T value)
    {
        if (collection.Contains(value)) return false;

        try
        {
            collection.Add(value);
            return true;
        }
        catch (Exception ex)
        {
            Log.CreateLogger(typeof(Collections)).LogError(ex, "Error adding value to collection");
            return false;
        }
    }

    public static bool TryRemove<T>(this ICollection<T> collection, T value)
    {
        if (!collection.Contains(value)) return false;

        try
        {
            collection.Remove(value);
            return true;
        }
        catch (Exception ex)
        {
            Log.CreateLogger(typeof(Collections)).LogError(ex, "Error removing value from collection");
            return false;
        }
    }
}
