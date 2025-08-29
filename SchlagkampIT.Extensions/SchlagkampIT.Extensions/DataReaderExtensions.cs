using System.Data;
using Microsoft.Extensions.Logging;

namespace SchlagkampIT.Extensions;

public static class DataReaderExtensions
{
    public static T GetValue<T>(this IDataReader me, int ordinal, T defaultValue = default)
    {
        try
        {
            object? value = me.GetValue(ordinal);

            if (EqualityComparer<T>.Default.Equals(defaultValue, default) && (value == null || value == DBNull.Value))
            {
                return defaultValue;
            }

            // Directly return the value if it's already of the correct type
            if (value is T t)
            {
                return t;
            }

            Type underlyingType = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);

            // Attempt to convert the value to type T
            return (T)Convert.ChangeType(value!, underlyingType);
        }
        catch (Exception ex)
        {
            // Use the logging abstraction instead of Console to allow consumers/tests to configure logging
            try { Log.CreateLogger(typeof(DataReaderExtensions)).LogError(ex, ex.Message); } catch { }
            // If conversion fails, return the default value of T
            return defaultValue;
        }
    }

    public static T GetValue<T>(this IDataReader me, string name, T defaultValue = default)
    {
        try { return GetValue<T>(me, me.GetOrdinal(name), defaultValue); }
        catch (Exception ex)
        {
            try { Log.CreateLogger(typeof(DataReaderExtensions)).LogError(ex, ex.Message); } catch { }
            return defaultValue;
        }
    }
}
