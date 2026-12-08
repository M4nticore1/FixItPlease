using UnityEngine;
using UnityEngine.UI;

public abstract class DeviceModuleActionButton : MonoBehaviour
{
    private DeviceModule SelectedDeviceModule => DeviceModule.Selected;

    [SerializeField] private DeviceModuleActionsPanel actionsPanel;
    [SerializeField] private Button button;
    [SerializeField] private LayoutElement layoutElement;
    [SerializeField] private GameObject content;

    protected virtual void Awake()
    {
        if (actionsPanel == null) {
            Debug.LogError($"ActionsPanel is not valid at {this}!");
        }
        if (button == null) {
            Debug.LogError($"Button is not valid at {this}!");
        }
        if (layoutElement == null) {
            Debug.LogError($"LayoutElement is not valid at {this}!");
        }
        if (content == null) {
            Debug.LogError($"Content is not valid at {this}!");
        }
    }

    private void OnEnable()
    {
        Subscribe();
    }

    private void OnDisable()
    {
        Unsubscribe();
    }

    protected virtual void Subscribe()
    {
        if (button != null) {
            button.onClick.AddListener(HandleClicked);
        }

        var animatedPanel = actionsPanel?.AnimatedPanel;
        if (animatedPanel != null) {
            animatedPanel.OnShown -= HandlePanelShown;
        }
    }

    protected virtual void Unsubscribe()
    {
        if (button != null) {
            button.onClick.RemoveListener(HandleClicked);
        }

        var animatedPanel = actionsPanel?.AnimatedPanel;
        if (animatedPanel != null) {
            animatedPanel.OnShown -= HandlePanelShown;
        }
    }

    private void UpdateShown(DeviceModule module)
    {
        var show = ShouldShown(module);

        content.SetActive(show);
        layoutElement.ignoreLayout = !show;
    }

    private void UpdateEnabled(DeviceModule module)
    {
        button.interactable = ShouldEnable(module);
    }

    private void HandlePanelShown()
    {
        UpdateShown(SelectedDeviceModule);
        UpdateEnabled(SelectedDeviceModule);
    }

    protected abstract void HandleClicked();

    protected abstract bool ShouldShown(DeviceModule module);

    protected abstract bool ShouldEnable(DeviceModule module);
}