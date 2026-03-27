using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Commands;

namespace WsmapForAll;

public class WsmapForAll : BasePlugin
{
    public override string ModuleName => "WsmapForAll";
    public override string ModuleVersion => "1.0.0";
    public override string ModuleAuthor => "hinoni";

    public override void Load(bool hotReload)
    {
        AddCommand("css_wsmap2", "Change workshop map", OnWsmap);
        AddCommand("css_map2", "Change map", OnMap);
    }

    private void OnWsmap(CCSPlayerController? player, CommandInfo command)
    {
        var map = command.GetArg(1);
        if (string.IsNullOrEmpty(map))
        {
            command.ReplyToCommand("Usage: !wsmap2 <map name or workshop ID>");
            return;
        }

        if (long.TryParse(map, out _))
            Server.ExecuteCommand($"host_workshop_map {map}");
        else
            Server.ExecuteCommand($"ds_workshop_changelevel {map}");
    }

    private void OnMap(CCSPlayerController? player, CommandInfo command)
    {
        var map = command.GetArg(1);
        if (string.IsNullOrEmpty(map))
        {
            command.ReplyToCommand("Usage: !map2 <map name>");
            return;
        }

        if (!Server.IsMapValid(map))
        {
            command.ReplyToCommand($"Invalid map: {map}");
            return;
        }

        Server.ExecuteCommand($"changelevel {map}");
    }
}