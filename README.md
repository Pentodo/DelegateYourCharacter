# Delegate Your Character

A Mount & Blade II: Bannerlord mod (built for **v1.5.7 / War Sails v1.3.7**) that lets you hand over control of your player character to Bannerlord's **native battle AI**, automatically delegating command of your formations and optionally accelerating battle time.

## Features
- **Native AI Takeover**: Toggle AI control for your main character at any point during combat using a configurable hotkey (default: `F10`). No custom combat AI is invented — your hero fights using the exact same native AI behavior as your party troops and companions, with an optional MCM toggle (`Maximize Player AI Intelligence`, enabled by default) that boosts your character's native combat AI level and difficulty modifier to the maximum (1.0 / Challenging) while delegated.
- **Automatic Delegate Command**: When AI control is activated, Delegate Command (`OrderType.AIControlOn`) is enabled across all controllable formations in your player team so your character acts seamlessly within a formation. By default, Delegate Command stays active when you retake manual control so troops don't stand still (can optionally be set to turn off in MCM).
- **Flexible Formation Assignment (MCM v5)**:
  - **Manual Player Formation** (Primary setting by default): Choose `None (Auto from Equipment)`, `Infantry`, `Ranged`, `Cavalry`, `Horse Archer`, `Skirmisher`, `Heavy Infantry`, `Light Cavalry`, or `Heavy Cavalry`.
  - **Use Manual Formation Only as Fallback** (Checkbox):
    - When **unchecked**: Always uses your Manual Player Formation (or inspects your equipped gear if set to `None`).
    - When **checked**: Follows your pre-battle Order of Battle assignment (as Captain or formation member) first. In battles without pre-battle deployment (ambushes, hideouts, small skirmishes), falls back to your Manual Player Formation — and if that is set to `None`, inspects your character's current mount & weapons (`Horse Archer`, `Cavalry`, `Ranged`, or `Infantry`).
- **Battle Speed Controller**:
  - Configurable hotkey (default: `F11`) to toggle battle fast-forward while alive.
  - Configurable speed multiplier slider in MCM (`1.5x` – `10.0x`, default `3.0x`).
  - Option to automatically reset speed to `1.0x` when retaking manual control (enabled by default).
- **Tournaments, Hideouts & Castle Keeps**: Works in field battles, sieges, naval battles, bandit hideouts, Lord's Hall assaults, and tournaments/arena fights. In tournaments and duels (where there are no formations), your character fights freely using their current equipment.
- **Active Enemy Safety Check**: Blocks AI delegation and battle speed when there are no active enemies in the scene, and automatically turns both off once the last enemy falls (configurable via `Require Active Enemies` in MCM, enabled by default). Also includes an optional `Auto-Resume Next Tournament Round` setting (off by default) if you want AI delegation/speed to resume automatically in the next tournament round.

## Requirements
Install and place these above **Delegate Your Character** in your load order:
1. [Harmony](https://www.nexusmods.com/mountandblade2bannerlord/mods/2006) (`Bannerlord.Harmony`)
2. [ButterLib](https://www.nexusmods.com/mountandblade2bannerlord/mods/2018) (`Bannerlord.ButterLib`)
3. [UIExtenderEx](https://www.nexusmods.com/mountandblade2bannerlord/mods/2102) (`Bannerlord.UIExtenderEx`)
4. [Mod Configuration Menu v5](https://www.nexusmods.com/mountandblade2bannerlord/mods/612) (`Bannerlord.MBOptionScreen`)

## Installation (Vortex / Manual)
- **Vortex**: Drag and drop `release\DelegateYourCharacter-v1.1.0.zip` into Vortex's Mods drop zone, install, and enable.
- **Manual**: Extract `Modules\DelegateYourCharacter` from `DelegateYourCharacter-v1.1.0.zip` into your `<Bannerlord>\Modules\` folder.

## Building from Source
Run from PowerShell:
```powershell
.\build-release.ps1
```
This compiles `DelegateYourCharacter.csproj` in `Release` and regenerates `release\DelegateYourCharacter-v1.1.0.zip`.

---

## Nexus Mods Description (Copy-Paste Ready)

### Short Description
```text
This mod lets the native AI fight with your character inside your party's formations.
```

### Full Description (BBCode)
```bbcode
Press [b]F10[/b] during any battle, hideout raid, keep assault or tournament to hand control of your character over to Bannerlord's native AI. No custom combat scripts are added — your character behaves under the exact same rules as your companions and troops, while the normal camera stays on you.

Activating it also turns on [b]Delegate Command[/b] for your formations so your character moves and fights inside one of them instead of wandering alone. Since you're just watching, you can also press [b]F11[/b] to fast-forward the battle (3.0x by default), and take manual control back whenever you want.

How your formation is chosen (configurable in MCM):
[list]
[*]By default, if you pick a role in [b]Manual Player Formation[/b] (Infantry, Ranged, Cavalry, Horse Archer, etc.), that role is used directly;
[*]If [b]Manual Player Formation[/b] is left on [b]None[/b] — or if you check [b]Use Manual Formation Only as Fallback[/b] — it follows your character's assigned/current regular formation (captain or member) first;
[*]If your character is not in any regular formation (for example, in the commander slot or in battles that skip deployment like hideouts and ambushes), it falls back to your manual choice, or inspects your equipped mount, weapons and ammo if left on [b]None[/b].
[/list]

Other MCM settings:
[list]
[*]Custom hotkeys for both AI control and battle speed;
[*]Battle speed multiplier slider ([b]1.5x to 10.0x[/b]);
[*][b]Maximize Player AI Intelligence[/b] (enabled by default) — forces your character's combat AI to the game's maximum level regardless of campaign difficulty, without changing enemy or troop AI;
[*]By default, Delegate Command stays enabled when you take control back so your troops keep fighting (optional toggle in MCM to disable it on return, plus auto battle-speed reset);
[*][b]Require Active Enemies[/b] (enabled by default) — prevents enabling AI control or battle speed when no enemies are in the scene, and turns both off once the last enemy is defeated;
[*][b]Auto-Resume Next Tournament Round[/b] (off by default) — optionally re-enables AI control and/or battle speed automatically at the start of each new tournament round.
[/list]

Requirements:
[list]
[*][url=https://www.nexusmods.com/mountandblade2bannerlord/mods/2006]Harmony[/url];
[*][url=https://www.nexusmods.com/mountandblade2bannerlord/mods/2018]ButterLib[/url];
[*][url=https://www.nexusmods.com/mountandblade2bannerlord/mods/2102]UIExtenderEx[/url];
[*][url=https://www.nexusmods.com/mountandblade2bannerlord/mods/612]Mod Configuration Menu v5 (MCM)[/url].
[/list]

Installation:
[list=1]
[*]Install the required mods above;
[*]Install via Vortex (or extract [b]Modules\DelegateYourCharacter[/b] into your Bannerlord folder) and load it below MCM.
[/list]
```
