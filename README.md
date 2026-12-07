# Delegate Your Character

A Mount & Blade II: Bannerlord mod (built for **v1.5.7 / War Sails v1.3.7**) that lets you hand over control of your player character to Bannerlord's **native battle AI**, automatically delegating command of your formations and optionally accelerating battle time.

## Features
- **Native AI Takeover**: Toggle AI control for your main character at any point during combat using a configurable hotkey (default: `F10`). No custom combat AI is invented — your hero fights using the exact same native AI behavior as your party troops and companions, with an optional MCM toggle (`Maximize Player AI Intelligence`, enabled by default) that boosts your character's native combat AI level and difficulty modifier to the maximum (1.0 / Challenging) while delegated.
- **Automatic Delegate Command**: When AI control is activated, Delegate Command (`OrderType.AIControlOn`) is enabled across all controllable formations in your player team so your character acts seamlessly within a formation. Optionally restores manual formation control when you retake your character (configurable in MCM, enabled by default).
- **Flexible Formation Assignment (MCM v5)**:
  - **Manual Player Formation** (Primary setting by default): Choose `None (Auto from Equipment)`, `Infantry`, `Ranged`, `Cavalry`, `Horse Archer`, `Skirmisher`, `Heavy Infantry`, `Light Cavalry`, or `Heavy Cavalry`.
  - **Use Manual Formation Only as Fallback** (Checkbox):
    - When **unchecked**: Always uses your Manual Player Formation (or inspects your equipped gear if set to `None`).
    - When **checked**: Follows your pre-battle Order of Battle assignment (as Captain or formation member) first. In battles without pre-battle deployment (ambushes, hideouts, small skirmishes), falls back to your Manual Player Formation — and if that is set to `None`, inspects your character's current mount & weapons (`Horse Archer`, `Cavalry`, `Ranged`, or `Infantry`).
- **Battle Speed Controller**:
  - Configurable hotkey (default: `F11`) to toggle battle fast-forward while alive.
  - Configurable speed multiplier slider in MCM (`1.5x` – `10.0x`, default `3.0x`).
  - Option to automatically reset speed to `1.0x` when retaking manual control (enabled by default).
- **Normal Camera**: Keeps the standard game camera following your character while the AI fights.

## Requirements
Install and place these above **Delegate Your Character** in your load order:
1. [Harmony](https://www.nexusmods.com/mountandblade2bannerlord/mods/2006) (`Bannerlord.Harmony`)
2. [ButterLib](https://www.nexusmods.com/mountandblade2bannerlord/mods/2018) (`Bannerlord.ButterLib`)
3. [UIExtenderEx](https://www.nexusmods.com/mountandblade2bannerlord/mods/2102) (`Bannerlord.UIExtenderEx`)
4. [Mod Configuration Menu v5](https://www.nexusmods.com/mountandblade2bannerlord/mods/612) (`Bannerlord.MBOptionScreen`)

## Installation (Vortex / Manual)
- **Vortex**: Drag and drop `release\DelegateYourCharacter-v1.0.2.zip` into Vortex's Mods drop zone, install, and enable.
- **Manual**: Extract `Modules\DelegateYourCharacter` from `DelegateYourCharacter-v1.0.2.zip` into your `<Bannerlord>\Modules\` folder.

## Building from Source
Run from PowerShell:
```powershell
.\build-release.ps1
```
This compiles `DelegateYourCharacter.csproj` in `Release` and regenerates `release\DelegateYourCharacter-v1.0.2.zip`.

---

## Nexus Mods Description (Copy-Paste Ready)

### Short Summary ("About this mod")
```text
This mod lets Bannerlord's native AI control your character in battle — fighting inside a formation just like the rest of your party.
```

### Full Description (BBCode)
```bbcode
As the name suggests, this mod lets you hand over control of your character to the game's AI during battles. My intention is [b]NOT[/b] to create a new AI or reinvent the wheel — your character simply uses the exact same native AI rules as the rest of your party and companions, while the standard camera keeps following you.

When you press the hotkey (default [b]F10[/b]), [b]Delegate Command[/b] is automatically enabled for [b]ALL[/b] your controllable formations, and your character joins one of them to fight naturally alongside your troops. Press it again anytime to take manual control back.

In the MCM menu, you can configure:
[list]
[*][b]Manual Player Formation[/b] — set your character's role directly (Infantry, Ranged, Cavalry, Horse Archer, etc.);
[*][b]Use Manual Formation Only as Fallback[/b] — if checked, follows your pre-battle Order of Battle assignment (captain or member) first, and [b]ONLY[/b] falls back to your manual choice in battles without deployment (like hideouts or ambushes);
[*][color=#00ffff][b]Auto Equipment Detection[/b][/color] — if you leave the manual formation on [b]None[/b], the mod checks your equipped mount, weapons and ammo to pick the role that makes the most sense;
[*][b]Maximize Player AI Intelligence[/b] — sets your character's native combat AI level to the maximum possible (Challenging / 1.0) regardless of your campaign difficulty — affects [b]ONLY[/b] your character;
[*][b]Battle Speed Hotkey & Slider[/b] — press [b]F11[/b] (configurable) to speed up battles from [b]1.5x to 10.0x[/b] while the AI fights;
[*][b]Auto Reset on Return[/b] — [color=#00ffff]OPTIONAL[/color] toggles to turn off Delegate Command and reset battle speed to 1.0x when you retake control.
[/list]

[color=#ff0000][b]Requirements[/b][/color] (must be loaded above this mod):
[list]
[*][url=https://www.nexusmods.com/mountandblade2bannerlord/mods/2006]Harmony[/url];
[*][url=https://www.nexusmods.com/mountandblade2bannerlord/mods/2018]ButterLib[/url];
[*][url=https://www.nexusmods.com/mountandblade2bannerlord/mods/2102]UIExtenderEx[/url];
[*][url=https://www.nexusmods.com/mountandblade2bannerlord/mods/612]Mod Configuration Menu v5 (MCM)[/url].
[/list]

Instructions:
[list=1]
[*]Install the requirements above if you haven't already;
[*]Install this mod with [b]Vortex[/b] (or extract [b]Modules\DelegateYourCharacter[/b] into your Bannerlord folder) and place it below MCM in your load order.
[/list]

Built and tested for [b]Bannerlord v1.5.7 / War Sails v1.3.7[/b]. And have a good game!
```
