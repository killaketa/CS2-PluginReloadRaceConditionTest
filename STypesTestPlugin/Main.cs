using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Core.Capabilities;
using SharedTypesTest;

public class Main : BasePlugin
{
    public override string ModuleName => "SharedTypes Test - Plugin";
    public override string ModuleVersion => "1.0";
    public override string ModuleAuthor => "keta";
    public override string ModuleDescription => "A test external plugin using the Core API for testing a bug in SharedTypes.";

    public static PluginCapability<ITestApi> TestCapability { get; } = new("kapi:stypes_test");

    public override void Load(bool hotReload)
    {
        AddCommand("css_exttest", "Clears all balances", (player, info) =>
        {
            if (player == null) return;
            var testCapability = TestCapability.Get();
            if (testCapability == null) return;

            player.PrintToChat($"testTime - External: {testCapability.GetTestTime().ToString()}");
        });
    }

    public override void Unload(bool hotReload)
    {
    }
}
