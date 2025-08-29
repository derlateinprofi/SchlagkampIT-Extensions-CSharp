using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace SchlagkampIT.Extensions;

[SupportedOSPlatform("windows")]
public static class ShortcutHelper
{
    /// <summary>
    /// Creates a Windows shortcut (.lnk file) at the specified path and name.
    /// </summary>
    /// <param name="shortcutFullPath">The full path (including .lnk name) where the shortcut will be created.</param>
    /// <param name="targetPath">The path to the executable or file the shortcut points to.</param>
    /// <param name="workingDirectory">The working directory for the shortcut (optional).</param>
    /// <param name="iconLocation">The path to the icon file or exe (optional, e.g. C:\\Path\\App.exe,0).</param>
    /// <param name="arguments">Command-line arguments for the shortcut target (optional).</param>
    public static void CreateShortcut(string shortcutFullPath, string targetPath, string? workingDirectory = null, string? iconLocation = null, string? arguments = null)
    {
    var dir = Path.GetDirectoryName(shortcutFullPath);
    if (!string.IsNullOrEmpty(dir)) IOExtensions.EnsureDirectory(dir);

    Type shellType = Type.GetTypeFromProgID("WScript.Shell")!;
    object shell = Activator.CreateInstance(shellType)!;
    object shortcut = shellType.InvokeMember("CreateShortcut", System.Reflection.BindingFlags.InvokeMethod, null, shell, new object[] { $"{shortcutFullPath}.lnk" })!;

        var shortcutType = shortcut.GetType();
        shortcutType.InvokeMember("TargetPath", System.Reflection.BindingFlags.SetProperty, null, shortcut, new object[] { targetPath });
        if (!string.IsNullOrEmpty(workingDirectory))
            shortcutType.InvokeMember("WorkingDirectory", System.Reflection.BindingFlags.SetProperty, null, shortcut, new object[] { workingDirectory });
        if (!string.IsNullOrEmpty(iconLocation))
            shortcutType.InvokeMember("IconLocation", System.Reflection.BindingFlags.SetProperty, null, shortcut, new object[] { iconLocation });
        if (!string.IsNullOrEmpty(arguments))
            shortcutType.InvokeMember("Arguments", System.Reflection.BindingFlags.SetProperty, null, shortcut, new object[] { arguments });

        shortcutType.InvokeMember("Save", System.Reflection.BindingFlags.InvokeMethod, null, shortcut, null);
        Marshal.FinalReleaseComObject(shortcut);
        Marshal.FinalReleaseComObject(shell);
    }

    public static void CreateWebShortcut(string shortcutFullPath, string targetPath, string? iconLocation = null)
    {
        using var writer = new StreamWriter($"{shortcutFullPath}.url");
        writer.WriteLine("[InternetShortcut]");
        writer.WriteLine($"URL={targetPath}");
    }
}
