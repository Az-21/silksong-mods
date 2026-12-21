using Az21.Silksong.Shared;
using Az21.Silksong.Shared.Logging;

using BepInEx;

namespace Az21.Silksong.ExampleMod;

/// <summary>Entry point for the example Silksong mod; logs startup greeting information on the Unity main thread during BepInEx plugin activation.</summary>
[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
[BepInProcess(GameConstants.ProcessName)]
public sealed class Plugin : BaseUnityPlugin
{
    private const string DefaultTargetName = "Hornet";

    private void Awake()
    {
        Logger.LogLoaded(MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION);
        Logger.LogInfo(Greeter.FormatGreeting(DefaultTargetName));
    }
}
