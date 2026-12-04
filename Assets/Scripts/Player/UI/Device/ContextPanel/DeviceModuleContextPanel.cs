using UnityEngine;

public class DeviceModuleContextPanel : MonoBehaviour
{
    private DeviceModule SelectedDeviceModule => DeviceModule.Selected;

    [SerializeField] private AnimatedPanel animatedPanel;

    private void OnEnable()
    {
        DeviceModule.OnSelected += HandleDeviceModuleSelected;
        DeviceModule.OnDeselected += HandleDeviceModuleDeselected;
    }

    private void OnDisable()
    {
        DeviceModule.OnSelected -= HandleDeviceModuleSelected;
        DeviceModule.OnDeselected -= HandleDeviceModuleDeselected;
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
        if (SelectedDeviceModule != null) {
            Show();
        }
        else {
            Hide();
        }
    }

    private void HandleDeviceModuleSelected(DeviceModule module)
    {
        UpdateShown();
    }

    private void HandleDeviceModuleDeselected(DeviceModule module)
    {
        UpdateShown();
    }
}