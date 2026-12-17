namespace MacKeys.Core;

/// <summary>
/// Turns physical key events from an Apple keyboard into Mac-style behaviour on Windows.
/// Feed it every non-injected key event; it says whether to block the event and what to inject instead.
/// </summary>
/// <remarks>
/// <para>Left Command (LWin), right Command (RWin, acting as fn) and Option (Alt) are never shown to Windows
/// directly: their combos are translated, and Option alone or Command alone does nothing, as on a Mac.</para>
/// <para>Shift and Control pass through, so the remapper tracks which modifiers Windows believes are down and
/// lifts or adds them around each injected shortcut.</para>
/// </remarks>
public sealed class Remapper
{
    [Flags]
    private enum Mods { None = 0, Ctrl = 1, Shift = 2, Alt = 4, Win = 8 }

    private static readonly Mods[] ModOrder = [Mods.Ctrl, Mods.Shift, Mods.Alt, Mods.Win];

    /// <summary>One or more key taps, or a system command.</summary>
    private abstract record Action;

    /// <summary>Tap <c>Key</c> with exactly <c>Mods</c> down. KeepShift adds a held Shift; KeepMods keeps everything held.</summary>
    private sealed record Chord(Mods Mods, ushort Key, bool KeepShift = false, bool KeepMods = false) : Action;

    private sealed record Sequence(Chord[] Chords) : Action;

    private sealed record Run(Command Command) : Action;

    /// <summary>Block the key and send nothing.</summary>
    private static readonly Action Nothing = new Sequence([]);

    // Modifier keys Windows currently believes are down: physical pass-through ones plus any we injected and hold.
    private readonly List<ushort> _osDown = [];
    // Keys whose press we blocked; their release is blocked too.
    private readonly HashSet<ushort> _swallowed = [];
    // Keys we re-sent under an injected Alt (Option + unmapped key); their release is re-sent too.
    private readonly HashSet<ushort> _resent = [];

    // Mouse buttons whose press we blocked, and the button we sent instead.
    private readonly Dictionary<MouseButton, MouseButton> _heldButtons = [];
    // Physical Ctrl keys we lifted for a Control + click (sent as a right-click).
    private readonly List<ushort> _ctrlLifted = [];
    private bool _clickCtrl;    // we injected Ctrl for Command + click
    private bool _clickAlt;     // we injected Alt for Option + click

    private bool _cmd;
    private bool _fn;
    private bool _fnUsed;
    private bool _option;
    private bool _optionAlt;    // we injected Alt for Option + unmapped key
    private bool _switcherAlt;  // we injected Alt for Cmd + Tab
    private bool _hoverCtrl;    // we hold Ctrl while Command is down and the mouse moves (link hover)

    public Decision Process(ushort vk, bool down)
    {
        switch (vk)
        {
            case Vk.LWin:
                return OnCommand(down);
            case Vk.RWin:
                return OnFn(down);
            case Vk.LAlt or Vk.RAlt:
                return OnOption(down);
        }

        if (!down) return OnRelease(vk);

        if (ClassOf(vk) != Mods.None)
        {
            if (_ctrlLifted.Contains(vk)) return Decision.Block();  // key repeat during Control + click
            if (vk == Vk.LCtrl && _hoverCtrl)
            {
                _hoverCtrl = false;  // Windows already has LCtrl down: the real key takes it over
                return Decision.Block();
            }
            if (!_osDown.Contains(vk)) _osDown.Add(vk);
            return Decision.Pass;
        }

        // Shortcuts work as if no Ctrl were held for hovering.
        var lifted = DropHoverCtrl();
        var decision = ProcessKey(vk);
        return lifted.Count == 0 ? decision : new Decision(decision.Suppress, [.. lifted, .. decision.Outputs]);
    }

    private Decision ProcessKey(ushort vk)
    {
        if (_fn) _fnUsed = true;

        if (_cmd && vk == Vk.Tab) return SwitchApp(vk);
        if (_switcherAlt && vk is Vk.Left or Vk.Right) return Swallow(vk, new Chord(Mods.None, vk, KeepMods: true));

        var action =
            _cmd ? CommandAction(vk)
            : _fn ? FnAction(vk)
            : _option ? OptionAction(vk)
            : Held(Mods.Ctrl) ? ControlAction(vk)
            : FunctionRowAction(vk);

        if (action is not null) return Swallow(vk, action);
        if (_option) return ResendUnderAlt(vk);
        return Decision.Pass;
    }

    /// <summary>Feed every non-injected mouse button event; says whether to block it and what to inject.</summary>
    public Decision ProcessMouse(MouseButton button, bool down)
    {
        if (!down)
        {
            if (!_heldButtons.Remove(button, out var sent)) return Decision.Pass;
            var released = new List<Output> { new MouseOut(sent, false) };
            if (_clickAlt)
            {
                _clickAlt = false;
                released.AddRange(ReleaseInjectedAlt());
            }
            if (_clickCtrl)
            {
                _clickCtrl = false;
                _osDown.Remove(Vk.LCtrl);
                released.Add(new KeyOut(Vk.LCtrl, false));
            }
            // Put back the Ctrl keys still held on the keyboard.
            foreach (var vk in _ctrlLifted)
            {
                _osDown.Add(vk);
                released.Add(new KeyOut(vk, true));
            }
            _ctrlLifted.Clear();
            return Decision.Block([.. released]);
        }

        if (button == MouseButton.Left && !_cmd && CtrlPressed) return RightClick();
        if (!_cmd && !_option) return Decision.Pass;

        // Command + click becomes Ctrl + click, Option + click becomes Alt + click (any button).
        var outputs = new List<Output>();
        if (_cmd && !Held(Mods.Ctrl))
        {
            _clickCtrl = true;
            _osDown.Add(Vk.LCtrl);
            outputs.Add(new KeyOut(Vk.LCtrl, true));
        }
        if (_option && !Held(Mods.Alt))
        {
            _clickAlt = true;
            _osDown.Add(Vk.LAlt);
            outputs.Add(new KeyOut(Vk.LAlt, true));
        }
        _heldButtons[button] = button;
        outputs.Add(new MouseOut(button, true));
        return Decision.Block([.. outputs]);
    }

    /// <summary>Control + click: lift Ctrl and send a right-click, as on a Mac.</summary>
    private Decision RightClick()
    {
        var outputs = new List<Output>();
        foreach (var vk in _osDown.Where(m => ClassOf(m) == Mods.Ctrl).ToList())
        {
            _osDown.Remove(vk);
            _ctrlLifted.Add(vk);
            outputs.Add(new KeyOut(vk, false));
        }
        _heldButtons[MouseButton.Left] = MouseButton.Right;
        outputs.Add(new MouseOut(MouseButton.Right, true));
        return Decision.Block([.. outputs]);
    }

    /// <summary>Feed pointer moves; never blocks them.</summary>
    public Decision ProcessMouseMove()
    {
        if (!_cmd || _hoverCtrl || _switcherAlt || _heldButtons.Count > 0 || Held(Mods.Ctrl)) return Decision.Pass;
        _hoverCtrl = true;
        _osDown.Add(Vk.LCtrl);
        return new Decision(false, [new KeyOut(Vk.LCtrl, true)]);
    }

    /// <summary>Feed scroll-wheel turns. Command + wheel becomes Ctrl + wheel, which zooms on Windows.</summary>
    public Decision ProcessWheel(int delta, bool horizontal)
    {
        if (!_cmd || _switcherAlt || Held(Mods.Ctrl)) return Decision.Pass;  // Ctrl is already down (hover)
        return Decision.Block(new KeyOut(Vk.LCtrl, true), new WheelOut(delta, horizontal), new KeyOut(Vk.LCtrl, false));
    }

    private List<Output> DropHoverCtrl()
    {
        if (!_hoverCtrl) return [];
        _hoverCtrl = false;
        _osDown.Remove(Vk.LCtrl);
        return [new KeyOut(Vk.LCtrl, false)];
    }

    /// <summary>Forgets all held keys and returns the releases for anything this remapper injected and still holds.</summary>
    public IReadOnlyList<Output> Reset()
    {
        var outputs = new List<Output>();
        foreach (var sent in _heldButtons.Values) outputs.Add(new MouseOut(sent, false));
        if (_clickCtrl || _hoverCtrl) outputs.Add(new KeyOut(Vk.LCtrl, false));
        foreach (var vk in _resent) outputs.Add(new KeyOut(vk, false));
        if (_optionAlt || _switcherAlt || _clickAlt) outputs.Add(new KeyOut(Vk.LAlt, false));

        _osDown.Clear();
        _swallowed.Clear();
        _resent.Clear();
        _heldButtons.Clear();
        _ctrlLifted.Clear();
        _clickCtrl = _clickAlt = _hoverCtrl = false;
        _cmd = _fn = _fnUsed = _option = _optionAlt = _switcherAlt = false;
        return outputs;
    }

    // ---------- modifier keys ----------

    private Decision OnCommand(bool down)
    {
        _cmd = down;
        if (down) return Decision.Block();
        var outputs = DropHoverCtrl();
        if (_switcherAlt)
        {
            _switcherAlt = false;
            outputs.AddRange(ReleaseInjectedAlt());
        }
        return Decision.Block([.. outputs]);
    }

    private Decision OnFn(bool down)
    {
        if (down)
        {
            if (!_fn) _fnUsed = false;  // a repeat of a held key is not a new press
            _fn = true;
            return Decision.Block();
        }
        _fn = false;
        return _fnUsed ? Decision.Block() : Decision.Block([.. Emit(new Chord(Mods.Win, Vk.Space))]);
    }

    private Decision OnOption(bool down)
    {
        _option = down;
        if (down || !_optionAlt) return Decision.Block();
        _optionAlt = false;
        return Decision.Block([.. ReleaseInjectedAlt()]);
    }

    private IEnumerable<Output> ReleaseInjectedAlt()
    {
        if (_optionAlt || _switcherAlt || _clickAlt) yield break;  // another one still needs it
        _osDown.Remove(Vk.LAlt);
        yield return new KeyOut(Vk.LAlt, false);
    }

    private Decision OnRelease(ushort vk)
    {
        if (_swallowed.Remove(vk)) return Decision.Block();
        if (_ctrlLifted.Remove(vk)) return Decision.Block();  // Windows already has it up
        if (_resent.Remove(vk)) return Decision.Block(new KeyOut(vk, false));
        _osDown.Remove(vk);
        return Decision.Pass;
    }

    // ---------- layers ----------

    private Action CommandAction(ushort vk) => vk switch
    {
        Vk.Q when CtrlPressed => new Run(Command.LockScreen),
        Vk.Q => new Chord(Mods.Alt, Vk.F4),
        Vk.Z when Held(Mods.Shift) => new Chord(Mods.Ctrl, Vk.Y),
        Vk.Space when CtrlPressed => new Chord(Mods.Win, Vk.Period),  // emoji picker
        Vk.Space => new Run(Command.ToggleSearch),
        Vk.F when CtrlPressed => new Chord(Mods.None, Vk.F11),       // full screen
        Vk.F when _option => new Chord(Mods.Ctrl, Vk.H),              // find and replace
        Vk.Y when !Held(Mods.Shift) => new Chord(Mods.Ctrl, Vk.H),    // browser history
        Vk.M when !Held(Mods.Shift) => new Run(Command.MinimizeWindow),
        Vk.H when !Held(Mods.Shift) => new Run(Command.HideApp),
        Vk.D3 when Held(Mods.Shift) => new Chord(Mods.Win, Vk.PrintScreen),
        Vk.D4 when Held(Mods.Shift) => new Chord(Mods.Win | Mods.Shift, Vk.S),
        Vk.D5 when Held(Mods.Shift) => new Run(Command.OpenSnippingTool),
        Vk.Left when _option => new Chord(Mods.Ctrl, Vk.PageUp),      // previous tab
        Vk.Right when _option => new Chord(Mods.Ctrl, Vk.PageDown),   // next tab
        Vk.Escape when _option => new Chord(Mods.Ctrl | Mods.Shift, Vk.Escape),  // Force Quit -> Task Manager
        Vk.Escape => Nothing,
        Vk.Left => new Chord(Mods.None, Vk.Home, KeepShift: true),
        Vk.Right => new Chord(Mods.None, Vk.End, KeepShift: true),
        Vk.Up => new Chord(Mods.Ctrl, Vk.Home, KeepShift: true),
        Vk.Down => new Chord(Mods.Ctrl, Vk.End, KeepShift: true),
        Vk.Backspace => new Sequence([new Chord(Mods.Shift, Vk.Home), new Chord(Mods.None, Vk.Backspace)]),
        Vk.OpenBracket => new Chord(Mods.Alt, Vk.Left),
        Vk.CloseBracket => new Chord(Mods.Alt, Vk.Right),
        _ => new Chord(_option ? Mods.Ctrl | Mods.Alt : Mods.Ctrl, vk, KeepShift: true),
    };

    private static Action? FnAction(ushort vk) => vk switch
    {
        _ when Vk.IsFunctionKey(vk) => new Chord(Mods.None, vk, KeepMods: true),
        Vk.Backspace => new Chord(Mods.None, Vk.Delete, KeepMods: true),
        Vk.Up => new Chord(Mods.None, Vk.PageUp, KeepMods: true),
        Vk.Down => new Chord(Mods.None, Vk.PageDown, KeepMods: true),
        Vk.Left => new Chord(Mods.None, Vk.Home, KeepMods: true),
        Vk.Right => new Chord(Mods.None, Vk.End, KeepMods: true),
        _ => null,
    };

    private static Action? OptionAction(ushort vk) => vk switch
    {
        Vk.Left or Vk.Right or Vk.Up or Vk.Down or Vk.Backspace => new Chord(Mods.Ctrl, vk, KeepShift: true),
        Vk.Tab or Vk.Space or Vk.Escape => new Chord(Mods.None, vk, KeepShift: true),  // no Alt+Tab, Alt+Space, Alt+Esc
        _ => FunctionRowAction(vk),
    };

    private static Action? ControlAction(ushort vk) => vk switch
    {
        Vk.Left or Vk.Right => new Chord(Mods.Ctrl | Mods.Win, vk),
        Vk.Up => new Chord(Mods.Win, Vk.Tab),
        Vk.Escape => Nothing,  // Ctrl+Esc would open Start
        _ => FunctionRowAction(vk),
    };

    private static Action? FunctionRowAction(ushort vk) => (vk - Vk.F1 + 1) switch
    {
        _ when !Vk.IsFunctionKey(vk) => null,
        1 => new Run(Command.BrightnessDown),
        2 => new Run(Command.BrightnessUp),
        3 => new Chord(Mods.Win, Vk.Tab),
        4 => new Run(Command.ToggleSearch),
        5 => new Chord(Mods.Win, Vk.H),
        6 => new Run(Command.ToggleDoNotDisturb),
        7 => new Chord(Mods.None, Vk.MediaPrev, KeepMods: true),
        8 => new Chord(Mods.None, Vk.MediaPlayPause, KeepMods: true),
        9 => new Chord(Mods.None, Vk.MediaNext, KeepMods: true),
        10 => new Chord(Mods.None, Vk.VolumeMute, KeepMods: true),
        11 => new Chord(Mods.None, Vk.VolumeDown, KeepMods: true),
        _ => new Chord(Mods.None, Vk.VolumeUp, KeepMods: true),
    };

    // ---------- output ----------

    private Decision SwitchApp(ushort vk)
    {
        _swallowed.Add(vk);
        var outputs = new List<Output>();
        if (!_switcherAlt)
        {
            _switcherAlt = true;
            if (!_osDown.Contains(Vk.LAlt))
            {
                _osDown.Add(Vk.LAlt);
                outputs.Add(new KeyOut(Vk.LAlt, true));
            }
        }
        outputs.Add(new KeyOut(Vk.Tab, true));
        outputs.Add(new KeyOut(Vk.Tab, false));
        return Decision.Block([.. outputs]);
    }

    private Decision ResendUnderAlt(ushort vk)
    {
        var outputs = new List<Output>();
        if (!_osDown.Contains(Vk.LAlt))
        {
            _osDown.Add(Vk.LAlt);
            outputs.Add(new KeyOut(Vk.LAlt, true));
        }
        _optionAlt = true;
        _resent.Add(vk);
        outputs.Add(new KeyOut(vk, true));
        return Decision.Block([.. outputs]);
    }

    private Decision Swallow(ushort vk, Action action)
    {
        _swallowed.Add(vk);
        return Decision.Block([.. Emit(action)]);
    }

    private IEnumerable<Output> Emit(Action action) => action switch
    {
        Run run => [new CommandOut(run.Command)],
        Sequence seq => seq.Chords.SelectMany(EmitChord).ToList(),
        Chord chord => EmitChord(chord).ToList(),
        _ => throw new ArgumentOutOfRangeException(nameof(action)),
    };

    /// <summary>Taps the chord's key with exactly its modifiers, then restores what Windows had down.</summary>
    private IEnumerable<Output> EmitChord(Chord chord)
    {
        var wanted = chord.Mods;
        if (chord.KeepShift && Held(Mods.Shift)) wanted |= Mods.Shift;

        var released = chord.KeepMods ? [] : _osDown.Where(m => (ClassOf(m) & wanted) == 0).ToList();
        var pressed = ModOrder.Where(cls => (wanted & cls) != 0 && !Held(cls)).Select(LeftKeyOf).ToList();

        foreach (var m in released) yield return new KeyOut(m, false);
        foreach (var m in pressed) yield return new KeyOut(m, true);
        yield return new KeyOut(chord.Key, true);
        yield return new KeyOut(chord.Key, false);
        for (var i = pressed.Count - 1; i >= 0; i--) yield return new KeyOut(pressed[i], false);
        foreach (var m in released) yield return new KeyOut(m, true);
    }

    private bool Held(Mods cls) => _osDown.Any(m => ClassOf(m) == cls);

    // Control held on the keyboard, not the Ctrl we inject for Command + click.
    private bool CtrlPressed => Held(Mods.Ctrl) && !_clickCtrl && !_hoverCtrl;

    private static Mods ClassOf(ushort vk) => vk switch
    {
        Vk.LShift or Vk.RShift => Mods.Shift,
        Vk.LCtrl or Vk.RCtrl => Mods.Ctrl,
        Vk.LAlt or Vk.RAlt => Mods.Alt,
        Vk.LWin or Vk.RWin => Mods.Win,
        _ => Mods.None,
    };

    private static ushort LeftKeyOf(Mods cls) => cls switch
    {
        Mods.Ctrl => Vk.LCtrl,
        Mods.Shift => Vk.LShift,
        Mods.Alt => Vk.LAlt,
        _ => Vk.LWin,
    };
}
