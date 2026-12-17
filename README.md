# Mac Keys: use a Mac keyboard on Windows like on a Mac

**Make your Apple Magic Keyboard (or any Mac keyboard) work on Windows exactly like on a MacBook.**
⌘ Command + C copies, ⌘ + V pastes, ⌘ + Tab switches apps, ⌘ + Space opens search, the F-keys change
volume and brightness, and the fn key switches language. Free, open source, no setup knowledge needed.

> Searching for *"Mac keyboard on Windows"*, *"Magic Keyboard Command key not working on Windows"*,
> *"Cmd+C doesn't copy on Windows"* or *"fn key not working Magic Keyboard Windows"*? This app fixes that.

Website: **[owen-ng.github.io/mac-keyboard-windows-support](https://owen-ng.github.io/mac-keyboard-windows-support/)**

---

## Install it (4 easy steps)

You do not need to know anything about computers. Just follow the steps.

**Step 1. Download it.**
Click here: **[⬇ Download MacKeys.exe](https://github.com/Owen-Ng/mac-keyboard-windows-support/releases/latest/download/MacKeys.exe)**

> If your browser says *"MacKeys.exe isn't commonly downloaded"*, click the **⋯** (three dots) next to it,
> then **Keep**, then **Keep anyway**.

**Step 2. Open it.**
Open your **Downloads** folder and **double-click `MacKeys.exe`**.

**Step 3. Say yes to Windows.**
A blue box may say **"Windows protected your PC"**. Click **More info**, then click **Run anyway**.

> Windows shows this for any new app that hasn't paid for a security certificate. The app is safe:
> it has no internet access, collects nothing, and all of its code is on this page.

**Step 4. Make it start by itself.**
A small **⌘** icon appears at the bottom-right of the screen, next to the clock.
(Don't see it? Click the little **^** arrow next to the clock. It's in there.)

1. **Right-click** the ⌘ icon.
2. Click **Start with Windows**.
3. Windows asks *"Do you want to allow this app to make changes?"*. Click **Yes**.

**🎉 Done!** Your keyboard now works like a Mac, and it will turn on by itself every time your computer starts.

---

## Turn it off or on

**Click the ⌘ icon once.**
- White ⌘ = on (Mac keys)
- Grey ⌘ = off (normal Windows keys)

## Remove it completely

1. Right-click the ⌘ icon and click **Start with Windows** to untick it. Click **Yes**.
2. Right-click the ⌘ icon again and click **Quit**.
3. Delete the folder `%LOCALAPPDATA%\Programs\MacKeys` (paste that into the File Explorer address bar and press Enter).

---

## What your keys do

| Press this | What happens (same as a Mac) |
| --- | --- |
| ⌘ C / ⌘ V / ⌘ X | Copy / paste / cut |
| ⌘ Z / ⌘ ⇧ Z | Undo / redo |
| ⌘ A, ⌘ S, ⌘ F, ⌘ T, ⌘ W, ⌘ N, ⌘ R | Select all, save, find, new tab, close tab, new window, refresh |
| ⌘ Q | Quit the app |
| ⌘ Tab (⌘ ⇧ Tab) | Switch apps (backwards) |
| ⌘ Space | Open search (press again to close) |
| ⌘ ← / → | Start / end of the line |
| ⌘ ↑ / ↓ | Top / bottom of the page |
| ⌥ ← / → | Jump one word |
| ⌘ ⌫ / ⌥ ⌫ | Delete the whole line before the cursor / one word |
| ⌘ { / ⌘ } | Back / forward (browser, VS Code) |
| ⌥ ⌘ ← / → | Previous / next tab |
| ⌘ + click | Open link in a new tab, select several files |
| ⌘ + scroll | Zoom in / out |
| ⌥ + click | Alt + click (add a cursor in VS Code) |
| ⌘ ⌥ + any other key | Ctrl + Alt + that key |
| ⌘ held over a link | Hand pointer, like on a Mac |
| ⌃ + click | Right-click |
| ⌘ ⇧ 3 / ⌘ ⇧ 4 / ⌘ ⇧ 5 | Screenshot: whole screen / area / Snipping Tool |
| ⌃ ⌘ Space | Emoji picker |
| ⌃ ⌘ Q | Lock the computer |
| ⌃ ⌘ F | Full screen |
| ⌘ M / ⌘ H | Minimize window / hide app |
| ⌘ ⌥ Esc | Task Manager (Force Quit) |
| ⌃ ← / → / ↑ | Switch desktop / see all windows |
| F1–F12 | Brightness, search, dictation, music, volume (the icons on the keys) |
| **Right ⌘** tapped | Switch language (this is your fn key, see below) |
| Right ⌘ + F1–F12 | The real F1–F12 keys |

Windows-only shortcuts that would get in the way (the Windows key, the Alt menu, Ctrl+Esc) are switched off.

---

## Common questions

### How do I use a Mac keyboard on Windows?
Install Mac Keys (above). Windows treats the Mac ⌘ Command key as the Windows key and ⌥ Option as Alt,
so Mac shortcuts do the wrong thing. Mac Keys changes them back to what they do on a Mac.

### Why doesn't ⌘ Command + C copy on Windows with my Magic Keyboard?
Because Windows sees ⌘ as the Windows key, so ⌘ + C is "Windows key + C". Mac Keys turns ⌘ + C into
Ctrl + C, which is copy on Windows. The same goes for every other ⌘ shortcut.

### Why doesn't the fn key work on Windows?
The Magic Keyboard's fn key sends nothing at all to Windows over Bluetooth, so no app can read it.
Mac Keys uses the **right ⌘ key as fn** instead: tap it to switch language, or hold it with F1–F12 to get the real F-keys.

### How do I switch keyboard language like on a Mac?
Tap the **right ⌘** key. First add a second language in **Settings → Time & language → Language & region**,
otherwise there's nothing to switch to.

### Why do F1–F12 change volume and brightness instead of being F-keys?
That's what they do on a Mac. Hold **right ⌘** while pressing them to get F1–F12 (for example right ⌘ + F5 to refresh).
Brightness works on laptop screens and on monitors that support DDC/CI.

### Does it work with Boot Camp, a USB Magic Keyboard, or other Apple keyboards?
It was built and tested with an Apple Magic Keyboard over Bluetooth on Windows 11. Other Apple keyboards and
USB use the same keys and should work. Please [open an issue](https://github.com/Owen-Ng/mac-keyboard-windows-support/issues) if something doesn't.

### Does it change my other keyboard too?
Yes. Windows doesn't tell apps which keyboard a key came from, so Mac Keys applies to every keyboard on the PC.
Click the ⌘ icon to turn it off when someone uses a Windows keyboard.

### Is it safe?
Yes. It runs only on your PC, never connects to the internet, and saves just two small settings
(on or off, and whether you've seen the welcome message).
The full source code is in this repository.

### How is this different from PowerToys, AutoHotkey or SharpKeys?
Those are general tools: you'd set up every Mac shortcut yourself, and things like holding ⌘ for ⌘ + Tab,
⌘ + click, or the F-key icons need scripting. Mac Keys does all of it out of the box with one download.

---

## For developers

Built with C# and .NET 10. It uses a low-level keyboard and mouse hook plus `SendInput`.

```powershell
dotnet test                                                   # 134 unit tests for the remapping engine
powershell -ExecutionPolicy Bypass -File .\scripts\install.ps1  # build and install locally
```

| Project | Purpose |
| --- | --- |
| `src/MacKeys.Core` | Remapping engine (pure logic, fully unit-tested), settings, startup task |
| `src/MacKeys.App` | Tray app: keyboard and mouse hooks, key injection, brightness, start with Windows |
| `src/MacKeys.Probe` | Console tool that logs exactly what a keyboard sends to Windows |
| `tests/MacKeys.Core.Tests` | xUnit tests |

**Releasing:** merge to `main`, then push a version tag. GitHub Actions runs the tests, builds `MacKeys.exe` and publishes the release, which the website's Download button picks up.

```powershell
git switch main; git pull
git tag v1.1.0
git push origin v1.1.0
```

**Troubleshooting:** run `MacKeys.exe --log` to record every key and what was sent to `%APPDATA%\MacKeys\debug.log`.
If the keyboard misbehaves, click the ⌘ icon to turn it off, or press ⌘ ⌥ Esc to open Task Manager.

## License

[MIT](LICENSE): free to use, change and share.

## Plan only used by deevlopers
https://claude.ai/artifact/7GKYQbHhQ1tUDoaAEXpGKp#7f68773f-77ba