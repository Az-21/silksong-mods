# silksong-mods

Monorepo for my [Hollow Knight: Silksong](https://store.steampowered.com/app/1030300) mods, built on **BepInEx 5.4.x** (Unity 6, Mono).

## Installing a Mod (for Players)

1. Install [BepInEx 5.4.x (win x64)](https://github.com/BepInEx/BepInEx/releases) into the Silksong folder.
2. Drop the mod's single `Az21.Silksong.<Mod>.dll` into `<Silksong>/BepInEx/plugins/`.

Each mod is one self-contained DLL: shared code is merged in and internalized, so mods never conflict with each other.

## Layout

```
SilksongMods.slnx
Directory.Build.props      shared settings (netstandard2.1, analyzers, XML docs)
Directory.Build.targets    incremental ILRepack merge + copy to dist/
Directory.Packages.props   all package versions (central package management)
global.json                pins .NET SDK 11, TUnit via Microsoft.Testing.Platform
src/
  Az21.Silksong.Shared/    shared library (merged into every mod)
  mods/                    individual mods
dist/                      (gitignored) the shippable <Mod>.dll files
artifacts/                 (gitignored) all build output
```

## Develop

Requires the .NET 11 SDK. Plugins target `netstandard2.1` (the game's Mono runtime); tests run on `net11.0`.

```powershell
dotnet tool restore                                    # installs ReSharper CLI (jb) once per clone
dotnet jb cleanupcode SilksongMods.slnx                # formats and cleans up C# code
dotnet build SilksongMods.slnx -c Release              # builds, merges, writes dist/*.dll
dotnet msbuild src/mods/Az21.Silksong.NeedolinSilkRefill/Az21.Silksong.NeedolinSilkRefill.csproj -t:BuildAllVariants -p:Configuration=Release
dotnet test --solution SilksongMods.slnx -c Release --no-build
```

A successful build deletes that mod's subfolder under `dist/` (`dist/<Mod>/`) and copies the newly merged DLL(s) into it, so stale binaries and PDBs never linger. Copy the DLL you want into `<Silksong>/BepInEx/plugins/` manually.

Game assemblies come from the [`Silksong.GameLibs`](https://www.nuget.org/packages/Silksong.GameLibs) NuGet package, so builds work without the game installed.

## Adding a Mod

1. Copy `src/mods/Az21.Silksong.ExampleMod` to `src/mods/Az21.Silksong.<Name>` (including `.tests/`) and rename the csproj files.
2. Remove `<ShipMod>false</ShipMod>` so the mod copies to `dist/`.
3. Update `BepInExPluginGuid`, `Product`, `Description` in the csproj, and the namespaces / `InternalsVisibleTo`.
4. Add both projects to `SilksongMods.slnx`.

## Tests

Put `Foo.Tests.cs` next to `Foo.cs`. Files matching `*.Tests.cs` are excluded from the game DLL and compiled only by the sibling `.tests` project. Test pure logic only; anything touching Unity or game types cannot run outside the game.

## Rules for Shared Code

- Anything in `Az21.Silksong.Shared` is **internalized** into each mod. Do not expose Shared types in a mod's public API, and do not rely on static state being shared between mods (each mod has its own copy).
- Use a unique Harmony ID per mod (for example, the plugin GUID).
