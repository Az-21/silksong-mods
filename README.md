# silksong-mods

Monorepo for my [Hollow Knight: Silksong](https://store.steampowered.com/app/1030300) mods, built on **BepInEx 5.4.x** (Unity 6, Mono).

## Installing a Mod (for Players)

1. Install [BepInEx 5.4.x (win x64)](https://github.com/BepInEx/BepInEx/releases) into the Silksong folder.
2. Drop the mod's single `Az21.Silksong.<Mod>.dll` into `<Silksong>/BepInEx/plugins/`.

Each mod is one self-contained DLL: shared code is merged in and internalized, so mods never conflict with each other.

## Layout

```
SilksongMods.slnx
Directory.Build.props      shared settings (netstandard2.1, game path detection)
Directory.Build.targets    ILRepack merge + copy to dist/ and the game's plugins folder
Directory.Packages.props   all package versions (central package management)
global.json                pins .NET SDK 11, TUnit via Microsoft.Testing.Platform
src/
  Az21.Silksong.Shared/    shared library (merged into every mod)
  mods/
    Az21.Silksong.ExampleMod/
      Plugin.cs            BepInEx entry point
      Greeter.cs           pure logic
      Greeter.Tests.cs     test, colocated with the code
      .tests/              tiny test project that compiles the *.Tests.cs next to it
dist/                      (gitignored) the shippable <Mod>.dll files
artifacts/                 (gitignored) all build output
```

## Develop

Requires the .NET 11 SDK. Plugins target `netstandard2.1` (the game's Mono runtime); tests run on `net11.0`.

```powershell
dotnet build SilksongMods.slnx                       # builds, merges, writes dist/*.dll
dotnet test --solution SilksongMods.slnx             # TUnit
dotnet build -p:DeployToGame=false                   # skip copying into the game
```

A successful build copies each mod DLL to `dist/` and, if a Silksong install is found, into `BepInEx/plugins/`.
The game path is resolved from: `-p:SilksongPath=...` -> `SILKSONG_PATH` env var -> `GamePath.props` (gitignored, copy `GamePath.props.example`) -> Steam registry -> default Steam path.

Game assemblies come from the [`Silksong.GameLibs`](https://www.nuget.org/packages/Silksong.GameLibs) NuGet package, so CI can build without the game installed.

## Adding a Mod

1. Copy `src/mods/Az21.Silksong.ExampleMod` to `src/mods/Az21.Silksong.<Name>` (including `.tests/`) and rename the csproj files.
2. Update `BepInExPluginGuid`, `Product`, `Description` in the csproj, and the namespaces / `InternalsVisibleTo`.
3. Add both projects to `SilksongMods.slnx`.

## Tests

Put `Foo.Tests.cs` next to `Foo.cs`. Files matching `*.Tests.cs` are excluded from the game DLL and compiled only by the sibling `.tests` project. Test pure logic only; anything touching Unity or game types can't run outside the game.

## Rules for Shared Code

- Anything in `Az21.Silksong.Shared` is **internalized** into each mod. Don't expose Shared types in a mod's public API, and don't rely on static state being shared between mods (each mod has its own copy).
- Use a unique Harmony ID per mod (e.g. the plugin GUID).
