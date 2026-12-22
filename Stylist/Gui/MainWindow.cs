using ECommons.GameHelpers;
using ECommons.ImGuiMethods.TerritorySelection;
using ECommons.SimpleGui;
using FFXIVClientStructs.FFXIV.Client.UI.Misc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stylist.Gui;
public unsafe class MainWindow : ConfigWindow
{
    private MainWindow()
    {
        EzConfigGui.Init(this);
    }

    public override void Draw()
    {
        ImGuiEx.EzTabBar("Default",
            (TcLoc.L("Settings"), DrawSettings, null, true),
            InternalLog.ImGuiTab(),
            (TcLoc.L("Debug"), TabDebug.Draw, ImGuiColors.DalamudGrey3, true)
            );
    }

    void DrawSettings()
    {
        ImGui.Checkbox(TcLoc.L($"Consider gear from inventory"), ref C.UseInventory);
        if(C.UseInventory)
        {
            ImGui.Checkbox(TcLoc.L("Move replaced items from armory chest to regular inventory"), ref C.UnmoveItems);
        }
        ImGui.Checkbox(TcLoc.L($"Re-equip current gearset if it was updated"), ref C.Reequip);
        if(ImGuiEx.IconButtonWithText(FontAwesomeIcon.Search, TcLoc.L("Check For Suggestions")))
        {
            P.CheckForSuggestions(true);
        }
        if(ImGuiEx.IconButtonWithText(FontAwesomeIcon.Bell, TcLoc.L("Configure Notification Zones")))
        {
            new TerritorySelector(C.NotifyTerr, (sel, x) =>
            {
                C.NotifyTerr = x;
            });
        }
        if(ImGui.CollapsingHeader(TcLoc.L("Blacklisted Gearsets")))
        {
            if(Player.CID != 0)
            {
                if(!C.BlacklistedGearsets.TryGetValue(Player.CID, out var list))
                {
                    C.BlacklistedGearsets[Player.CID] = [];
                    list = C.BlacklistedGearsets[Player.CID];
                }

                var rgs = RaptureGearsetModule.Instance();
                for(int i = 0; i < rgs->Entries.Length; i++)
                {
                    var entry = rgs->Entries[i];
                    if(rgs->IsValidGearset(i))
                    {
                        ImGuiEx.CollectionCheckbox($"{entry.NameString}##{i}", i, list);
                    }
                }
            }
        }
    }
}
