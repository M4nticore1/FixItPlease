using UnityEngine;

public class ToolsContextPanel : DeviceModuleContextPanel
{
    private static ToolsContextPanel instance;
    public static ToolsContextPanel Instance => instance ??= FindFirstObjectByType<ToolsContextPanel>();

    [Header("Tools")]
    [SerializeField] ToolsPanel toolsPanel;

    protected override void Awake()
    {
        base.Awake();

        if (instance != null && instance != this) {
            Debug.LogError("Instance is not null!");
            enabled = false;
            return;
        }

        instance = this;
    }

    protected override void HandleShown(DeviceModule module)
    {
        toolsPanel.CreateWidgets(module);
    }

    protected override void HandleHidden(DeviceModule module)
    {
        toolsPanel.DestroyWidgets();
    }
}