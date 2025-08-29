using System.Data;

namespace SchlagkampIT.Extension;

public static class DataTableExtensions
{
    /// <summary>
    /// Set value of a column in a datarow
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="dr"></param>
    /// <param name="columnName"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    public static DataRow SetValue<T>(this DataRow dr, string columnName, T value)
    {
        dr.SetField(columnName, value);
        return dr;
    }

    /// <summary>
    /// Set value of a column in a datarow
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="dr"></param>
    /// <param name="columnindex"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    public static DataRow SetValue<T>(this DataRow dr, int columnindex, T value)
    {
        dr.SetField(columnindex, value);
        return dr;
    }

    /// <summary>
    /// Get value of a specific column of a datarow
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="dr"></param>
    /// <param name="columnindex"></param>
    /// <returns></returns>
    public static T GetValue<T>(this DataRow dr, int columnindex, T defaultValue = default)
    {

    var value = dr.Table.Columns.Count > columnindex ? dr[columnindex] : null;

        // Directly return the value if it's already of the correct type
        if (value is T t)
        {
            return t;
        }

        try
        {
            Type underlyingType = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);

            // Attempt to convert the value to type T
            return (T)Convert.ChangeType(value!, underlyingType);
        }
        catch
        {
            // If conversion fails, return the default value of T
            return defaultValue;
        }
    }

    /// <summary>
    /// Get value of a specific column of a datarow
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="dr"></param>
    /// <param name="columnName"></param>
    /// <returns></returns>
    public static T GetValue<T>(this DataRow dr, string columnName, T defaultValue = default)
    {
    return dr?.Table != null && dr.Table.Columns.Contains(columnName) ? dr.GetValue<T>(dr.Table.Columns.IndexOf(columnName), defaultValue) : defaultValue;
    }

    /// <summary>
    /// Get value of a specific column of a datarow
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="dr"></param>
    /// <param name="columnindex"></param>
    /// <returns></returns>
    public static T GetValue<T>(this DataRowView dr, int columnindex, T defaultValue = default)
    {
    if (dr?.DataView == null || dr.DataView.Table == null) return defaultValue;
    var value = dr.DataView.Table.Columns.Count > columnindex ? dr[columnindex] : null;

        // Directly return the value if it's already of the correct type
        if (value is T t)
        {
            return t;
        }

        try
        {
            Type underlyingType = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);

            // Attempt to convert the value to type T
            return (T)Convert.ChangeType(value!, underlyingType);
        }
        catch
        {
            // If conversion fails, return the default value of T
            return defaultValue;
        }
    }

    /// <summary>
    /// Get value of a specific column of a datarow
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="dr"></param>
    /// <param name="columnName"></param>
    /// <returns></returns>
    public static T GetValue<T>(this DataRowView dr, string columnName, T defaultValue = default)
    {
    if (dr?.DataView == null || dr.DataView.Table == null) return defaultValue;
    return dr.DataView.Table.Columns.Contains(columnName) ? dr.GetValue<T>(dr.DataView.Table.Columns.IndexOf(columnName), defaultValue) : defaultValue;
    }


    /// <summary>
    /// Get value of a specific column of a specific datarow
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="dt"></param>
    /// <param name="rowNumber"></param>
    /// <param name="columnindex"></param>
    /// <returns></returns>
    public static T GetValue<T>(this DataTable dt, int rowNumber, int columnindex)
    {
        if (dt == null) return default!;
        return dt.Rows.Count > rowNumber ? dt.Rows[rowNumber].GetValue<T>(columnindex) : default!;
    }

    /// <summary>
    /// Get value of a specific column of a specific datarow
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="dt"></param>
    /// <param name="rowNumber"></param>
    /// <param name="columnName"></param>
    /// <returns></returns>
    public static T GetValue<T>(this DataTable dt, int rowNumber, string columnName)
    {
        if (dt == null) return default!;
        return dt.Rows.Count > rowNumber ? dt.Rows[rowNumber].GetValue<T>(dt.Columns.IndexOf(columnName)) : default!;
    }

    /// <summary>
    /// Check if datatable has rows
    /// </summary>
    /// <param name="datatable"></param>
    /// <returns></returns>
    public static bool HasRows(this DataTable datatable)
    {
        return datatable.Rows.Count > 0;
    }

    /// <summary>
    /// Add columns to datacolumncollection
    /// </summary>
    /// <param name="dcc"></param>
    /// <param name="columnnames">Columnnames to be added</param>
    /// <returns></returns>
    public static DataColumnCollection AddRange(this DataColumnCollection dcc, params string[] columnnames)
    {
        foreach (var columnname in columnnames)
        {
            dcc.Add(columnname);
        }

        return dcc;
    }

    /// <summary>
    /// Add columns to DataTable
    /// </summary>
    /// <param name="dt"></param>
    /// <param name="columnnames">Columnnames to be added</param>
    /// <returns></returns>
    public static DataTable AddColumns(this DataTable dt, params string[] columnnames)
    {
        dt.Columns.AddRange(columnnames);

        return dt;
    }
}
