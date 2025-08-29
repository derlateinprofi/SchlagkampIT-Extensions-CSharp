using WinScheduler = Microsoft.Win32.TaskScheduler;

namespace D3.Updater.Extensions
{
    internal static class SchedulerHelper
    {
        internal static void CreateOrUpdateScheduledTask(string taskName, string taskExecutable, string taskArguments, string workingDirectory)
        {
            // Define the service account user and password
            string serviceAccountUser = "NT AUTHORITY\\SYSTEM"; // or use a specific service account
            string serviceAccountPassword = null; // SYSTEM account does not require a password

            // Create a new task definition
            using (WinScheduler.TaskService ts = new WinScheduler.TaskService())
            {
                WinScheduler.TaskDefinition td = ts.NewTask();
                td.RegistrationInfo.Description = taskName;

                // Set the trigger to run at startup
                td.Triggers.Add(new WinScheduler.BootTrigger());

                // Ensure the task settings allow it to start immediately
                td.Settings.StartWhenAvailable = true;
                td.Principal.LogonType = WinScheduler.TaskLogonType.InteractiveTokenOrPassword;

                td.Settings.AllowDemandStart = true;
                td.Settings.AllowHardTerminate = true;
                td.Settings.DisallowStartIfOnBatteries = false;
                td.Settings.StopIfGoingOnBatteries = false;

                // Create the action to run the executable with arguments
                td.Actions.Add(new WinScheduler.ExecAction(taskExecutable, taskArguments, workingDirectory));

                // Register or update the task
                ts.RootFolder.RegisterTaskDefinition(taskName, td, WinScheduler.TaskCreation.CreateOrUpdate, serviceAccountUser, serviceAccountPassword, WinScheduler.TaskLogonType.ServiceAccount);

                Console.WriteLine("Task created or updated successfully.");
            }
        }

        internal static IEnumerable<(string Executable, string Arguments)> GetScheduledTaskActionByName(string taskName)
        {
            using (WinScheduler.TaskService ts = new WinScheduler.TaskService())
            {
                WinScheduler.Task task = ts.FindTask(taskName);
                if (task != null)
                {
                    Console.WriteLine($"Task '{taskName}' found.");
                    foreach (var action in task.Definition.Actions)
                    {
                        if (action is WinScheduler.ExecAction execAction)
                        {
                            Console.WriteLine($"Action: {execAction.Path} {execAction.Arguments}");
                            yield return (execAction.Path, execAction.Arguments);
                        }
                    }
                }
                else
                {
                    Console.WriteLine($"Task '{taskName}' not found.");
                }
            }
        }

    }
}
