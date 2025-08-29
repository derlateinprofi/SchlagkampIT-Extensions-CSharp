namespace SchlagkampIT.Extension;

using Microsoft.Extensions.Logging;

public static class InstallUtilHelper
{
    public static string? GetInstallUtilPath()
    {
        string frameworkPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Microsoft.NET", "Framework64");
        string[] versions = Directory.GetDirectories(frameworkPath).OrderDescending().ToArray();

        foreach (string version in versions)
        {
            string installUtilPath = Path.Combine(version, "InstallUtil.exe");
            if (File.Exists(installUtilPath))
            {
                Log.CreateLogger(typeof(InstallUtilHelper)).LogInformation("InstallUtil.exe found at: {Path}", installUtilPath);
                return installUtilPath;
            }
        }

        return null;
    }
}