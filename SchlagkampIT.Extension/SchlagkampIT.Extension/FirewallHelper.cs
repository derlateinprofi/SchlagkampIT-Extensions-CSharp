using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace D3.Updater.Extensions
{
    public static class FirewallHelper
    {
        [Flags]
        public enum FirewallProfile
        {
            Domain = 1,
            Private = 2,
            Public = 4,
            All = Domain | Private | Public
        }

        private static string ToNetshProfileString(FirewallProfile profile)
        {
            if (profile == FirewallProfile.All)
                return "any";
            var profiles = new List<string>();
            if (profile.HasFlag(FirewallProfile.Domain)) profiles.Add("domain");
            if (profile.HasFlag(FirewallProfile.Private)) profiles.Add("private");
            if (profile.HasFlag(FirewallProfile.Public)) profiles.Add("public");
            return string.Join(",", profiles);
        }

        public static bool CreateInboundRule(string ruleName, string port, string description = null, FirewallProfile profile = FirewallProfile.All)
        {
            try
            {
                var profileStr = ToNetshProfileString(profile);
                var args = $"advfirewall firewall add rule name=\"{ruleName}\" dir=in action=allow protocol=TCP localport={port} profile={profileStr}";
                if (!string.IsNullOrEmpty(description))
                    args += $" description=\"{description}\"";

                var process = new System.Diagnostics.Process
                {
                    StartInfo = new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = "netsh",
                        Arguments = args,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        UseShellExecute = false,
                        CreateNoWindow = true
                    }
                };
                process.Start();
                process.WaitForExit();
                return process.ExitCode == 0;
            }
            catch
            {
                return false;
            }
        }
    }
}
