using Avalonia;
using AVAModeler.Mcp;
using AVAModeler.Modeler.UI;
using AVAModeler.Tools;

namespace AVAModeler;

internal static class Program
{
    /// <summary>
    /// Starts the app; an object file on the command line opens in the Modeler. With <c>--mcp</c> it runs no window at
    /// all: it serves the Model Context Protocol on stdio for an AI agent instead (see <see cref="McpCommandLine"/>).
    /// <c>install-desktop</c> and <c>uninstall-desktop</c> put AVA Modeler in the Linux app launcher or take it out
    /// (see <see cref="DesktopEntry"/>), with no window either.
    /// </summary>
    [STAThread]
    public static int Main(string[] args)
    {
        // Linux: put the app in the app launcher, with its icon (or take it out); no window opens.
        if (DesktopEntry.IsCommand(args)) return DesktopEntry.Run(args[0].ToLowerInvariant(), Console.Out, Console.Error);
        if (McpCommandLine.Wanted(args))
        {
            // Ctrl+C or a stop signal ends the server cleanly (the network door closes its port and ends its sessions).
            using var stop = new CancellationTokenSource();
            Console.CancelKeyPress += (_, e) => { e.Cancel = true; stop.Cancel(); };
            using var term = System.Runtime.InteropServices.PosixSignalRegistration.Create(System.Runtime.InteropServices.PosixSignal.SIGTERM, c => { c.Cancel = true; stop.Cancel(); });
            return McpCommandLine.RunAsync(args, Registry, Console.OpenStandardInput(), Console.OpenStandardOutput(), Console.Error, stop.Token).GetAwaiter().GetResult();
        }
        return BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    /// <summary>The tools, with the user's plugins as the app loads them (problems go to stderr: stdout is the MCP stream).</summary>
    private static ToolRegistry Registry(bool plugins)
    {
        var registry = ToolRegistry.Create();
        if (plugins)
            foreach (var problem in registry.LoadPlugins(Preferences.PluginsFolder))
                Console.Error.WriteLine($"A plugin didn't load: {problem}");
        return registry;
    }

    public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App>()
        .UsePlatformDetect()
        .WithInterFont()
        .LogToTrace();
}
