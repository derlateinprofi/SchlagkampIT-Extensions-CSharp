using System.Data;
using Microsoft.Extensions.Logging;

namespace SchlagkampIT.Extensions;

public static class DataTableExtensions
{
    public static DataRow SetValue<T>(this DataRow dr, string columnName, T value)
    {
        dr.SetField(columnName, value);
        return dr;
    }

    public static DataRow SetValue<T>(this DataRow dr, int columnindex, T value)
    {
        dr.SetField(columnindex, value);
        return dr;
    }

    public static T GetValue<T>(this DataRow dr, int columnindex, T defaultValue = default)
    {
        try
        {
            var value = dr.Table != null && dr.Table.Columns.Count > columnindex ? dr[columnindex] : null;

            if (value is T t) return t;

            Type underlyingType = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);
            return (T)Convert.ChangeType(value!, underlyingType);
        }
        catch (Exception ex)
        {
            Log.CreateLogger(typeof(DataTableExtensions)).LogError(ex, "Error converting DataRow value at index {Index} to type {Type}", columnindex, typeof(T).FullName);
            return defaultValue;
        }
    }

    public static T GetValue<T>(this DataRow dr, string columnName, T defaultValue = default)
    {
        if (dr?.Table == null) return defaultValue;
        return dr.Table.Columns.Contains(columnName) ? dr.GetValue<T>(dr.Table.Columns.IndexOf(columnName), defaultValue) : defaultValue;
    }

    public static T GetValue<T>(this DataRowView dr, int columnindex, T defaultValue = default)
    {
        try
        {
            if (dr?.DataView == null || dr.DataView.Table == null) return defaultValue;
            var value = dr.DataView.Table.Columns.Count > columnindex ? dr[columnindex] : null;

            if (value is T t) return t;

            Type underlyingType = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);
            return (T)Convert.ChangeType(value!, underlyingType);
        }
        catch (Exception ex)
        {
            Log.CreateLogger(typeof(DataTableExtensions)).LogError(ex, "Error converting DataRowView value at index {Index} to type {Type}", columnindex, typeof(T).FullName);
            return defaultValue;
        }
    }

    public static T GetValue<T>(this DataRowView dr, string columnName, T defaultValue = default)
    {
        if (dr?.DataView == null || dr.DataView.Table == null) return defaultValue;
        return dr.DataView.Table.Columns.Contains(columnName) ? dr.GetValue<T>(dr.DataView.Table.Columns.IndexOf(columnName), defaultValue) : defaultValue;
    }

    public static T GetValue<T>(this DataTable dt, int rowNumber, int columnindex)
    {
        if (dt == null) return default!;
        return dt.Rows.Count > rowNumber ? dt.Rows[rowNumber].GetValue<T>(columnindex) : default!;
    }

    public static T GetValue<T>(this DataTable dt, int rowNumber, string columnName)
    {
        if (dt == null) return default!;
        return dt.Rows.Count > rowNumber ? dt.Rows[rowNumber].GetValue<T>(dt.Columns.IndexOf(columnName)) : default!;
    }

    public static bool HasRows(this DataTable datatable)
    {
        return datatable.Rows.Count > 0;
    }

    public static DataColumnCollection AddRange(this DataColumnCollection dcc, params string[] columnnames)
    {
        foreach (var columnname in columnnames)
        {
            dcc.Add(columnname);
        }

        return dcc;
    }

    public static DataTable AddColumns(this DataTable dt, params string[] columnnames)
    {
        foreach (var columnname in columnnames)
        {
            dt.Columns.Add(columnname);
        }

        return dt;
    }
}
