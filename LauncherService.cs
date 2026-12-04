using System.Diagnostics;
using System.Threading.Tasks;
using CmlLib.Core;
using CmlLib.Core.Auth;
using CmlLib.Core.ProcessBuilder;

namespace PandaLauncher;

public class LauncherService
{
    private readonly MinecraftLauncher launcher =
        new MinecraftLauncher();

    public async Task LaunchAsync(
        string version,
        MSession session,
        int ramMb)
    {
        await launcher.InstallAsync(version);

        var options = new MLaunchOption
        {
            Session = session,
            MaximumRamMb = ramMb,
            MinimumRamMb = 1024
        };

        var process = await launcher.BuildProcessAsync(
            version, options);

        process.Start();
    }
}
