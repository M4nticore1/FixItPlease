using UnityEngine;

public class DeviceModuleFixContextButton : DeviceModuleContextButton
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