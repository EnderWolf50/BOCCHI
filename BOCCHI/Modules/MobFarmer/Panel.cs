using System.Linq;
using BOCCHI.Modules.MobFarmer.States;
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
                OcelotUi.LabelledValue(module.T("panel.phase"), PhaseLabel(module, module.Farmer.StateMachine.State));
            }

            OcelotUi.LabelledValue(module.T("panel.not_engaged"), module.Scanner.NotInCombat.Count());
            OcelotUi.LabelledValue(module.T("panel.engaged"), module.Scanner.InCombat.Count());
        });
    }

    private static string PhaseLabel(MobFarmerModule module, FarmerPhase phase) => phase switch
    {
        FarmerPhase.Waiting => module.T("panel.phases.waiting"),
        FarmerPhase.Buffing => module.T("panel.phases.buffing"),
        FarmerPhase.Gathering => module.T("panel.phases.gathering"),
        FarmerPhase.Stacking => module.T("panel.phases.stacking"),
        FarmerPhase.Fighting => module.T("panel.phases.fighting"),
        _ => phase.ToString(),
    };
}
