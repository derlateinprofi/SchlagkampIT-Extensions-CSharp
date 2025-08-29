using System.IO;

namespace D3.Updater.Extensions
{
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
                    Console.WriteLine($"InstallUtil.exe found at: {installUtilPath}");
                    return installUtilPath;
                }
            }

            return null;
        }
    }
}