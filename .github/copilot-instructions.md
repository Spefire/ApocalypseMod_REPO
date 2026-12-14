# Copilot instructions - ApocalypseMod

BepInEx + Harmony mod for R.E.P.O. (sister project of RPGSkillsMod). Read [PLAN.md](../PLAN.md) first: it holds the vision, current state, hooks and next steps.

## Conventions
- Code, changelog, wiki and README are in English. Stay concise everywhere.
- No code comments, except to explain genuinely complex logic.
- Name things after the feature, not its category: `Mutations/<Name>/<Name>Mutation.cs`, `<Name>Relay.cs` for network sync, `<Name>Patch` for Harmony patches.
- The host is authoritative: gameplay is decided and simulated by the host; clients only receive visuals through `*Relay.cs` RPCs sent with `ModNetwork.RpcToModdedPlayers`.
- Balance values are constants in code, not config. Config stays limited to `EnableMod`, `DebugMode`/`DebugEvent`, the on/off toggles of mutations and events (host's config decides), and controls.
- Any change to a feature must update `wiki/`, `README.md` and `CHANGELOG.md`.
- A version bump updates `manifest.json`, `Plugin.cs`, `Properties/AssemblyInfo.cs` and `README.md`.

## Build & package
- Build: `& 'C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe' ApocalypseMod.csproj /p:Configuration=Release /restore:false /nologo /v:m`
- Package: `.\package.ps1` builds `ApocalypseMod_X_Y_Z.zip` from the manifest version (zip is gitignored).
- The game path defaults to the Steam folder; override with `ApocalypseMod.local.props` or the `REPO_PATH` variable.
- Decompile the game to look up hooks: `ilspycmd -p -o $env:TEMP\apoc_full "<game>\REPO_Data\Managed\Assembly-CSharp.dll"` (about 20 s), then grep.
- `internal` game members are not reachable: use `HarmonyLib.Traverse`, or the public component types (`EnemyHealth`, `EnemyNavMeshAgent`, `Enemy`...).
