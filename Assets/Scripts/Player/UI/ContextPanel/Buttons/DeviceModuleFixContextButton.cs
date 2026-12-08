using UnityEngine;

public class DeviceModuleFixContextButton : ContextPanelButton
{
    protected override void HandleClicked()
    {

    }

    protected override bool ShouldShown(DeviceModule module)
    {
        return true;
    }

    protected override bool ShouldEnable(DeviceModule module)
    {
        return true;
    }
}