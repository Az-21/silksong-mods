using Az21.Silksong.Shared.Logging;

using BepInEx;

namespace Az21.Silksong.ExampleMod;

/// <summary>Entry point for the example Silksong mod; logs startup greeting information on the Unity main thread during BepInEx plugin activation.</summary>
[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public sealed class Plugin : BaseUnityPlugin
{
    private void Awake()
    {
        Logger.LogLoaded(MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION);
        Logger.LogInfo(Greeter.FormatGreeting("Hornet"));
    }
}
