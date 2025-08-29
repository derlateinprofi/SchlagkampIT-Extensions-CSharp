using System.Text.RegularExpressions;

using Microsoft.Extensions.Logging;

namespace SchlagkampIT.Extensions;

public static class DataTypeExtensions
{
    /// <summary>
    /// Truncate a given string to a specific max length
    /// </summary>
    /// <param name="value"></param>
    /// <param name="maxLength"></param>
    /// <returns></returns>
    public static string Truncate(this string? value, int maxLength)
    {
        if (string.IsNullOrEmpty(value)) return string.Empty;
        return value.Length <= maxLength ? value : value.Substring(0, maxLength);
    }

    public static T TryParse<T>(this object? value, T defaultValue = default)
    {
        // Directly return the value if it's already of the correct type
        if (value is T t)
        {
            return t;
        }

        try
        {
            if (value == null) return defaultValue;
            Type underlyingType = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);

            // Attempt to convert the value to type T
            return (T)Convert.ChangeType(value!, underlyingType)!;
        }
        catch (Exception ex)
        {
            Log.CreateLogger(typeof(DataTypeExtensions)).LogError(ex, "Error parsing value to type {Type}", typeof(T).FullName);
            // If conversion fails, return the default value of T
            return defaultValue;
        }
    }

    public static string Remove(this string value, string regexClause)
    {
        return DataTypeExtensions.Replace(value, regexClause, string.Empty);
    }

    public static string Replace(this string value, string regexClause, string replaceText, RegexOptions options = RegexOptions.None)
    {
        return Regex.Replace(value, regexClause, replaceText, options);
    }

    public static bool IsNullOrDBNull(this object obj)
    {
        return obj == null || obj == DBNull.Value;
    }
}
