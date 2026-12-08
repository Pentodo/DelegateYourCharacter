# Delegate Your Character

A Mount & Blade II: Bannerlord mod (built for **v1.5.7 / War Sails v1.3.7**) that lets you hand over control of your player character to Bannerlord's **native battle AI**, automatically delegating command of your formations and optionally accelerating battle time.

## Features
- **Native AI Takeover**: Toggle AI control for your main character at any point during combat using a configurable hotkey (default: `F10`). No custom combat AI is invented — your hero fights using the exact same native AI behavior as your party troops and companions, with an optional MCM toggle (`Maximize Player AI Intelligence`, enabled by default) that boosts your character's native combat AI level and difficulty modifier to the maximum (1.0 / Challenging) while delegated.
- **Automatic Delegate Command**: When AI control is activated, Delegate Command (`OrderType.AIControlOn`) is enabled across all controllable formations in your player team so your character acts seamlessly within a formation. By default, Delegate Command stays active when you retake manual control so troops don't stand still (can optionally be set to turn off in MCM).
- **Flexible Formation Assignment (MCM v5)**:
  - **Manual Player Formation** (Primary setting by default): Choose `None (Auto from Equipment)`, `Infantry`, `Ranged`, `Cavalry`, `Horse Archer`, `Skirmisher`, `Heavy Infantry`, `Light Cavalry`, or `Heavy Cavalry`.
  - **Use Manual Formation Only as Fallback** (Checkbox):
    - When **unchecked**: If you select a specific class in `Manual Player Formation`, it overrides your formation with that class. If left on `None`, it follows your character's assigned/current regular formation first and only inspects equipment if your character is not in any regular formation.
    - When **checked**: Follows your pre-battle Order of Battle assignment (as Captain or formation member) or current regular formation first. If your character is not in any regular formation (such as commander slot, ambushes, hideouts, or small skirmishes), falls back to your Manual Player Formation — and if that is set to `None`, inspects your character's current mount & weapons (`Horse Archer`, `Cavalry`, `Ranged`, or `Infantry`).
- **Battle Speed Controller**:
  - Configurable hotkey (default: `F12`) to toggle battle fast-forward while alive.
  - Configurable speed multiplier slider in MCM (`1.5x` – `10.0x`, default `3.0x`).
  - Automatically turns on when activating `Delegate Character` by default (`Enable Battle Speed On Delegate`, enabled by default) and automatically resets to `1.0x` on manual return (`Disable Battle Speed On Return`, enabled by default).
- **In-Battle Order Menu Integration (`F10`, `F11`, `F12`)**:
  - Adds **Delegate Character On/Off (`F10`)**, **Role (`F11`)**, and **Battle Speed (`F12`)** directly into the native battle order bar (toggleable via `Show Buttons In Order Menu` in MCM, enabled by default), with the `F11` icon dynamically matching the selected formation role.
  - Pressing `F11` (configurable) opens a native submenu (`F1` Auto, `F2..F8` active party formations, `F9` Return) to pick or switch which formation your character follows live during battle.
- **Tournaments, Hideouts & Castle Keeps**: Works in field battles, sieges, naval battles, bandit hideouts, Lord's Hall assaults, and tournaments/arena fights. In hideouts and Lord's Hall (where teams have no `TeamAI`), the mod issues a `Charge` order to your group instead of Delegate Command. In tournaments and duels (where there are no formations), your character fights freely based on their current equipment.
- **Active Enemy Safety Check & Multi-Phase Auto-Resume**:
  - **`Require Active Enemies`** *(default: `true`)*: Blocks AI delegation and battle speed when there are no active enemies in the scene, and automatically turns both off once the last enemy falls (including between tournament rounds and hideout phases).
  - **`Auto-Resume Next Tournament Round`** *(default: `false`)*: Works together with `Require Active Enemies` — when disabled, AI delegation and battle speed stay off on the next round until you toggle them again; when enabled, both still turn off at the end of each round with no enemies, then automatically re-enable once the next round starts with new active enemies (until the tournament ends or you turn them off manually).
  - **`Auto-Resume in Hideout Boss Fight`** *(default: `false`)*: Same idea for hideouts — after clearing the hideout, AI delegation and battle speed turn off during the bandit leader conversation; when enabled, whatever was active is automatically re-enabled once the boss fight (duel or all-out fight) starts.
  - **`Auto-Resume in Multi-Phase & Wave Fights`** *(default: `false`)*: Covers other single-mission phase/wave transitions where active enemies temporarily reach zero before more arrive (such as Prison Break phase 2 guards, Arena Practice Fight wave gaps, storyline/War Sails multi-stage battles, and delayed reinforcement waves).

## Requirements
Install and place these above **Delegate Your Character** in your load order:
1. [Harmony](https://www.nexusmods.com/mountandblade2bannerlord/mods/2006) (`Bannerlord.Harmony`)
2. [ButterLib](https://www.nexusmods.com/mountandblade2bannerlord/mods/2018) (`Bannerlord.ButterLib`)
3. [UIExtenderEx](https://www.nexusmods.com/mountandblade2bannerlord/mods/2102) (`Bannerlord.UIExtenderEx`)
4. [Mod Configuration Menu v5](https://www.nexusmods.com/mountandblade2bannerlord/mods/612) (`Bannerlord.MBOptionScreen`)

## Installation (Vortex / Manual)
- **Vortex**: Drag and drop `release\DelegateYourCharacter-v1.2.6.zip` into Vortex's Mods drop zone, install, and enable.
- **Manual**: Extract `Modules\DelegateYourCharacter` from `DelegateYourCharacter-v1.2.6.zip` into your `<Bannerlord>\Modules\` folder.

## Building from Source
Run from PowerShell:
```powershell
.\build-release.ps1
```
This compiles `DelegateYourCharacter.csproj` in `Release` and regenerates `release\DelegateYourCharacter-v1.2.6.zip`.

---

## Nexus Mods Description (Copy-Paste Ready)

### Short Description
```text
Lets Bannerlord's native AI control your character in battles, hideouts, keep assaults and tournaments — with optional battle speed.
```

### Full Description (BBCode)
```bbcode
Press [b]F10[/b] during field battles, sieges, naval battles, hideout raids, Lord's Hall keep assaults or tournaments to hand control of your character over to Bannerlord's native AI. No custom combat scripts are added — your character behaves under the exact same rules as your companions and troops, while the normal camera stays on you.

When you activate it in regular battles, it also turns on [b]Delegate Command[/b] for your formations so your character moves and fights inside one of them instead of wandering alone. Since you're watching, you can also press [b]F12[/b] to fast-forward combat (3.0x by default), and take manual control back whenever you want.

How formations and combat modes work:
[list]
[*]If you pick a role in [b]Manual Player Formation[/b] (Infantry, Ranged, Cavalry, Horse Archer, etc.), that role is used directly;
[*]If [b]Manual Player Formation[/b] is left on [b]None[/b] — or if you check [b]Use Manual Formation Only as Fallback[/b] — it follows your character's assigned/current regular formation (captain or member) first;
[*]During battle, you can also press [b]F11[/b] (or use the [b]Player Role[/b] button in the order menu) to open a submenu and pick [b]Auto[/b] or any active formation ([b]F1–F8[/b], [b]F9[/b] Return) on the fly;
[*]If your character is not in any regular formation (e.g. commander slot, ambushes, or small skirmishes), it falls back to your manual choice, or inspects your equipped mount, weapons and ammo if left on [b]None[/b];
[*][b]Hideouts & Lord's Hall (Keep Assaults):[/b] Since these scenes don't use formation TeamAI, your group receives a native Charge order instead of Delegate Command;
[*][b]Tournaments & Duels:[/b] Since there are no formations, your character fights freely using their current round equipment.
[/list]

Safety & MCM settings:
[list]
[*]Custom hotkeys for AI control ([b]F10[/b]), the player formation menu ([b]F11[/b]), and battle speed ([b]F12[/b]);
[*]Option to show or hide the [b]F10 / F11 / F12[/b] buttons inside the native battle order menu (enabled by default);
[*]Battle speed multiplier slider ([b]1.5x to 10.0x[/b]), with optional auto-enable when activating Delegate Character (on by default) and auto-reset on manual return (on by default);
[*][b]Maximize Player AI Intelligence[/b] (enabled by default) — forces your character's combat AI to the game's maximum level regardless of campaign difficulty, without changing enemy or troop AI;
[*]By default, Delegate Command stays enabled when you take control back so your troops keep fighting (optional toggle in MCM to disable it on return);
[*][b]Require Active Enemies[/b] (enabled by default) — prevents enabling AI control or battle speed when no active enemies are in the scene, and turns both off as soon as the last enemy is defeated;
[*][b]Auto-Resume Next Tournament Round[/b] (off by default) — works alongside Require Active Enemies: at the end of a round with no enemies both still turn off, and when enabled it automatically re-activates AI control and/or battle speed as soon as the next round starts with active enemies (until the tournament ends or you disable them manually);
[*][b]Auto-Resume in Hideout Boss Fight[/b] (off by default) — re-activates AI control and/or battle speed when the bandit leader duel (or all-out fight) starts after clearing a hideout;
[*][b]Auto-Resume in Multi-Phase & Wave Fights[/b] (off by default) — re-activates AI control and/or battle speed in other multi-phase/wave missions (Prison Breaks phase 2, Arena Practice Fight wave gaps, storyline multi-stage battles, and delayed reinforcements).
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

Built for Bannerlord v1.5.7 / War Sails v1.3.7.
```
