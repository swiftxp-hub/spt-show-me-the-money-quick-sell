using BepInEx;
using SwiftXP.SPT.Common.Loggers;
using SwiftXP.SPT.ShowMeTheMoney.QuickSell.Client.Configuration;
using SwiftXP.SPT.ShowMeTheMoney.QuickSell.Client.Data;
using SwiftXP.SPT.ShowMeTheMoney.QuickSell.Client.Patches;

namespace SwiftXP.SPT.ShowMeTheMoney.QuickSell.Client;

[BepInPlugin("com.dark.spt.showmethemoney.quicksell", MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
[BepInDependency("com.SPT.custom", "4.1.0")]
[BepInDependency("com.dark.spt.showmethemoney", "3.0.2")]
[BepInDependency("com.tyfon.uifixes", BepInDependency.DependencyFlags.SoftDependency)]
[BepInProcess("EscapeFromTarkov.exe")]
public class Plugin : BaseUnityPlugin
{
    private void Awake()
    {
        SimpleSptLogger simpleSptLogger = new(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_VERSION);
        PluginConfiguration pluginConfiguration = new(Config);

        PluginContextDataHolder.SetContextInstances(simpleSptLogger, pluginConfiguration);

        EnablePatches();
    }

    private static void EnablePatches()
    {
        new GridItemViewOnClickPatch().Enable();
        new InventoryScreenClosePatch().Enable();
        new InventoryScreenShowPatch().Enable();
    }
}