using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Core.Attributes.Registration;
using CounterStrikeSharp.API.Core.Capabilities;
using CounterStrikeSharp.API.Modules.Commands;
using SharedTypesTest;

public class Main : BasePlugin
{
    public override string ModuleName => "SharedTypes Test - Plugin";
    public override string ModuleVersion => "1.0";
    public override string ModuleAuthor => "keta";
    public override string ModuleDescription => "A test external plugin using the Core API for testing a bug in SharedTypes.";

    public ITestApi? extApi;
    public static PluginCapability<ITestApi> TestCapability { get; } = new("kapi:stypes_test");

    public override void OnAllPluginsLoaded(bool hotReload)
    {
        extApi = TestCapability.Get();
    }


    [ConsoleCommand("css_exthash", "Prints the External plugins saved testHash.")]
    public void OnExtHashCommand(CCSPlayerController? player, CommandInfo info)
    {
        if (player == null || extApi == null) { return; }
        player.PrintToChat($"testHash - External: {extApi.GetTestHash().ToString()}");
    }

    [ConsoleCommand("css_extchar", "Prints the External plugins saved testChar.")]
    public void OnExtCharCommand(CCSPlayerController? player, CommandInfo info)
    {
        if (player == null || extApi == null) { return; }
        if (info.ArgCount != 0)
        {
            String newChar = info.GetArg(1);
            extApi.SetTestChar(newChar[0]);
        }
        player.PrintToChat($"testChar - External: {extApi.GetTestChar()}");
    }

    [ConsoleCommand("css_exttest", "Prints the External plugins saved testTime.")]
    public void OnExtTestCommand(CCSPlayerController? player, CommandInfo info)
    {
        if (player == null || extApi == null) { return; }
        player.PrintToChat($"testTime - External: {extApi.GetTestTime().ToString()}");
    }
}
