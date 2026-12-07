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

```text
[size=5][b]Delegate Your Character[/b][/size]
Hand control of your hero over to Bannerlord's native battle AI at the press of a button, fight inside your chosen formation with Delegate Command enabled, and optionally speed up the battle.

[size=4][b]Key Features[/b][/size]
[list]
[*][b]Native AI Control Toggle (Default: F10):[/b] Switch between manual control and Bannerlord's native AI anytime during battle. Your character uses the exact same AI rules as your troops and companions (with an option in MCM to maximize your character's native combat AI intelligence to Challenging/1.0), while the standard camera continues following you.
[*][b]Automatic Delegate Command:[/b] Activating AI control automatically enables Delegate Command for your controllable formations so the whole army coordinates naturally. Configurable in MCM to automatically turn off Delegate Command when you retake control.
[*][b]Smart Formation Assignment (MCM):[/b]
  [list]
  [*][b]Manual Player Formation:[/b] Choose Infantry, Ranged, Cavalry, Horse Archer, Skirmisher, Heavy Infantry, Light Cavalry, Heavy Cavalry, or None (Auto from Equipment).
  [*][b]Use Manual Formation Only as Fallback:[/b] When checked, follows your pre-battle Order of Battle assignment (captain or member) first, and uses the manual setting (or equipment inspection if None) in battles without pre-battle deployment (hideouts, ambushes, small skirmishes).
  [/list]
[*][b]Battle Speed Hotkey & Slider (Default: F11, 3.0x):[/b] Toggle accelerated battle time (1.5x to 10.0x) while your AI fights. Optionally resets back to 1.0x automatically when you retake manual control.
[/list]

[size=4][b]Requirements[/b][/size]
[list]
[*]Harmony
[*]ButterLib
[*]UIExtenderEx
[*]Mod Configuration Menu v5 (MCM)
[/list]
```
