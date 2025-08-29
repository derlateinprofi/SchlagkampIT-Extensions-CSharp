using System.Diagnostics;
using Microsoft.Extensions.Logging;

namespace SchlagkampIT.Extensions;

public static class ProcessHelper
{
    public static async Task<string> ExecuteProcessAsync(
string? fileName,
string? arguments,
string? workingDirectory = null,
bool displayOutputInConsole = true)
    {
        var processInfo = new System.Diagnostics.ProcessStartInfo
        {
            FileName = fileName,
            Arguments = arguments,
            WorkingDirectory = workingDirectory,
            UseShellExecute = false, // Required for capturing output and errors
            CreateNoWindow = !displayOutputInConsole, // Show or hide the process console window
            Verb = "runas",
            RedirectStandardError = true, // Capture error output
            RedirectStandardOutput = false // Standard output is not captured
        };

        string errorOutput = string.Empty; // Initialize variable to capture errors

        using (var process = System.Diagnostics.Process.Start(processInfo))
        {
            using (var reader = process.StandardError)
            {
                errorOutput = await reader.ReadToEndAsync(); // Capture all errors as a single string
                if (!string.IsNullOrEmpty(errorOutput))
                {
                    Log.CreateLogger(typeof(ProcessHelper)).LogError("Process error output: {ErrorOutput}", errorOutput);
                }
            }

            await process.WaitForExitAsync();

            if (process.ExitCode != 0)
            {
                Log.CreateLogger(typeof(ProcessHelper)).LogError("Process '{FileName}' exited with code {ExitCode}. Error output: {ErrorOutput}", fileName, process.ExitCode, errorOutput);
                throw new Exception($"Error occurred while executing process '{fileName}' with arguments '{arguments}'.");
            }
        }

        return errorOutput; // Return the captured error output string for further use
    }

    public static List<Process> GetProcessesByPath(string exePath, string? module = null)
    {
        return Process.GetProcesses().AsParallel()
            .Where(p =>
            {
                try
                {
                    // Attempt to access MainModule to filter out inaccessible processes
                    var mainModule = p?.MainModule;
                    var hasName = (mainModule?.FileName?.Equals(exePath, StringComparison.OrdinalIgnoreCase) ?? false) || (mainModule?.ModuleName?.Equals(exePath, StringComparison.OrdinalIgnoreCase) ?? false);

                    if (string.IsNullOrEmpty(module))
                        return hasName;
                    else
                        return hasName && (p?.Modules?.OfType<ProcessModule>()?.Any(m => m.FileName.Equals(module, StringComparison.OrdinalIgnoreCase) || m.ModuleName.Equals(module, StringComparison.OrdinalIgnoreCase)) ?? false);
                }
                catch
                {
                    // Some processes might not allow access to their MainModule
                    return false;
                }
            }).ToList();
    }


    public static void KillProcessesByExePath(string exePath, string? module = null)
    {
        foreach (var process in GetProcessesByPath(exePath, module))
        {
            try
            {
                process.Kill();
                process.WaitForExit();
                Log.CreateLogger(typeof(ProcessHelper)).LogInformation("Killed process {Name} with ID {Id}", process.ProcessName, process.Id);
            }
            catch (Exception ex)
            {
                Log.CreateLogger(typeof(ProcessHelper)).LogError(ex, "Error killing process {Name} with ID {Id}", process.ProcessName, process.Id);
                throw;
            }
        }
    }

    public static void KillProcessesByPid(int pid)
    {
        var process = Process.GetProcessById(pid);

        try
        {
            process.Kill();
            process.WaitForExit();
            Log.CreateLogger(typeof(ProcessHelper)).LogInformation("Killed process {Name} with ID {Id}", process.ProcessName, process.Id);
        }
        catch (Exception ex)
        {
            Log.CreateLogger(typeof(ProcessHelper)).LogError(ex, "Error killing process by PID {Pid}", pid);
            throw;
        }
    }
}
