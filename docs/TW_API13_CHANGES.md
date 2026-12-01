# BOCCHI Taiwan API 13 maintenance

## Lineage

- Upstream: <https://github.com/OhKannaDuh/BOCCHI> (remote `upstream`, default branch `master`). The fork is remote `origin`.
- Base: `01d22a85651f4db098b0d605cd0d5e36ee6f4393` ("BOCCHI vnav bug fix", 2025-12-07), tag `1.0.1`. At this commit `BOCCHI/BOCCHI.csproj` uses `Dalamud.NET.Sdk/13.0.0`, `net9.0-windows`, `Version` `0.0.0.1`, the `FFXIVOcelot` 1.1.1 package (which depends on `ECommons` `3.0.0.17-api13`) in Release, and lock-file restore. `BOCCHI/BOCCHI.json` declares `DalamudApiLevel` 13.
- Evidence: the next first-parent upstream commit, `a76a34dfde1e496f6f8b1334b9ca996483097d38` ("Api 14", 2025-12-19), moves `Dalamud.NET.Sdk` from `13.0.0` to `14.0.1`, `FFXIVOcelot` from `1.1.1` to `1.1.2` and the `Ocelot` submodule from `07297de` to `2c0cf95`. Its first parent is the base.
- Submodules: `Ocelot` (<https://github.com/OhKannaDuh/Ocelot>) at `07297de9533c41e98c0b56a91af28335726b0bba`. Only the Debug configuration builds it; Release uses the `FFXIVOcelot` package.
- Other remotes compared: `reference` (<https://github.com/cycleapple/BOCCHI>, branch `api13-tw`, tip `4b6f54d3d89c78bd672dd5554c4f3b7bede70c23`). Its merge base with upstream is the same base commit. None of its three commits is ported: they translate the interface into Traditional Chinese, add a language selector and localized game names, rebuild Ocelot from the submodule with a translation patch, regenerate the lock file without package pruning, widen the configuration window, and raise `Version` to `1.0.1.2`. Upstream has no Taiwan or Chinese branch.

## Changes

- `BOCCHI/Modules/Exp/ExpTracker.cs`: adds a `ClientLanguage.TraditionalChinese` pattern for the support EXP chat message, `獲得了([\d,]+)(?:\(\+\d+%\))?點輔助職業經驗值。`, and strips thousands separators before parsing the amount. The Taiwan runtime reports `TraditionalChinese` (7), which fell through to the English pattern, so EXP per hour stayed at zero. The pattern follows the Taiwan `LogMessage` row 10953, `<if(gnum7,<sheet(ObjStr,gnum7,0)>,gstr2)>的<sheet(MKDSupportJob,lnum1,0)>獲得了<kilo(lnum2,\,)><if([lnum3==0],,\(+<num(lnum3)>%\))>點輔助職業經驗值。`; no other chat row in the Taiwan sheets contains `點輔助職業經驗值`. Other languages capture digits only, so their parsing is unchanged.
- `Translations/tw/`: Traditional Chinese (Taiwan) interface, the same 21 files and 293 keys as `Translations/en/`, translated from the English; game terms (蜃景幻界新月島, 緊急遭遇戰 and the 15 CE names from `DynamicEvent`, the 13 F.A.T.E. names from `Fate`, 輔助職業, 兩歧塔, 半魂晶, 靈魂碎晶, 亞返回, 魔尋寶, 魔路, 調查隊營地, 星碼) come from the Taiwan sheets. Window titles and Illegal Mode stay English. `BOCCHI/Plugin.cs` `SetupLanguage` loads `tw` and selects it when Dalamud's `UiLanguage` is `tw` (after the French, German and Japanese client branches) or the client is `TraditionalChinese`; other clients keep their branch and still fall back to `en`. `/bocchi language tw` is accepted (`BOCCHI/Commands/MainCommand.cs`). `BOCCHI/BOCCHI.json` `Punchline` and `Description` are written in Chinese in place. Ocelot's own `Experimental` and ban-warning tooltips stay English.
- Literals BOCCHI drew without `I18N` now go through it: 23 keys added to both `Translations/en/` (the English text as before) and `Translations/tw/`, in `generic.json` (`generic.command.*`: `/bocchi language` usage and "Language set to"), `modules.critical_encounters.json` (`panel.tower.*`: the Forked Tower block of the critical encounter panel), `modules.forked_tower.json` and `modules.mob_farmer.json` (`panel.*`), `modules.automator.json` (`window.*`) and `modules.teleporter.json` (`command.*`: `/bocchitp` chat messages). Code: `BOCCHI/Modules/CriticalEncounters/Panel.cs`, `BOCCHI/Modules/ForkedTower/Panel.cs` and `BOCCHI/Modules/MobFarmer/Panel.cs` call `module.T`, as the critical encounter panel already did; `BOCCHI/Modules/Automator/AutomatorWindow.cs`, `BOCCHI/Commands/TeleportCommand.cs` and `BOCCHI/Commands/MainCommand.cs` call `I18N.T` ("Language set to" with a `{code}` replacement). The other languages lack these keys and fall back to `en`, as Ocelot's `I18N.T` does for any missing key. Command help texts (`Description`) stay English.
- Command help through Ocelot's I18N (2026-12-01). `OcelotCommand.Register` passes the command's `Description` to `EzCmd.Add` once, at plugin load; each BOCCHI command (`BOCCHI/Commands/MainCommand.cs`, `ConfigCommand.cs`, `OCHCmdCommand.cs`, `OCHIllegalCommand.cs`) now returns `I18N.T("generic.command.<name>_description")` instead of a literal. `Plugin.SetupLanguage` runs before `OcelotInitialize`, so the language is set when the help is registered. The English text is in `Translations/en/generic.json` (unchanged wording, the fallback for languages without the key) and the Traditional Chinese in `Translations/tw/generic.json`; commands and arguments stay English. Ocelot's own alias help (`Alias: /bocchi`) comes from the submodule and stays English. `illegal mode` stays English as a mode name.
- Traditional Chinese kept-English decisions (2026-12-01): replaced `Illegal Mode` / `illegal mode` with `違法模式` in `BOCCHI/BOCCHI.json`, `Translations/tw/generic.json`, `Translations/tw/modules.automator.json` and `Translations/tw/windows.main.json`.
- Translation breakage fixes (2026-12-01, items 15 and 17): `BOCCHI/Plugin.cs` selects `tw` only when `plugin.UiLanguage == "tw"`, removing the `ClientLanguage.TraditionalChinese` branch so an English Dalamud UI on the Taiwan game client stays English. `BOCCHI/Modules/MobFarmer/Panel.cs` maps each `FarmerPhase` value to `panel.phases.*` keys in `Translations/en/modules.mob_farmer.json` (unchanged enum names) and `Translations/tw/modules.mob_farmer.json` (`等待中`, `施放增益中`, `引怪中`, `聚怪中`, `戰鬥中`).

## Build and package

`$DALAMUD_HOME` (machine-local environment variable) points at the Taiwan Dalamud API 13 injector directory. The commands pass it explicitly as `DalamudLibPath`.

Build command, run from the repository root:

```bash
dotnet restore BOCCHI/BOCCHI.csproj --locked-mode -p:Configuration=Release -p:RestoreEnablePackagePruning=true "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
dotnet build BOCCHI/BOCCHI.csproj -c Release --no-restore -p:RestoreEnablePackagePruning=true "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
```

The restore needs both properties. The project references the `FFXIVOcelot` package only in Release, so a default (Debug) restore fails with NU1004 against the committed lock file. The lock file was written with package pruning on, while `RestoreEnablePackagePruning` evaluates to `false` for this project with SDK 10.0.401; without the property the locked restore fails with NU1102 on the `System.*` 4.3.0 packages that `NETStandard.Library` 1.6.1 pulls in.

Last verified build: 2026-11-27, commit `c3083fbb40815a4c9e53aaaf9bd022010684e5a1`. The commit that adds this record changes no source, so its build output is the same.

- `DalamudApiLevel`: 13.
- `AssemblyVersion`: 0.0.0.1, from the base's `Version`.
- Package: `BOCCHI/bin/Release/BOCCHI/latest.zip`.
- `latest.zip` SHA-256: `88b498881f14d921e14b4b76ce849630aa0a4d88e5d3c195a76445f06a17bfe4`.

Signature scan against the Taiwan `ffxiv_dx11.exe`: the checkout holds no byte-pattern literals. The plugin defines no hooks or `[FieldOffset]` structs of its own. Signatures inside the `ECommons` and `FFXIVOcelot` packages are not covered by the scan.

## Runtime verification

Confirmed in game: none.

Pending for the command help: with the BOCCHI language `tw` (Dalamud `tw` or the Taiwan client), type `/xlhelp` or `/help` and check the `/bocchi`, `/bocchicfg`, `/bocchicmd` and `/bocchiillegal` help is Chinese with English commands; with `/bocchi language en` and a plugin reload, it is the original English.

Pending for kept-English decisions: with BOCCHI language `tw`, check the plugin installer Description, `/bocchiillegal` help, main window toggle tooltip, config tab/title/disclaimer/chat messages and Automator window show `違法模式`; with `/bocchi language en`, they show `Illegal Mode`.

Pending for breakage fixes: on the Taiwan game client with Dalamud language English, load BOCCHI and verify it starts in English; switch Dalamud to `tw` and reload to verify it starts in Traditional Chinese, and start the Mob Farmer panel to confirm phases display as `等待中`/`施放增益中`/`引怪中`/`聚怪中`/`戰鬥中` in `tw` and `Waiting`/`Buffing`/`Gathering`/`Stacking`/`Fighting` in English.

Pending in the Taiwan client:

- Load and reload BOCCHI inside and outside Occult Crescent.
- The EXP panel counts support EXP from real chat messages, including an amount of 1,000 or more and a message with a `(+n%)` bonus. The pattern was checked only against strings rendered by hand from the sheet's macro text.
- The treasure tracker reads chest counts from the `_WideText` message through `LogMessageHelper` (Taiwan `LogMessage` row 10965). `ReadOnlySeString.ToString()` returns plain text in this Lumina, so the `<num(...)>` substitution may find nothing on every client; whether the counts initialise is an in-game check, not a Taiwan-specific change.
- The treasure hunt reads the `Treasure` row id at offset `0x30` of a layout instance (`BOCCHI/Modules/Treasure/TreasureHunt.cs`), which the reference fork leaves unchanged.
- The teleporter's automatic `SelectYesno` confirmation, which keys on `AtkValues[7]` being `-1`, fires only on the intended dialog.
- Teleports through Lifestream (by `PlaceName` row id), pathing through vnavmesh, and the automator against FATEs and critical engagements.
- With Dalamud's language set to `tw`, the BOCCHI main and config windows show Chinese, and `/bocchi language en` switches them back to English (and `/bocchi language tw` to Chinese again); check that no label shows a raw key such as `modules.treasure.panel.title`.
- With Dalamud's language set to `tw`, in Occult Crescent: the critical encounter panel's Forked Tower block (兩歧塔出現預估, 平台上的玩家), the Forked Tower panel (塔 ID), the mob farmer panel (刷怪, 階段, 交戰中), the automator window with Illegal Mode off (Illegal Mode 未啟用。), `/bocchitp` away from a shard (你不在簡易魔路附近。) and `/bocchi language tw` (語言已設定為：tw) show Chinese; after `/bocchi language en` the same show English.

## Rebase policy

Do not fast-forward `api13` across the API 14 transition `a76a34d`; the base is its first parent, so no newer upstream revision stays on API 13. Review and cherry-pick later upstream fixes individually, only once their API 13 compatibility is shown, and keep the Taiwan EXP pattern above when doing so.
