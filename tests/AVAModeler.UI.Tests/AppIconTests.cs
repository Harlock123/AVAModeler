using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using AVAModeler.Modeler.UI;

namespace AVAModeler.UI.Tests;

/// <summary>The app's icon: on every window, in the program, and the Linux desktop entry (install-desktop).</summary>
public class AppIconTests
{
    [AvaloniaFact]
    public void EveryWindow_WearsTheIcon()
    {
        // App.axaml's style gives every window the icon once it is shown (styles apply then): the main one, the
        // editors and a plain dialog.
        var w = new MainWindow([], new Preferences(), loadPlugins: false);
        Window[] windows =
        [
            w, new Window(), new SurfaceEditor(w.Session), new PreferencesWindow(w.Session, () => { }),
            new PrintWindow(w.Session), new PhotoMatchWindow(w.Session),
        ];
        foreach (var window in windows)
        {
            window.Show();
            Assert.True(window.Icon is not null, $"{window.GetType().Name} has no icon");
        }
        foreach (var window in windows) window.Close();
    }

    [Fact]
    public void TheProgram_CarriesThePictureForTheDesktopEntry()
    {
        using var png = typeof(DesktopEntry).Assembly.GetManifestResourceStream("AppIcon.png");
        Assert.NotNull(png);
        var header = new byte[8];
        png.ReadExactly(header);
        Assert.Equal(new byte[] { 0x89, (byte)'P', (byte)'N', (byte)'G', 0x0D, 0x0A, 0x1A, 0x0A }, header);
    }

    [Fact]
    public void TheEntry_RunsTheProgram_WithItsIcon_OpensObjects_AndMatchesItsWindow()
    {
        var lines = DesktopEntry.Text("/opt/AVAModeler/AVAModeler", "/home/me/.local/share/icons/hicolor/512x512/apps/avamodeler.png").Split('\n');
        Assert.Equal("[Desktop Entry]", lines[0]);
        Assert.Contains("Name=AVA Modeler", lines);
        Assert.Contains("Exec=\"/opt/AVAModeler/AVAModeler\" %F", lines);
        Assert.Contains("TryExec=/opt/AVAModeler/AVAModeler", lines);
        Assert.Contains("Icon=/home/me/.local/share/icons/hicolor/512x512/apps/avamodeler.png", lines);
        Assert.Contains("Categories=Graphics;3DGraphics;", lines);
        Assert.Contains("MimeType=image/x-lwo;model/obj;model/gltf-binary;model/gltf+json;model/stl;model/3mf;", lines);
        Assert.Contains("StartupWMClass=AVAModeler", lines);
    }

    [Theory]
    [InlineData("/opt/My Apps/AVAModeler", "\"/opt/My Apps/AVAModeler\"")]
    [InlineData("/opt/a\"b/AVAModeler", "\"/opt/a\\\\\"b/AVAModeler\"")]
    [InlineData("/opt/$HOME/AVAModeler", "\"/opt/\\\\$HOME/AVAModeler\"")]
    [InlineData("/opt/100%/AVAModeler", "\"/opt/100%%/AVAModeler\"")]
    public void Exec_QuotesThePath_AsTheSpecSays(string path, string expected) =>
        Assert.Equal(expected, DesktopEntry.Quote(path));

    [Fact]
    public void Install_WritesTheEntryAndIcon_AndUninstallTakesThemAway()
    {
        var home = Directory.CreateTempSubdirectory();
        try
        {
            var written = DesktopEntry.Install(home.FullName, "/opt/AVAModeler/AVAModeler", [1, 2, 3]);
            Assert.Equal([Path.Combine(home.FullName, "applications", "avamodeler.desktop"),
                          Path.Combine(home.FullName, "icons", "hicolor", "512x512", "apps", "avamodeler.png")], written);
            Assert.Contains("Icon=" + written[1], File.ReadAllText(written[0]));
            DesktopEntry.Install(home.FullName, "/elsewhere/AVAModeler", [4]);       // after moving: replaced
            Assert.Contains("TryExec=/elsewhere/AVAModeler", File.ReadAllText(written[0]));
            Assert.Equal(written, DesktopEntry.Uninstall(home.FullName));
            Assert.Empty(DesktopEntry.Uninstall(home.FullName));
        }
        finally { home.Delete(recursive: true); }
    }

    [Fact]
    public void TheCommands_AreRecognised_AndTheDataFolderIsXdgs()
    {
        Assert.True(DesktopEntry.IsCommand(["install-desktop"]));
        Assert.True(DesktopEntry.IsCommand(["UNINSTALL-DESKTOP"]));
        Assert.False(DesktopEntry.IsCommand(["--mcp"]));
        Assert.False(DesktopEntry.IsCommand(["ship.lwo"]));
        Assert.False(DesktopEntry.IsCommand([]));
        Assert.Equal("/data", DesktopEntry.DataHome("/data", "/home/me"));
        Assert.Equal(Path.Combine("/home/me", ".local", "share"), DesktopEntry.DataHome(null, "/home/me"));
        Assert.Equal(Path.Combine("/home/me", ".local", "share"), DesktopEntry.DataHome("relative", "/home/me"));
    }
}
