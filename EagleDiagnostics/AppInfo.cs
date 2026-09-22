using System.Diagnostics;
using System.Reflection;

namespace EagleDiagnostics;

public static class AppInfo
{
    public static string Version =>
        Assembly.GetExecutingAssembly()
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()
            ?.InformationalVersion
        ?? "Unknown";

    public static void OpenLatestReleasePage()
    {
        Process.Start(new ProcessStartInfo
        {
            FileName =
                "https://github.com/NeutralEagle/EagleDiagnostics/releases/latest",
            UseShellExecute = true
        });
    }
}
