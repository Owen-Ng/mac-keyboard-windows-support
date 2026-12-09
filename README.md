# Mac Keys

Makes an Apple Magic Keyboard behave like it does on a Mac when used with Windows.
A tray app (⌘ icon) remaps shortcuts system-wide; left-click the icon to turn it on or off.

Plan and full key mapping: https://claude.ai/artifact/7GKYQbHhQ1tUDoaAEXpGKp

## Install or update

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\install.ps1
```

Then right-click the tray icon and tick **Start at login** (Windows asks for admin permission once).
Starting at login runs the app with admin rights, so shortcuts also work in admin windows.

## Key points

- The Magic Keyboard's **fn** key is invisible to Windows, so **right ⌘ acts as fn**.
- **F1–F12** do what their icons show; right ⌘ + F-key sends the real F-key.
- Windows-only shortcuts (Win key combos, Alt menus, Ctrl+Esc) are blocked.

## Troubleshooting

Start the app with `--log` to record every key and what was sent to `%APPDATA%\MacKeys\debug.log`.
If the keyboard misbehaves, left-click the tray icon to turn remapping off, or press ⌘⌥Esc for Task Manager.

## Projects

| Project | Purpose |
| --- | --- |
| `src/MacKeys.Core` | Remapping engine (pure logic), settings, startup task definition |
| `src/MacKeys.App` | Tray app: keyboard hook, key injection, brightness, auto-start |
| `src/MacKeys.Probe` | Console tool that logs what a keyboard sends to Windows |
| `tests/MacKeys.Core.Tests` | xUnit tests for the engine (`dotnet test`) |
