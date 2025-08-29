using System.Diagnostics;

namespace SchlagkampIT.Extension;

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

                // Optionally write errors to console (visible in the spawned process's window)
                Console.Error.WriteLine(errorOutput);
            }

            await process.WaitForExitAsync();

            if (process.ExitCode != 0)
            {
                // You can log the captured error output with Serilog here
                //Serilog.Log.Error($"Process '{fileName}' exited with code {process.ExitCode}. Error output: {errorOutput}");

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
                //Serilog.Log.Information("Killed process {Name} with ID {Id}", process.ProcessName, process.Id);
            }
            catch (Exception ex)
            {
                //Serilog.Log.Error(ex, ex.Message);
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
            //Serilog.Log.Information("Killed process {Name} with ID {Id}", process.ProcessName, process.Id);
        }
        catch (Exception ex)
        {
            //Serilog.Log.Error(ex, ex.Message);
            throw;
        }
    }
}