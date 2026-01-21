using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Core.Attributes;
using CounterStrikeSharp.API.Core.Capabilities;

namespace SharedTypesTest;

public class SharedTypesTest : BasePlugin
{
    public override string ModuleName => "SharedTypes Test - Core";
    public override string ModuleVersion => "1.0";
    public override string ModuleAuthor => "keta";
    public override string ModuleDescription => "A test plugin core for a bug in SharedTypes.";


    // Plugin capabilities are similar to player capabilities, but they are not tied to a player, and are just generic APIs
    // that are exposed by a plugin. In this case, we expose a balance service, which is used to clear all balances.
    public ITestApi? api;
    public static PluginCapability<ITestApi> TestCapability { get; } = new("kapi:stypes_test");


    public override void Load(bool hotReload)
    {
        // Register the capability implementations here. Note that plugins don't need to register an implementation if it is already implemented in another plugin.
        api = new CTestApi();
        Capabilities.RegisterPluginCapability(TestCapability, () => api);

        AddCommand("css_coretest", "Prints the Core plugins saved testTime.", (player, info) =>
        {
            if (player == null) { return; }
            player.PrintToChat($"testTime - Core: {api.GetTestTime().ToString()}");
        });
    }

    public override void Unload(bool hotReload)
    {
    }
}
