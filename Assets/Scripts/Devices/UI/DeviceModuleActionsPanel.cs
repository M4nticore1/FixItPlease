using UnityEngine;

public class DeviceModuleActionsPanel : MonoBehaviour
{
    [Header("Main")]
    [SerializeField] private DeviceModule deviceModule;

    [Header("UI")]
    [SerializeField] private AnimatedPanel animatedPanel;
    public AnimatedPanel AnimatedPanel => animatedPanel;

    private void Awake()
    {
        if (deviceModule == null) {
            Debug.LogError($"DeviceModule is not valid at {this}!");
        }
        if (animatedPanel == null) {
            Debug.LogError($"AnimatedPanel is not valid at {this}!");
        }
    }

    private void OnEnable()
    {
        if (deviceModule != null) {
            deviceModule.SelectController.OnSelected += HandleModuleSelected;
            deviceModule.SelectController.OnDeselected += HandleModuleDeselected;
        }
    }

    private void OnDisable()
    {
        if (deviceModule != null) {
            deviceModule.SelectController.OnSelected -= HandleModuleSelected;
            deviceModule.SelectController.OnDeselected -= HandleModuleDeselected;
        }
    }

    private void Show()
    {
        animatedPanel.Show();
    }

    private void Hide()
    {
        animatedPanel.Hide();
    }

    private void UpdateShown()
    {
        if (ShouldShow()) {
            Show();
        }
        else {
            Hide();
        }
    }

    private void HandleModuleSelected()
    {
        UpdateShown();
    }

    private void HandleModuleDeselected()
    {
        UpdateShown();
    }

    private bool ShouldShow()
    {
        if (deviceModule == null) return false;
        if (deviceModule.SelectController == null) return false;

        return deviceModule.SelectController.IsSelected;
    }
}