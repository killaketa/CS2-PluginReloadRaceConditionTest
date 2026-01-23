using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Core.Attributes;
using CounterStrikeSharp.API.Core.Attributes.Registration;
using CounterStrikeSharp.API.Core.Capabilities;
using CounterStrikeSharp.API.Modules.Commands;
using CounterStrikeSharp.API.Modules.Entities;
using System.Numerics;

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
    public static PluginCapability<ITestApi> TestPluginCapability { get; } = new("kapi:stypes_test");
    public static PlayerCapability<ITestPlayerApi> TestPlayerCapability { get; } = new("kapi:stypes_playertest");


    public override void Load(bool hotReload)
    {
        // Register the capability implementations here. Note that plugins don't need to register an implementation if it is already implemented in another plugin.
        api = new CTestApi();
        Capabilities.RegisterPluginCapability(TestPluginCapability, () => api);
        Capabilities.RegisterPlayerCapability(TestPlayerCapability, (player) => new CTestPlayerApi(player));

        api.SetHashCode();
    }

    [ConsoleCommand("css_corehash", "Prints the Core plugins saved testHash.")]
    public void OnCoreHashCommand(CCSPlayerController? player, CommandInfo info)
    {
        if (player == null || api == null) { return; }
        player.PrintToChat($"testHash - Core: {api.GetTestHash().ToString()}");
    }

    [ConsoleCommand("css_corechar", "Prints the Core plugins saved testChar.")]
    public void OnCoreCharCommand(CCSPlayerController? player, CommandInfo info)
    {
        if (player == null || api == null) { return; }
        if (info.ArgCount != 0)
        {
            String newChar = info.GetArg(1);
            api.SetTestChar(newChar[0]);
        }
        player.PrintToChat($"testChar - Core: {api.GetTestChar()}");
    }
    
    [ConsoleCommand("css_coretest", "Prints the Core plugins saved testTime.")]
    public void OnCoreTestCommand(CCSPlayerController? player, CommandInfo info)
    {
        if (player == null || api == null) { return; }
        player.PrintToChat($"testTime - Core: {api.GetTestTime().ToString()}");
    }

    [ConsoleCommand("css_coreptest", "Prints the Core plugins player saved testTime. (PlayerCapability)")]
    public void OnCorePlayerTestCommand(CCSPlayerController? player, CommandInfo info)
    {
        if (player == null) { return; }
        var playerSupplier = TestPlayerCapability.Get(player);
        if (playerSupplier == null) { return; }
        player.PrintToChat($"testPlayerTime - Core: {playerSupplier.GetTestTime().ToString()}");
    }
}
