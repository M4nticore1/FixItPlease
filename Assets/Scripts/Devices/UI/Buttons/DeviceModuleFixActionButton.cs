using UnityEngine;

public class DeviceModuleFixActionButton : DeviceModuleActionButton
{
    private ContextPanel ContextPanel => ContextPanel.Instance;
    private ToolsContextSubPanel ToolsContextPanel => ToolsContextSubPanel.Instance;

    protected override void Awake()
    {
        base.Awake();

        if (ToolsContextPanel == null) {
            Debug.LogError("ToolsContextPanel is not valid!");
        }
    }

    protected override void HandleClicked()
    {
        if (ContextPanel != null) {
            ContextPanel.Show(ToolsContextPanel);
        }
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