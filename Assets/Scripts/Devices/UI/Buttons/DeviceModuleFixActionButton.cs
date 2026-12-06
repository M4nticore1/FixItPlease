using UnityEngine;

public class DeviceModuleFixActionButton : DeviceModuleActionButton
{
    protected override void HandleClicked()
    {

    }

    protected override bool ShouldShown(DeviceModule module)
    {
        if (module.Definition == null) return false;

        return module.Definition.IsFixible;
    }

    protected override bool ShouldEnable(DeviceModule module)
    {
        return true;
    }
}