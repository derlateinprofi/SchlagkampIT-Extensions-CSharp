using Microsoft.Web.Administration;

namespace D3.Updater.Extensions
{
    public static class IISHelper
    {

        public static void StopAppPool(string appPoolName)
        {
            using (ServerManager serverManager = new ServerManager())
            {
                ApplicationPool appPool = serverManager?.ApplicationPools?.FirstOrDefault(ap => ap.Name == appPoolName);
                if (appPool != null && appPool.State != ObjectState.Stopped && appPool.State != ObjectState.Stopping)
                {
                    appPool.Stop();
                    serverManager.CommitChanges();

                    // Wait until the application pool is stopped with a timeout
                    int timeout = 30000; // Timeout in milliseconds (30 seconds)
                    int elapsed = 0;
                    while (appPool.State != ObjectState.Stopped && elapsed < timeout)
                    {
                        Thread.Sleep(100); // Wait for 100 milliseconds before checking again
                        elapsed += 100;
                        var serverManager2 = new ServerManager(); // Refresh the ServerManager instance
                        appPool = serverManager2.ApplicationPools[appPoolName];
                    }

                    if (appPool.State != ObjectState.Stopped)
                    {
                        throw new TimeoutException("Failed to stop the application pool within the allotted time.");
                    }
                }
            }
        }

        public static void StopSite(string siteName)
        {
            using (ServerManager serverManager = new ServerManager())
            {
                Site site = serverManager?.Sites?.FirstOrDefault(s => s.Name == siteName);
                if (site != null && site.State != ObjectState.Stopped && site.State != ObjectState.Stopping)
                {
                    site.Stop();
                    serverManager.CommitChanges();

                    // Wait until the site is stopped with a timeout
                    int timeout = 30000; // Timeout in milliseconds (30 seconds)
                    int elapsed = 0;
                    while (site.State != ObjectState.Stopped && elapsed < timeout)
                    {
                        Thread.Sleep(100); // Wait for 100 milliseconds before checking again
                        elapsed += 100;
                        var serverManager2 = new ServerManager(); // Refresh the ServerManager instance
                        site = serverManager2.Sites[siteName];
                    }

                    if (site.State != ObjectState.Stopped)
                    {
                        throw new TimeoutException("Failed to stop the site within the allotted time.");
                    }
                }
            }
        }

        public static void StartAppPool(string appPoolName)
        {
            using (ServerManager serverManager = new ServerManager())
            {
                ApplicationPool appPool = serverManager?.ApplicationPools?.FirstOrDefault(ap => ap.Name == appPoolName);
                if (appPool != null && appPool.State != ObjectState.Started && appPool.State != ObjectState.Starting)
                {
                    appPool.Start();
                    serverManager.CommitChanges();

                    // Wait until the application pool is stopped with a timeout
                    int timeout = 30000; // Timeout in milliseconds (30 seconds)
                    int elapsed = 0;
                    while (appPool.State != ObjectState.Started && elapsed < timeout)
                    {
                        Thread.Sleep(100); // Wait for 100 milliseconds before checking again
                        elapsed += 100;
                        var serverManager2 = new ServerManager(); // Refresh the ServerManager instance
                        appPool = serverManager2.ApplicationPools[appPoolName];
                    }

                    if (appPool.State != ObjectState.Started)
                    {
                        throw new TimeoutException("Failed to start the application pool within the allotted time.");
                    }
                }
            }
        }

        public static void StartSite(string siteName)
        {
            using (ServerManager serverManager = new ServerManager())
            {
                Site site = serverManager?.Sites?.FirstOrDefault(s => s.Name == siteName);
                if (site != null && site.State != ObjectState.Started && site.State != ObjectState.Starting)
                {
                    site.Start();
                    serverManager.CommitChanges();

                    // Wait until the site is stopped with a timeout
                    int timeout = 30000; // Timeout in milliseconds (30 seconds)
                    int elapsed = 0;
                    while (site.State != ObjectState.Started && elapsed < timeout)
                    {
                        Thread.Sleep(100); // Wait for 100 milliseconds before checking again
                        elapsed += 100;
                        var serverManager2 = new ServerManager(); // Refresh the ServerManager instance
                        site = serverManager2.Sites[siteName];
                    }

                    if (site.State != ObjectState.Started)
                    {
                        throw new TimeoutException("Failed to start the site within the allotted time.");
                    }
                }
            }
        }

        public static void InstallIIS()
        {
            var processInfo = new System.Diagnostics.ProcessStartInfo
            {
                FileName = "dism",
                Arguments = $"/online /enable-feature /featurename:IIS-WebServerRole /all /NoRestart",
                RedirectStandardOutput = false,
                RedirectStandardError = false,
                UseShellExecute = false,
                CreateNoWindow = false,
                Verb = "runas"
            };

            using (var process = System.Diagnostics.Process.Start(processInfo))
            {
                process.WaitForExit();

                if (process.ExitCode != 0)
                {
                    throw new Exception($"Error while installing IIS Feature");
                }
            }
        }

        public static bool IsIISInstalled()
        {
            return System.ServiceProcess.ServiceController.GetServices().Any(s => s.ServiceName.Equals("W3SVC", StringComparison.InvariantCultureIgnoreCase));
        }

        public static void CreateSite(string siteName, string protocol, string portconfiguration, string directory, AppPoolUser apppoolUser = null)
        {
            using (ServerManager serverManager = new ServerManager())
            {
                var site = serverManager?.Sites?.FirstOrDefault(s => s.Name == siteName);

                if (site != null) return;

                site = serverManager?.Sites?.Add(siteName, protocol, portconfiguration, directory);

                ApplicationPool newPool = serverManager?.ApplicationPools.Add(siteName);
                newPool.ManagedRuntimeVersion = "v4.0"; // Set the .NET version

                if (apppoolUser == null)
                { 
                    newPool.ProcessModel.IdentityType = ProcessModelIdentityType.NetworkService; // Set the identity type
                }
                else
                {
                    if(apppoolUser.Type == ProcessModelIdentityType.SpecificUser)
                    {
                        newPool.ProcessModel.UserName = apppoolUser.Username;
                        newPool.ProcessModel.Password = apppoolUser.Password;
                    }

                    newPool.ProcessModel.IdentityType = apppoolUser.Type;
                }

                site.ApplicationDefaults.ApplicationPoolName = newPool.Name; // Assign the application pool to the site

                serverManager?.CommitChanges();
            }
        }

        public static void SetAnonymousAuthentcation(string siteName, string username, string password)
        {
            using (ServerManager serverManager = new ServerManager())
            {
                // Get the configuration for the default website
                Configuration config = serverManager.GetApplicationHostConfiguration();
                ConfigurationSection anonymousAuthenticationSection = config.GetSection("system.webServer/security/authentication/anonymousAuthentication", siteName);

                // Enable anonymous authentication
                anonymousAuthenticationSection["enabled"] = true;

                // Set the custom username and password
                anonymousAuthenticationSection["userName"] = username;
                anonymousAuthenticationSection["password"] = password;

                // Commit the changes
                serverManager.CommitChanges();
            }
        }

        public static bool IsWebsiteSetup(string siteName)
        {
            try
            {
                using (ServerManager serverManager = new ServerManager())
                {
                    var site = serverManager?.Sites?.FirstOrDefault(s => s.Name == siteName);
                    return site != null;
                }
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.Message);
                return false;
            }
        }

    }

    public class AppPoolUser
    {
        public ProcessModelIdentityType Type { get; set; } = ProcessModelIdentityType.ApplicationPoolIdentity;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        public AppPoolUser() { }
        public AppPoolUser(ProcessModelIdentityType type, string username = "", string password = "")
        {
            Type = type;
            Username = username;
            Password = password;
        }
    }
}
