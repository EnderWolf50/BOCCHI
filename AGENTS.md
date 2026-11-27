# BOCCHI Taiwan API 13 branch

`api13` keeps OhKannaDuh/BOCCHI at its last Dalamud API 13 revision for the Taiwan client (game 7.3), plus the changes in `docs/TW_API13_CHANGES.md`. Read that record before changing this branch.

## Invariants

- Restore `BOCCHI/BOCCHI.csproj` with `-p:Configuration=Release -p:RestoreEnablePackagePruning=true`. The Release build takes Ocelot from the `FFXIVOcelot` NuGet package, not the `Ocelot` submodule, and the committed `BOCCHI/packages.lock.json` records that Release graph with package pruning on. A Debug restore, or one without pruning, fails in locked mode.
- A chat or dialog pattern for the Taiwan client comes from the Taiwan client's own sheets (`LogMessage` and the like), never from a translation. The interface stays untranslated.
