using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Security.Principal;
using MacKeys.Core;
using Microsoft.Win32;

namespace MacKeys.App;

/// <summary>Tray icon and menu; owns the hook and the remapper.</summary>
internal sealed class TrayApp : ApplicationContext
{
    private static readonly string SettingsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MacKeys", "settings.json");

    private readonly Remapper _remapper = new();
    private readonly Settings _settings = Settings.Load(SettingsPath);
    private readonly bool _isAdmin = new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator);
    private readonly KeyboardHook _hook;
    private readonly MouseHook _mouseHook;
    private readonly NotifyIcon _tray;
    private readonly ToolStripMenuItem _enabledItem;
    private readonly ToolStripMenuItem _startupItem;
    private readonly Icon _onIcon = DrawIcon(Color.White);
    private readonly Icon _offIcon = DrawIcon(Color.Gray);

    public TrayApp()
    {
        _enabledItem = new ToolStripMenuItem("Enabled", null, (_, _) => SetEnabled(!_settings.Enabled));
        _startupItem = new ToolStripMenuItem("Start with Windows", null, (_, _) => ToggleStartup());

        var menu = new ContextMenuStrip();
        menu.Items.Add(_enabledItem);
        menu.Items.Add(_startupItem);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Quit", null, (_, _) => ExitThread());
        menu.Opening += (_, _) => _startupItem.Checked = StartupTaskManager.IsInstalled();

        _tray = new NotifyIcon { ContextMenuStrip = menu, Visible = true };
        _tray.MouseClick += (_, e) => { if (e.Button == MouseButtons.Left) SetEnabled(!_settings.Enabled); };

        _hook = new KeyboardHook(OnKey);
        _mouseHook = new MouseHook(OnMouseButton, OnMouseMove, OnWheel);

        // Locking the PC can swallow key releases; start clean afterwards so no modifier stays "held".
        SystemEvents.SessionSwitch += OnSessionSwitch;

        UpdateTray();
        ShowWelcomeOnce();
    }

    private void ShowWelcomeOnce()
    {
        if (_settings.WelcomeShown) return;
        _tray.ShowBalloonTip(10000, "Mac Keys is on",
            "Your keyboard now works like a Mac. Look for the \u2318 icon near the clock (it may be under the ^ arrow). "
            + "Right-click it and choose \"Start with Windows\" so it is always on.", ToolTipIcon.Info);
        _settings.WelcomeShown = true;
        _settings.Save(SettingsPath);
    }

    private bool OnKey(ushort vk, bool down)
    {
        if (!_settings.Enabled) return false;

        var decision = _remapper.Process(vk, down);
        if (DebugLog.Enabled) DebugLog.Write($"{(down ? "down" : "up  ")} {Vk.Name(vk),-10} -> {decision}");
        Perform(decision.Outputs);
        return decision.Suppress;
    }

    private bool OnMouseButton(MouseButton button, bool down)
    {
        if (!_settings.Enabled) return false;

        var decision = _remapper.ProcessMouse(button, down);
        if (DebugLog.Enabled && decision.Suppress) DebugLog.Write($"{(down ? "down" : "up  ")} {button}Button -> {decision}");
        Perform(decision.Outputs);
        return decision.Suppress;
    }

    private void OnMouseMove()
    {
        if (!_settings.Enabled) return;
        var decision = _remapper.ProcessMouseMove();
        if (DebugLog.Enabled && decision.Outputs.Count > 0) DebugLog.Write($"move       -> {decision}");
        Perform(decision.Outputs);
    }

    private bool OnWheel(int delta, bool horizontal)
    {
        if (!_settings.Enabled) return false;
        var decision = _remapper.ProcessWheel(delta, horizontal);
        if (DebugLog.Enabled && decision.Suppress) DebugLog.Write($"wheel {delta,5} -> {decision}");
        Perform(decision.Outputs);
        return decision.Suppress;
    }

    private static void Perform(IReadOnlyList<Output> outputs)
    {
        if (outputs.Count == 0) return;
        InputSender.Send(outputs);
        foreach (var c in outputs.OfType<CommandOut>()) SystemCommands.Run(c.Command);
    }

    private void SetEnabled(bool enabled)
    {
        Perform(_remapper.Reset());
        _settings.Enabled = enabled;
        _settings.Save(SettingsPath);
        UpdateTray();
    }

    private void ToggleStartup()
    {
        var ok = StartupTaskManager.IsInstalled()
            ? StartupTaskManager.Uninstall()
            : StartupTaskManager.Install(Environment.ProcessPath!);
        if (!ok)
            _tray.ShowBalloonTip(4000, "Mac Keys", "Nothing changed: Windows needs you to click Yes to allow it.", ToolTipIcon.Warning);
    }

    private void OnSessionSwitch(object? sender, SessionSwitchEventArgs e) => Perform(_remapper.Reset());

    private void UpdateTray()
    {
        _enabledItem.Checked = _settings.Enabled;
        _tray.Icon = _settings.Enabled ? _onIcon : _offIcon;
        var state = _settings.Enabled ? "on" : "off";
        // Without admin rights Windows blocks injected keys in admin windows such as Task Manager.
        _tray.Text = _isAdmin ? $"Mac Keys: {state}" : $"Mac Keys: {state} (not in admin windows)";
    }

    protected override void ExitThreadCore()
    {
        Perform(_remapper.Reset());
        SystemEvents.SessionSwitch -= OnSessionSwitch;
        _hook.Dispose();
        _mouseHook.Dispose();
        _tray.Visible = false;
        _tray.Dispose();
        base.ExitThreadCore();
    }

    /// <summary>A ⌘ glyph on a dark rounded square.</summary>
    private static Icon DrawIcon(Color glyph)
    {
        using var bmp = new Bitmap(32, 32);
        using (var g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            using var bg = new SolidBrush(Color.FromArgb(40, 40, 40));
            using var path = new GraphicsPath();
            path.AddArc(0, 0, 12, 12, 180, 90);
            path.AddArc(19, 0, 12, 12, 270, 90);
            path.AddArc(19, 19, 12, 12, 0, 90);
            path.AddArc(0, 19, 12, 12, 90, 90);
            path.CloseFigure();
            g.FillPath(bg, path);
            using var font = new Font("Segoe UI Symbol", 17, FontStyle.Regular, GraphicsUnit.Pixel);
            using var fg = new SolidBrush(glyph);
            using var center = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString("⌘", font, fg, new RectangleF(0, 1, 32, 32), center);
        }
        return Icon.FromHandle(bmp.GetHicon());
    }
}
