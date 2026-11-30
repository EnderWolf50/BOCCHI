using BOCCHI.Data;
using Dalamud.Bindings.ImGui;
using Ocelot.Ui;

namespace BOCCHI.Modules.ForkedTower;

public class Panel
{
    public void Draw(ForkedTowerModule module)
    {
        if (!ZoneData.IsInForkedTower())
        {
            return;
        }

        OcelotUi.Title($"{module.T("panel.title")}:");
        OcelotUi.Indent(() =>
        {
            var state = OcelotUi.LabelledValue(module.T("panel.tower_id"), module.TowerRun.Hash);
            if (state == UiState.Hovered)
            {
                ImGui.SetTooltip(module.T("panel.tower_id_tooltip"));
            }
        });
    }
}
