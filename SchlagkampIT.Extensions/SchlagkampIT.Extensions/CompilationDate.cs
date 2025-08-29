using Microsoft.Extensions.Logging;

namespace SchlagkampIT.Extensions;

public static class CompilationDate
{
    public static DateTime GetCompileDate()
    {
        string? exePath = Environment.ProcessPath;
        if (string.IsNullOrEmpty(exePath))
        {
            Log.CreateLogger(typeof(CompilationDate)).LogWarning("Executable path not available.");
            return DateTime.MinValue;
        }

        FileInfo fileInfo = new FileInfo(exePath);

        if (fileInfo.Exists)
        {
            DateTime compilationDate = GetCompilationDate(exePath);
            Log.CreateLogger(typeof(CompilationDate)).LogInformation("The compilation date of the current executable is: {CompilationDate}", compilationDate);
            return compilationDate;
        }
        else
        {
            Log.CreateLogger(typeof(CompilationDate)).LogWarning("Executable file not found.");
            return DateTime.MinValue;
        }
    }

    private static DateTime GetCompilationDate(string filePath)
    {
        const int PeHeaderOffset = 60;
        const int LinkerTimestampOffset = 8;

        // Correctly initialize the buffer with a size of 2048 bytes
        byte[] buffer = new byte[2048];
        using (FileStream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
        {
            stream.Read(buffer, 0, buffer.Length);
        }

        int offset = BitConverter.ToInt32(buffer, PeHeaderOffset);
        int secondsSince1970 = BitConverter.ToInt32(buffer, offset + LinkerTimestampOffset);
        DateTime epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        DateTime compilationDate = epoch.AddSeconds(secondsSince1970);

        return compilationDate;
    }
}
