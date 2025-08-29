using System.Collections.Concurrent;
using System.Diagnostics;
using System.ServiceProcess;

namespace D3.Updater.Extensions;

    public static class WindowsServiceHelper
    {
        public static void StopServiceByName(string serviceName)
        {
            try
            {
                using (ServiceController serviceController = new ServiceController(serviceName))
                {
                    if (serviceController.Status != ServiceControllerStatus.Stopped)
                    {
                        if (serviceController.Status != ServiceControllerStatus.StopPending) serviceController.Stop();
                        WaitForStatusAsync(serviceController, ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(60)).GetAwaiter().GetResult();
                        //Serilog.Log.Information("Service {ServiceName} stopped successfully.", serviceName);
                    }
                    else
                    {
                        //Serilog.Log.Information("Service {ServiceName} is already stopped.", serviceName);
                    }
                }
            }
            catch (Exception ex)
            {
                //Serilog.Log.Error(ex, ex.Message);
            }
        }

        public static List<ProcessQuery> GetProcessesByPath(IEnumerable<ProcessQuery> queryObjects)
        {
            ConcurrentBag<ProcessQuery> result = new ConcurrentBag<ProcessQuery>(queryObjects);

            Process.GetProcesses().AsParallel()
                .ForAll(p =>
                {
                    try
                    {
                        // Attempt to access MainModule to filter out inaccessible processes
                        var mainModule = p?.MainModule;

                        foreach (var qo in result)
                        {
                            var hasName = (mainModule?.FileName?.Equals(qo.ExecutablePath, StringComparison.OrdinalIgnoreCase) ?? false) || (mainModule?.ModuleName?.Equals(qo.ExecutablePath, StringComparison.OrdinalIgnoreCase) ?? false);

                            if ((hasName && (string.IsNullOrEmpty(qo.Module) || (p?.Modules?.OfType<ProcessModule>()?.Any(m => m.FileName.Equals(qo.Module, StringComparison.OrdinalIgnoreCase) || m.ModuleName.Equals(qo.Module, StringComparison.OrdinalIgnoreCase)) ?? false))) && p != null)
                            {
                                qo.Processes.Add(p);
                            }
                        }
                    }
                    catch
                    {
                        // Some processes might not allow access to their MainModule
                    }
                });

            return result.ToList();
        }

        public static void StartService(string serviceName)
        {
            try
            {
                using (ServiceController serviceController = new ServiceController(serviceName))
                {
                    if (serviceController.Status != ServiceControllerStatus.Running)
                    {
                        if (serviceController.Status != ServiceControllerStatus.StartPending) serviceController.Start();
                        WaitForStatusAsync(serviceController, ServiceControllerStatus.Running, TimeSpan.FromSeconds(60)).GetAwaiter().GetResult();
                        //Serilog.Log.Information("Service {ServiceName} started successfully.", serviceName);
                    }
                    else
                    {
                        //Serilog.Log.Information("Service {ServiceName} is already stopped.", serviceName);
                    }
                }
            }
            catch (Exception ex)
            {
                //Serilog.Log.Error(ex, ex.Message);
                throw;
            }
        }

        static async Task WaitForStatusAsync(ServiceController service, ServiceControllerStatus desiredStatus, TimeSpan timeout)
        {
            DateTime startTime = DateTime.Now;

            while (service.Status != desiredStatus)
            {
                if (DateTime.Now - startTime > timeout)
                {
                    throw new System.TimeoutException("Service did not reach the desired status within the specified timeout.");
                }

                // Refresh the service status to get the latest update
                service.Refresh();

                // Wait for a short period before checking again
                await Task.Delay(500);
            }
        }

        public static bool IsServiceInstalled(string serviceName)
        {
            ServiceController[] services = ServiceController.GetServices();
            foreach (ServiceController service in services)
            {
                if (service.ServiceName.Equals(serviceName, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

    }

    public class ProcessQuery
    {
        public string? Key { get; set; }
        public string? ExecutablePath { get; set; }
        public string? Module { get; set; }
        public List<Process> Processes { get; set; } = new List<Process>();
    }
