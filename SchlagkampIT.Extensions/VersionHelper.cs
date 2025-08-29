using System.Diagnostics;
using Microsoft.Extensions.Logging;

namespace SchlagkampIT.Extensions;

public static class VersionHelper
{
    public static DateTime GetCompileDate()
    {
        string? exePath = Environment.ProcessPath;

        if (string.IsNullOrEmpty(exePath))
        {
            Log.CreateLogger(typeof(VersionHelper)).LogWarning("Executable path not found");
            return DateTime.MinValue;
        }

        FileInfo fileInfo = new FileInfo(exePath!);

        if (fileInfo.Exists)
        {
            DateTime compilationDate = GetCompilationDate(exePath);
            Log.CreateLogger(typeof(VersionHelper)).LogDebug("The compilation date of the current executable is: {CompilationDate}", compilationDate);
            return compilationDate;
        }
        else
        {
            Log.CreateLogger(typeof(VersionHelper)).LogWarning("Executable file not found");
            return DateTime.MinValue;
        }
    }

    private static DateTime GetCompilationDate(string file)
    {
        try
        {
            if (Path.GetExtension(file).Equals(".exe", StringComparison.OrdinalIgnoreCase))
            {
                return GetCompilationDateFromPeHeader(file);
            }
            else
            {
                return new FileInfo(file).LastWriteTime;
            }
        }
        catch (Exception ex)
        {
            Log.CreateLogger(typeof(VersionHelper)).LogError(ex, "Error getting compilation date from file: {File}", file);
            return new FileInfo(file).LastWriteTime;
        }
    }

    private static DateTime GetCompilationDateFromPeHeader(string filePath)
    {
        const int PeHeaderOffset = 60;
        const int LinkerTimestampOffset = 8;
        const int MinYear = 1980; // Define a minimum valid year for compilation dates
        int MaxYear = DateTime.Now.Year + 1; // Define a maximum valid year for compilation dates

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("File not found.", filePath);
        }

        try
        {
            byte[] buffer = new byte[2048];

            using (FileStream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            {
                if (stream.Length < PeHeaderOffset + 4)
                {
                    //Log.Warning("File too small to contain a valid PE header: {FilePath}", filePath);
                    return new FileInfo(filePath).CreationTime;
                }

                stream.Read(buffer, 0, buffer.Length);
            }

            // Validate PE header offset is within buffer bounds
            if (PeHeaderOffset >= buffer.Length - 4)
            {
                //Log.Warning("PE header offset out of bounds: {FilePath}", filePath);
                return new FileInfo(filePath).CreationTime;
            }

            int offset = BitConverter.ToInt32(buffer, PeHeaderOffset);

            // Validate PE header offset points to a valid location
            if (offset <= 0 || offset >= buffer.Length - LinkerTimestampOffset - 4)
            {
                //Log.Warning("Invalid PE header offset: {Offset} for file: {FilePath}", offset, filePath);
                return new FileInfo(filePath).CreationTime;
            }

            int secondsSince1970 = BitConverter.ToInt32(buffer, offset + LinkerTimestampOffset);

            // Basic validation: Ensure the timestamp is at least positive
            if (secondsSince1970 <= 0)
            {
                //Log.Warning("Invalid PE timestamp (negative or zero): {Seconds} for file: {FilePath}",
                //    secondsSince1970, filePath);
                return new FileInfo(filePath).CreationTime;
            }

            DateTime epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            DateTime compilationDate;
            try
            {
                compilationDate = epoch.AddSeconds(secondsSince1970);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Log.CreateLogger(typeof(VersionHelper)).LogWarning(ex, "Invalid PE timestamp (out of range): {Seconds} for file: {FilePath}", secondsSince1970, filePath);
                return new FileInfo(filePath).CreationTime;
            }

            // Check if the compilation date is within the valid range
            if (compilationDate.Year < MinYear || compilationDate.Year > MaxYear)
            {
                // Log the invalid timestamp
                Log.CreateLogger(typeof(VersionHelper)).LogWarning("Invalid PE header timestamp (year out of range): {CompilationDate} for file: {FilePath}", compilationDate, filePath);

                // Fall back to the file creation date as requested
                return new FileInfo(filePath).CreationTime;
            }

            return compilationDate;
        }
        catch (Exception ex)
        {
            Log.CreateLogger(typeof(VersionHelper)).LogError(ex, "Error while parsing PE header for file: {FilePath}", filePath);
            return new FileInfo(filePath).CreationTime;
        }
    }

    public static string GetVersionText(string file)
    {
        try
        {
            if (File.Exists(file))
            {
                string versionInfo = FileVersionInfo.GetVersionInfo(file)?.FileVersion ?? string.Empty;
                DateTime compilationDate = GetCompilationDate(file);
                string dateText = compilationDate.ToShortDateString();

                return $"{versionInfo} - {dateText}".Trim('-', ' ');
            }
        }
        catch (Exception ex)
        {
            Log.CreateLogger(typeof(VersionHelper)).LogError(ex, "Error getting version text for file: {File}", file);
        }

        return "N/A";
    }
}
