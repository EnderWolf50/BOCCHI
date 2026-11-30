using System.Linq;
using Dalamud.Bindings.ImGui;
using Ocelot;
using Ocelot.Ui;

namespace BOCCHI.Modules.MobFarmer;

public class Panel
{
    public void Draw(MobFarmerModule module)
    {
        OcelotUi.Title($"{module.T("panel.title")}:");
        OcelotUi.Indent(() =>
        {
            if (ImGui.Button(module.Farmer.Running ? I18N.T("generic.label.stop") : I18N.T("generic.label.start")))
            {
                module.Farmer.Toggle(module);
            }

            if (module.Farmer.Running)
            {
                OcelotUi.LabelledValue(module.T("panel.phase"), module.Farmer.StateMachine.State);
            }

            OcelotUi.LabelledValue(module.T("panel.not_engaged"), module.Scanner.NotInCombat.Count());
            OcelotUi.LabelledValue(module.T("panel.engaged"), module.Scanner.InCombat.Count());
        });
    }
}
