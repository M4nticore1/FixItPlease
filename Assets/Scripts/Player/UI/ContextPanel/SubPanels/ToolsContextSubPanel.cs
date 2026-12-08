using UnityEngine;

public class ToolsContextSubPanel : ContextSubPanel
{
    private static ToolsContextSubPanel instance;
    public static ToolsContextSubPanel Instance => instance ??= FindFirstObjectByType<ToolsContextSubPanel>();

    private ContextPanel ContextPanel => ContextPanel.Instance;
    private DeviceModule SelectedDeviceModule => DeviceModule.Selected;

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

    protected override void HandleShown()
    {
        if (SelectedDeviceModule != null) {
            toolsPanel.CreateWidgets(SelectedDeviceModule);
        }
        else {
            ContextPanel.Hide();
        }
    }

    protected override void HandleHidden()
    {
        toolsPanel.DestroyWidgets();
    }
}