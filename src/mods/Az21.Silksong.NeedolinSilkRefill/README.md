# Needolin Silk Refill

- Refills silk chunks continuously with a configurable wait time per chunk (`0.0625` to `5.0` seconds; default `0.26`, matching vanilla Sylphsong).
- Supports `0.0` to play the Needolin with no silk chunk drain and no refill.
- Reproduces the vanilla Sylphsong (`Eva Heal`) effect while actively refilling.

## Installation

### Install BepInEx

Skip this section if you already have **BepInEx 5.4.x** installed for _Hollow Knight: Silksong_.

1. Download the latest **BepInEx 5.4.x** Windows x64 release (for example, `BepInEx_win_x64_5.4.x.x.zip`) from the [BepInEx GitHub Releases page](https://github.com/BepInEx/BepInEx/releases). Do not download BepInEx 6.
2. Open your _Hollow Knight: Silksong_ game folder (the folder that contains `Hollow Knight Silksong.exe`). On Steam, right-click the game in your library and select **Manage -> Browse local files**.
3. Extract the BepInEx zip archive directly into the game folder so `BepInEx/`, `winhttp.dll`, and `doorstop_config.ini` sit right next to `Hollow Knight Silksong.exe`.

### Install the Mod

1. Copy `Az21.Silksong.NeedolinSilkRefill.dll` into `<Silksong>/BepInEx/plugins/` (create the `plugins/` folder inside `BepInEx/` if it does not exist yet). This single DLL is self-contained and needs no extra dependency files from this mod.
2. Verify your folder looks similar to this example:

```text
Hollow Knight Silksong/
  Hollow Knight Silksong.exe
  winhttp.dll
  BepInEx/
    config/
      az21.silksong.needolinsilkrefill.cfg (auto-generated after 1st run)
    plugins/
      Az21.Silksong.NeedolinSilkRefill.dll
```

## Configuration

1. Start _Hollow Knight: Silksong_ once and exit so BepInEx generates the config file automatically at:

```text
<Silksong>/BepInEx/config/az21.silksong.needolinsilkrefill.cfg
```

2. Open that file and adjust `SecondsPerSilkChunk` under `[General]` (default: `0.26`, active range: `0.0625` to `5.0`, or `0.0` to disable refill):

```ini
[General]
SecondsPerSilkChunk = 0.26
```

| `SecondsPerSilkChunk` Value | Behavior                                                  |
| --------------------------- | --------------------------------------------------------- |
| `0.0`                       | Plays the Needolin with no silk chunk drain and no refill |
| `0.0625`                    | Fastest: refills 16 silk chunks per second                |
| `0.26`                      | Default: matches vanilla Sylphsong bench heal             |
| `0.5`                       | Refills 2 silk chunks per second                          |
| `1.0`                       | Refills 1 silk chunk per second                           |
| `2.0`                       | Refills 1 silk chunk every 2 seconds                      |
| `5.0`                       | Slowest: refills 1 silk chunk every 5 seconds             |

- Negative values are capped at `0.0` (refill disabled).
- Positive values below `0.0625` are capped at `0.0625`.
- Values above `5.0` are capped at `5.0`.
- Invalid values (such as non-numeric text, `NaN`, or `Infinity`) fall back to `0.26`.

3. Save the file and relaunch the game to apply changes (or adjust it live if you use BepInEx Configuration Manager).

## Updating and Uninstalling

- **Updating:** Close the game, manually delete `<Silksong>/BepInEx/config/az21.silksong.needolinsilkrefill.cfg`, replace `Az21.Silksong.NeedolinSilkRefill.dll` in `<Silksong>/BepInEx/plugins/` with the new version.
- **Uninstalling:** Close the game and delete `Az21.Silksong.NeedolinSilkRefill.dll` from `<Silksong>/BepInEx/plugins/` and `<Silksong>/BepInEx/config/az21.silksong.needolinsilkrefill.cfg`.

## Troubleshooting

- **Mod does not load at all:** Check that `<Silksong>/BepInEx/LogOutput.log` exists after launching the game. If it does not exist, BepInEx is not installed in the right folder or is the wrong version (make sure you installed **BepInEx 5.4.x**, not BepInEx 6).
- **Config file does not appear:** Launch the game once to the title screen and exit so BepInEx generates `BepInEx/config/az21.silksong.needolinsilkrefill.cfg`.
- **Confirm the mod loaded:** Open `<Silksong>/BepInEx/LogOutput.log` and look for `Needolin Silk Refill v0.1.0 loaded` followed by `Silk chunk refill interval: <seconds>s per chunk.` (or `disabled (drain prevention only).`).
